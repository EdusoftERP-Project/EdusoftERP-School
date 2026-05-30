<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Pendingfeedetails.aspx.cs" Inherits="ParentsLogin_Pendingfeedetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .downloadButtonHiddent { display: none; }
        
        /* Modern Assessment Styles matching SAssment.aspx */
        .assessment-wrapper {
            padding: 24px;
            max-width: 1400px;
            margin: 0 auto;
        }

        .assessment-card {
            background: #fff;
            border-radius: 20px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.05);
            padding: 30px;
            border: 1px solid #f0f0f0;
            margin-bottom: 30px;
        }

        .assessment-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
            flex-wrap: wrap;
            gap: 20px;
        }

        .header-title { margin: 0; }

        .header-title h1 {
            font-size: 1.6rem;
            color: #1a1a1a;
            font-weight: 700;
            margin: 0;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .header-title h1 i { color: #dc2626; } /* Red for pending */

        .section-title {
            font-size: 1.15rem;
            color: #344054;
            font-weight: 700;
            margin: 10px 0 15px 0;
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .section-title i { color: #2979FF; }

        /* Table Styling */
        .table-resp-container {
            overflow-x: auto;
            border-radius: 15px;
            border: 1px solid #edf2f7;
            background: #fff;
            position: relative;
            margin-bottom: 25px;
        }

        .data-table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            font-size: 0.9rem;
        }

        .data-table th, 
        .data-table td {
            padding: 14px 12px;
            text-align: center;
            border-bottom: 1px solid #f1f3f5;
            border-right: 1px solid #f1f3f5;
            color: #4a5568;
        }

        .data-table tr:first-child td,
        .data-table th {
            background: #f8faff !important;
            color: #475467 !important;
            font-weight: 600 !important;
            text-transform: uppercase;
            font-size: 0.75rem;
            letter-spacing: 0.05em;
            border-bottom: 1px solid #edf2f7;
        }

        .data-table tr:hover td { background-color: #fcfdff; }
        .data-table tr:last-child td { border-bottom: none; }
        .data-table td:last-child { border-right: none; }
        
        /* Modernized Pay Button */
        input.button {
            display: inline-block;
            text-align: center;
            background: #2563eb !important;
            color: #fff !important;
            padding: 6px 16px;
            border-radius: 6px;
            font-weight: 600;
            font-size: 0.8rem;
            text-decoration: none;
            transition: all 0.2s;
            border: none;
            cursor: pointer;
            box-shadow: 0 2px 4px rgba(37, 99, 235, 0.2);
            font-family: 'Inter', sans-serif;
            vertical-align: middle;
        }
        
        input.button:hover {
            background: #1d4ed8 !important;
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(37, 99, 235, 0.3);
        }

        input.button[disabled="disabled"] {
            background: #f1f5f9 !important;
            color: #94a3b8 !important;
            border: 1px solid #e2e8f0;
            cursor: not-allowed;
            box-shadow: none;
            transform: none;
        }

        /* Total row fix */
        .data-table tr td[colspan] {
            background: #f8faff !important;
            color: #1e293b;
            font-weight: 700;
        }
    </style>
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            debugger;
            $('#auto').hide();
            //$('#total1').empty();                     
            getPendingFeeDetails();
            // Removed static Session rendering here because it is async and may not be set on first load.
            getPendingFeeDetails1();
           // updateDiv();
            //getPendingFeeDetails1();
        
        });

        function updateDiv() {debugger;
            $("#update").load(window.location.href + " #update");
           // getPendingFeeDetails1();
        }
        function getPendingFeeDetails1() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Pendingfeedetails.aspx/PendingFeeDetails1",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null && msg.d != "null") {
                        debugger;
                        if (msg.d.length > 0) {
                            debugger;
                            $('#btnDownload').show();
                            $('#fee').hide();
                            addTableRowPending1('#Table1', msg);
                            $('#Pending').show();                         
                              //$('#total1')[0].innerHTML = '<%=Session["Totals"]%>';

                            document.body.style.cursor = "default";
                            // window.location.reload();
                        }
                    }
                    else {
                        $('#Pending').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').hide();
                        // window.location.reload();
                        document.body.style.cursor = "default";
                    }
                    //location.reload();
                },
                error: function () {
                    $('#Pending').hide();
                    $('#Message').show();
                    $('#btnDownload').hide();
                    $('#Message')[0].innerHTML = "Record not found.";
                    document.body.style.cursor = "default";
                }
            });
        }

        function addTableRowPending1(jQtable, msg) {
      

            var table = document.getElementById(jQtable.replace('#', ''));
            var Totalfee = 0;
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds = "";
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        debugger;

                        switch (i) {


                            case 0:
                                tds += "<td style='width:2%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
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
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].uniform;
                                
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

        function getPendingFeeDetails() {
       
            $.ajax({
                type: "POST",
                url: "Pendingfeedetails.aspx/PendingFeeDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null && msg.d != "null") {
                        if (msg.d.length > 0) {
                            $('#btnDownload').show();
                            $('#auto').show();
                            $('#fee').hide();
                            addTableRowPending('#autocompletePending', msg);
                       
                            // Dynamically update total from the backend response
                            if (msg.d[0] && msg.d[0].GrandTotal !== undefined) {
                                $('#total1').html("&#8377; " + parseFloat(msg.d[0].GrandTotal).toFixed(0));
                            }

                            $('#Pending').show();
                            document.body.style.cursor = "default";
                        }
                    }
                    else {
                        $('#Pending').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').hide();
                        document.body.style.cursor = "default";
                    }
                },
                error: function () {
                    $('#Pending').hide();
                    $('#Message').show();
                    $('#btnDownload').hide();
                    $('#Message')[0].innerHTML = "Record not found.";
                    document.body.style.cursor = "default";
                }
            });
        }


      
        var studcode = '<%=Session["StudentCode"]%>';
        var AcadmicCode = '<%=Session["Year"]%>';
        var ReceiptNo = '<%=Session["Receipt_No"]%>';


        function getinstalmentfee(studcode) {
            //window.open('Personaldetailsnew.aspx?StudentCode=' + studcode);   
            //moti hide start
          //  window.location.replace('Feeentryforstudent.aspx');
            //moti hide end
             // window.open('Feeentryforstudent.aspx.aspx?"_self");
        }
        function getcomputerentr(studcode) {
            //window.open('Computerfeeentry.aspx?StudentCode=' + studcode);   
            //window.open('Personaldetailsnew.aspx?StudentCode=' + studcode, "_self");
            //moti hide start
          //  window.location.replace('Computerfeeentry.aspx');
            //moti hide end
        }
        function getbusentry(studcode) {
            //window.open('Personaldetailsnew.aspx?StudentCode=' + studcode);   
            //moti hide start
           // window.location.replace('Busfeeentryforstudent.aspx');  
            //moti hide end
        }
        function getdancedaybording(studcode) {
            //window.open('Personaldetailsnew.aspx?StudentCode=' + studcode);   
            // window.open('Daybordingentry.aspx.aspx?StudentCode=' + studcode, "_self");
            //moti hide start
           // window.location.replace('Daybordingentry.aspx');
            //moti hide end
        }

         
        function addTableRowPending(jQtable, msg) {
        
            $('#auto').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            var Totalfee = 0;
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    // var n = $('tr:last tr', this).length + 1;
                    var n = 8;
                    var tds = "";

                    for (var i = 0; i < n; i++) {

                      //  $('#total1')[0].innerHTML = " : " + parseInt(msg.d[z].GrandTotal) + ".00";
                        tds += '<tr>';
                        if (i == 0) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Installment Fee</td>";
                            if (parseInt(msg.d[z].num) == 1) {
                                tds += "<td style='width:65%;color:red;font-weight:bold;' align='center' >RTE";
                            }
                            else {
                                tds += "<td style='width:10%;'align='left' >";
                            }
                            tds += msg.d[z].InstallmentFee;
                            if (parseInt(msg.d[z].InstallmentFee) == 0) {
                                tds += "</td><td><input type='button' id='btnPay' class='button' value='Paid' disabled='disabled' style='background-color: white;' onclick='getinstalmentfee();'/></td>";
                            } else {
                                tds += "</td><td><input type='button' id='btnPay' class='button' value='Pay'  style='background-color: green;'   style='color: yellow;'  onclick='getinstalmentfee();'/></td>";
                            }
                        }
                        else if (i == 1) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Months Fee</td>";
                            if (parseInt(msg.d[z].num) != 1) {
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].TutionFee;
                                if (parseInt(msg.d[z].TutionFee) == 0) {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Paid' disabled='disabled' style='background-color: white;' onclick='getinstalmentfee();' /></td>";
                                } else {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Pay'  style='background-color: green;'  onclick='getinstalmentfee();' /></td>";
                                }
                            }
                        }
                        else if (i == 2) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Term I Fee</td>";
                            if (parseInt(msg.d[z].num) != 1) {
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ExaminationFee;
                                if (parseInt(msg.d[z].ExaminationFee) == 0) {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Paid' disabled='disabled' style='background-color: white;' onclick='getinstalmentfee();'/></td>";
                                } else {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Pay'  style='background-color: green;'  onclick='getinstalmentfee();'/></td>";
                                }
                            }
                        }
                        else if (i == 3) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Term II Fee</td>";
                            if (parseInt(msg.d[z].num) != 1) {
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].TermFee2;
                                if (parseInt(msg.d[z].TermFee2) == 0) {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Paid' disabled='disabled' style='background-color: white;' onclick='getinstalmentfee();'/></td>";
                                } else {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Pay'   style='background-color: green;'  onclick='getinstalmentfee();'/></td>";
                                }
                            }
                        }
                        else if (i == 4) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Computer Fee</td>";
                            if (parseInt(msg.d[z].num) != 1) {
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ComputerFee;
                                if (parseInt(msg.d[z].ComputerFee) == 0) {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' disabled='disabled' style='background-color: white;' value='Paid' onclick='getcomputerentr();'/></td>";

                                } else {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Pay'   style='background-color: green;' onclick='getcomputerentr();'/></td>";
                                }
                            }
                        }
                        else if (i == 5) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Examination Fees</td>";
                            if (parseInt(msg.d[z].num) != 1) {
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ExamFee;
                                if (parseInt(msg.d[z].ExamFee) == 0) {
                                    tds += "</td><td><input type='button' id='btnPay' class='button'  disabled='disabled' style='background-color: white;' value='Paid' onclick='getinstalmentfee();' /></td>";
                                } else {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Pay'   style='background-color: green;'  onclick='getinstalmentfee();' /></td>";
                                }
                            }
                        }
                        else if (i == 6) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Bus Fee</td>";
                            if (parseInt(msg.d[z].num) != 1) {
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Busfee;
                                if (parseFloat(msg.d[z].Busfee) == 0) {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' disabled='disabled' style='background-color: white;' value='Paid' onclick='getbusentry();' /></td>";

                                } else { tds += "</td><td><input type='button' id='btnPay' class='button'  value='Pay'  style='background-color: green;'   onclick='getbusentry();' /></td>"; }

                            }
                        }
                        else if (i == 7) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Day Boarding Fee</td>";
                            if (parseInt(msg.d[z].num) != 1) {
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].DanceFee;
                                if (parseFloat(msg.d[z].DanceFee) == 0) {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' disabled='disabled' style='background-color: white;' value='Paid' onclick='getdancedaybording();' /></td>";
                                } else {
                                    tds += "</td><td><input type='button' id='btnPay' class='button' value='Pay'  style='background-color: green;'  onclick='getdancedaybording();' /></td>";
                                }
                            }
                        }
                        else if (i == 8) {
                            tds += "<td>";
                            tds += i + 1;
                            tds += "</td><td>Pay</td>";

                            tds += "<td> <input type='button' id='btnPay' class='button' value='Pay' />";

                            tds += "</td>";

                        }
                        tds += "</tr>";

                        // tds += msg.d[msg.d.length - 1].GrandTotal;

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
//        function addTableRowPending(jQtable, msg) {
//            var table = document.getElementById(jQtable.replace('#', ''));
//            var Totalfee = 0;
//            jQtable = $(jQtable);
//            for (var z = 0; z < msg.d.length; z++) {
//                var count = table.rows.length;
//                jQtable.each(function () {
//                    var $table = $(this);
//                    // Number of td's in the last table row         
//                    var n = $('tr:last td', this).length + 1;
//                    var tds;
//                    if (((count) % 2) === 0)
//                        tds = "<tr class='odd'>";
//                    else
//                        tds = "<tr class='even'>";

