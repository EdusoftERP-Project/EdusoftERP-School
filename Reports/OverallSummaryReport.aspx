<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="OverallSummaryReport.aspx.cs" Inherits="Reports_OverallSummaryReport"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<script type="text/javascript">
        $(document).ready(function() {

//            var array;
//            array = new Array("A", "B", "C", "D");
//            autocomplete($('#txtdivision'), array);
            $('#wait').hide();
            $('#ddldivision').get(0).options.length=0;
            $('#ddldivision').get(0).options[0] = new Option("YYY", "0");
            fngetbatchcode("4");
            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function() 
		    {
			    deleteRow('autocompleteTable');
			    if ($(this).val() != "0") 
			    {
				    fngetStandard($('#ddlbatch option:selected').text());
			    }
		    });
            $('#ddlclass').bind("change", function() {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

        });
        function fngetBatchCodeOnKeyPressed(control) {
            if ($(control)[0].value != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $(control).autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#hiddenbatchid')[0].value = LTrim(RTrim(loc_array[5]));
                                
                                return false;
                            }
                        });
                    },
                    error: function(msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
               
        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "OverallSummaryReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function () {
                    window.open('ReportViewer.aspx?filename=OverallSummaryReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    $('#wait').hide();
                    $('#btnview').attr('disabled', 'disabled');
                }

            });
        }
      
        function fndownload() 
        {
            DownloadFile();
        }
        function fngetdata() {
            $('#wait').show();
            debugger;
          
            var activity;
            deleteRow('autocompleteTable');
            $.ajax
	        ({
	            type: "POST",
	            data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "', student:'" + $('#txtstudent')[0].value + "'}",
	            url: "OverallSummaryReport.aspx/GetActivity",
	            contentType: "application/json;charset=utf-8",
	            dataType: "json",
	            success: function (msg) {
	                debugger;
	                if (msg != "null" && msg != null) {
	                    if (msg.d.length > 0) {
	                        $('#autocompleteTable').show();
	                        addTableRow('#autocompleteTable', msg);
	                        $('#btndownload').attr('disabled', null);
	                        $('#btnview').attr('disabled', null);
	                        $('#wait').hide();
	                    }
	                    //else {
	                    //    $('#btndownload').attr('disabled', 'disabled');
	                    //    $('#btnview').attr('disabled', 'disabled');
	                    //    jAlert('Record not found.', 'Information Message', function (r) {
	                    //        $('#wait').hide();
	                    //    });
	                    //}
	                    else {
	                        jAlert('Record not found.', 'Information Message', function (r) {
	                            $('#wait').hide();
	                        });
	                    }
	                }
	                else {	                   
	                    jAlert('Record not found.', 'Information Message', function (r) {
	                        $('#wait').hide();
	                    });
	                }
	            },
	            error: function (msg) {
	                alert(msg.d);
	                $('#btndownload').attr('disabled', 'disabled');
	                $('#btnview').attr('disabled', 'disabled');
	                $('#wait').hide();
	            }
	        });
        }
        function addTableRow(jQtable, msg) {
            debugger;
            //var len=msg.d.length;
            //alert(len);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var srno = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                if (z > 0) {
                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode) {
                        srno = srno;
                    }
                    else {
                        srno = srno + 1;
                    }
                }
                else {
                    srno = srno + 1;
                }


                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((srno) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var j = 0; j < n; j++) {

                        switch (j) {
                            case 0:
                                tds += "<td style='width:10%;'align='center' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += srno;
                                }
                                else
                                    tds += srno;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].strClass;
                                }
                                else
                                    tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:10%;' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].GRNumber;
                                }
                                else
                                    tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                if (msg.d[z].BranchName == "True") {
                                    tds += "<td style='width:30%; color:red;'align='left' >";
                                    if (z > 0) {
                                        if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                            tds += "";
                                        else
                                            tds += msg.d[z].Name + ' (Cancelled)';
                                    }
                                    else
                                        tds += msg.d[z].Name + ' (Cancelled)';
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:30%;'align='left' >";
                                    if (z > 0) {
                                        if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                            tds += "";
                                        else
                                            tds += msg.d[z].Name;
                                    }
                                    else
                                        tds += msg.d[z].Name;
                                    tds += "</td>";
                                }
                                break;


                            case 6:
                                tds += "<td style='width:10%;' align='right'>";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode && msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].TotalFee + ".00";
                                }
                                else
                                    tds += msg.d[z].TotalFee + ".00";
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:30%;'align='right' >";
                                tds += msg.d[z].DiscountFee + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].lateFee + ".00";  //latefee
                                tds += "</td>";
                                break;

                            case 10:
                                tds += "<td style='width:10%;' align='right'>";
                                tds += msg.d[z].bookfees + ".00"; //bounced
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:30%;'align='left' >";
                                tds += msg.d[z].Source; //paymentmode
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].ReceiptNo;  //receiptno
                                tds += "</td>";
                                break;

                            case 14:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].FeeType;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].Month_String;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].Monday;
                                tds += "</td>";
                                break;

                            case 17:
                                tds += "<td style='width:10%;'  align='right'>";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].PaidFeeNEW + ".00";
                                }
                                else
                                    tds += msg.d[z].PaidFeeNEW + ".00"; //balancefee
                                tds += "</td>";
                                break;

                            case 18:
                                tds += "<td style='width:30%;'align='right' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].BalanceFee + ".00";
                                }
                                else
                                    tds += msg.d[z].BalanceFee + ".00";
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
                debugger;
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
                            tds += "<td style='font-weight:bold;' colspan='6' align='center'>TOTAL";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;'  colspan='1' align='right'>" + (msg.d[msg.d.length - 1].GrandTotal) + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].GrandDiscount) + ".00";
                            tds += "</td>";
                            break;

                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].GrandPaid) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].GrandOther) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].GrandBook) + ".00";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>";
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>";
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>";
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>";
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].GrandTotalPaidFee) + ".00";
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].GrandBalance) + ".00";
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
        function DownloadFile() 
        {

            $.ajax
            ({
                type: "POST",
                url: "OverallSummaryReport.aspx/ViewFile",
                data: "{batchcode:'" + $('#ddlbatch option:selected').val() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d == "success")
                        getExcelFile(0);
                    else
                        jAlert('Error While Generation Report', 'Error Message', function(r) {
                        });
                },
                error: function() {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });


        }
        function ClearForm() {
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#btnsubmit').attr('disabled', null);
            $('#ddlbatch').val("0");
            fngetbatchcode("4");
            $('#ddlclass').get(0).options.length = 0;
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            deleteRow('autocompleteTable');
            $('#ddlbatch').focus();
        }        

        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0; //encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=activityRegister.xls'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
                
                
                function fngetexcel() {
            debugger;
         
                window.location = 'OverallSummaryReport.aspx?Heading=OverallSummaryReport&Name=Overall Summary Report';
            
        }     
    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
 <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Overall Summary Report </span>--%>
    <div class="header" style="padding-left:38%;background-color:#060613;  display:none;">
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right" style="width:35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td colspan="1"  style="width:15%;">
                    <select id="ddlbatch" style="width: 140px;">
                        <option value="0">Select</option>
                    </select>
                </td>
           <%-- </tr>
            <tr>--%>
                <td class="Label" align="right" style="width:15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1" style="width:35%;">
                    <select id="ddlclass" style="width: 140px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width:35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width:15%;">
                    <select id="ddldivision" style="width: 140px;">
                       <option value="0">YYY</option>
                    </select>
                </td>
        <%--    </tr>
            <tr>--%>
            <td class="Label" align="right" style="width: 15%;">
                    For Student&nbsp;&nbsp;
                </td>
                <td style="width: 35%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width: 140px" />
                </td>
               <%-- <td colspan="4" style="height: 10px;">
                </td>--%>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetexcel();"
                        disabled="disabled" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <div id="name" >
            <table id="autocompleteTable" align="center" style="width: 100%;" class="data-table">
                <tr>
                   
                <td style="width: 5%; color:Blue; font-weight:bold;" align="center">
                <b>Sr No</b>
                </td>
                <td  style="width: 5%; color:Blue; font-weight:bold;" align="center">
                    <b>Standard/Div</b>
                    </td>
                     <td  style="width: 5%; color:Blue; font-weight:bold;" align="center">
                        <b>Roll No</b>
                    </td>
                    <td  style="width: 5%; color:Blue; font-weight:bold;" align="center">
                        <b>GR No</b>
                    </td>
                    <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                        <b>Student Code</b>
                    </td>
                    <td  style="width: 20%; color:Blue; font-weight:bold;" align="center">
                        <b>Student Name</b>
                    </td>
                    
                    <td style="width: 10%; color:Blue; font-weight:bold;" align="center">
                       <b> Total Yearly Amount</b>
                    </td>
                    <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                        <b>Concession Amount</b>
                    </td>
                    <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                        <b>Received Amount</b>
                    </td>
                    <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                    <b>Late Fees</b>
                    </td>
                     <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                        <b>Cheque Bounced</b>
                    </td>
                    
                    <td style="width: 20%; color:Blue; font-weight:bold;" align="center">
                       <b>Payment Mode</b>
                    </td>
                    <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                        <b>Date</b>
                    </td>
                    <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                        <b>Receipt No</b>
                    </td>
                    <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                    <b>Type</b>
                    </td>
                     <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                    <b>Tuition Month</b>
                    </td>
                    <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                    <b>Comp Month</b>
                    </td>
                     <td  style="width: 10%; color:Blue; font-weight:bold;" align="center">
                        <b>Paid Fee</b>
                    </td>
                    
                    <td style="width: 10%; color:Blue; font-weight:bold;" align="center">
                       <b>Balance Fee</b>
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