//                    for (var i = 0; i < n; i++) {

//                        switch (i) {

//                            case 0:
//                                tds += "<td style='width:5%;'align='center'>";
//                                tds += count;
//                                tds += "</td>";
//                                break;
//                            case 1:
//                                tds += "<td style='width:21%;'align='left' >";
//                                tds += msg.d[z].Name;
//                                tds += "</td>";
//                                break;
//                            case 2:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].RollNumber;
//                                tds += "</td>";
//                                break;
//                            case 3:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].strClass;
//                                tds += "</td>";
//                                break;
//                            case 4:
//                                if (parseInt(msg.d[z].num) == 1)
//                                    tds += "<td style='width:65%;color:red;font-weight:bold;' colspan='8' align='center' >RTE";
//                                else
//                                    tds += "<td style='width:10%;'align='left' >";
//                                tds += msg.d[z].uniform;
//                                tds += "</td>";
//                                break;
//                            case 5:
//                                if (parseInt(msg.d[z].num) != 1) {
//                                    tds += "<td style='width:10%;'align='left' >";
//                                    tds += msg.d[z].BookName;
//                                    tds += "</td>";
//                                }
//                                break;
//                            case 6:
//                                if (parseInt(msg.d[z].num) != 1) {
//                                    tds += "<td style='width:5%;'align='right' >";
//                                    tds += msg.d[z].TermFee2.toFixed(2);
//                                    tds += "</td>";
//                                }
//                                break;
//                            case 7:
//                                debugger;
//                                if (parseInt(msg.d[z].num) != 1) {
//                                    tds += "<td style='width:5%;'align='right' >";
//                                    tds += msg.d[z].InstallmentFee.toFixed(2);
//                                    tds += "</td>";
//                                }
//                                break;
//                            case 8:
//                                if (parseInt(msg.d[z].num) != 1) {
//                                    tds += "<td style='width:10%;'align='left' >";
//                                    tds += msg.d[z].ExamType;
//                                    tds += "</td>";
//                                }
//                                break;
//                            case 9:
//                                if (parseInt(msg.d[z].num) != 1) {
//                                    tds += "<td style='width:10%;'align='left' >";
//                                    tds += msg.d[z].Destination;
//                                    tds += "</td>";
//                                }
//                                break;
//                            case 10:
//                                if (parseInt(msg.d[z].num) != 1) {
//                                    tds += "<td style='width:10%;'align='left' >";
//                                    tds += msg.d[z].Source;
//                                    tds += "</td>";
//                                }
//                                break;
//                            case 11:
//                                if (parseInt(msg.d[z].num) != 1) {
//                                    tds += "<td style='width:10%;'align='right' >";
//                                    tds += msg.d[z].GrandTotal.toFixed(2);
//                                    Totalfee += msg.d[z].GrandTotal;
//                                    tds += "</td>";
//                                }
//                                break;
//                        }
//                    }
//                    tds += '</tr>';

//                    if ($('tbody', this).length > 0) {
//                        $('tbody', this).append(tds);
//                    }
//                    else {
//                        $(this).append(tds);
//                    }
//                });
//            }
//        }        
        </script>

        <input type="hidden" id="hisssssss" enableviewstate="true" />  
          <input type="hidden" id="Hidden1" enableviewstate="true" />  
        <div id="update" class="assessment-wrapper">
            <div class="assessment-card">
                
                <div class="assessment-header">
                    <div class="header-title">
                        <h1><i class="fa-solid fa-clock-rotate-left"></i> Pending Fee Details</h1>
                    </div>
                </div>

                <div id="Message" class="header" style="display: none; text-align: center; padding: 30px; font-weight: bold; color:red; background: #fff5f5; border-radius: 12px; margin: 20px 0;">
                    <i class="fa-solid fa-circle-exclamation"></i> Record not found.
                </div>

                <div id="Pending" style="display:none;">
                    <h3 class="section-title"><i class="fa-solid fa-user-graduate"></i> Student Information</h3>
                    <div class="table-resp-container">
                        <table id="Table1" class="data-table">
                            <tr>
                                <td style="width: 19%;">Student Code</td>
                                <td style="width: 25%;">Student Name</td>
                                <td style="width: 10%;">Roll No</td>
                                <td style="width: 15%;">Standard</td>
                                <td style="width: 15%;">Contact No</td>
                            </tr>
                        </table>
                    </div>

                    <h3 class="section-title"><i class="fa-solid fa-file-invoice-dollar"></i> Pending Fees Breakdown</h3>
                    <div class="table-resp-container" style="margin-bottom: 0;">
                        <table id="autocompletePending" class="data-table">
                            <tr>
                                <td style="width: 8%;">Sr No.</td>
                                <td style="width: 60%;">Heads</td>
                                <td style="width: 15%;">Balance</td>
                                <td style="width: 13%;">Payment</td>
                            </tr>
                        </table>
                    </div>
                    
                    <div class="table-resp-container" id="auto" style="border-top-left-radius: 0; border-top-right-radius: 0; border-top: none;">
                        <table class="data-table">
                            <tr>
                                <td colspan="3" style="text-align: right;"><strong>Grand Total</strong></td>
                                <td style="font-weight:bold; color: #dc2626; width: 13%;" id="total1"></td>
                            </tr>
                        </table>
                    </div>
                </div>  
            </div>     
        </div>     
    </form>       
    </script>
</asp:Content>
