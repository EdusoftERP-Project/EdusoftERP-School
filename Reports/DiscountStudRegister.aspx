<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="DiscountStudRegister.aspx.cs" Inherits="DiscountStudRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#autocompleteTable').hide();
             $('#autocompleteTable1').show();
            GetAcadmicyear()
            fngetbatchcode("4");
            $('#ddlacadmicyear').focus();
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

        });
        function fngetBatchCodeOnKeyPress(control) {
            if (control != "") {
                $.ajax
			({
			    type: "POST",
			    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
			    data: "{BatchCode:'" + control + "'}",
			    contentType: "application/json; charset=utf-8",
			    dataType: "json",
			    success: function (msg) {
			        $('#txtbatchno').autocomplete
					({
					    source: msg.d,
					    selectFirst: true,
					    select: function (event, ui) {
					        var loc_array = $('#txtbatchno')[0].value.split('|');
					        $('#txtbatchno')[0].value = loc_array[0];
					        fngetStandard($('#txtbatchno')[0].value);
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
//        function OnRadioClick(ratio) {
//            debugger;
//            if (ratio.value == "2") {
//                $('#rbtexisting').prop('checked', 'checked');
//                $('#rbtnew').prop('checked', null);
//                $('#autocompleteTable1').show();
//                $('#autocompleteTable').hide();
//            }
//            else {
//                $('#rbtnew').prop('checked', 'checked');
//                $('#rbtexisting').prop('checked', null);
//                $('#autocompleteTable1').hide();
//                $('#autocompleteTable').show();
//            }
//            $('#ddlbatch').val("0");
//            $('#ddlclass').get(0).options.length = 0
//            $('#ddlclass').get(0).options[0] = new Option("YYY", "0");
//            //           $('#ddldivision').get(0).option[0]=new option("Select","0");
//            $('#ddldivision').val("0");
//            deleteRow('autocompleteTable');
//            deleteRow('autocompleteTable1');
//            $('#ddlacadmicyear').focus();
//        }
        function GetDiscountedDetails() {
            $('#wait').show();
            deleteRow('autocompleteTable');
            if ($('input[name=radiobutton]:checked').val() == "2") {
                deleteRow('autocompleteTable1');
            }
            $.ajax
		({
		    type: "POST",
		    data: "{Academic_year:'" + $('#ddlacadmicyear option:selected').val() + "',BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Discount_type:" + $('input[name=radiobutton]:checked').val() + ",Active:'" + $('#ddlactive option:selected').val() + "'}",
		    url: "DiscountStudRegister.aspx/GetDiscountedDetails",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg != "null" && msg != null) {
		            if (msg.d != "null" && msg.d != null) {
		                if (msg.d.length > 0) {
		                    addTableRowDetails('#autocompleteTable', msg);
		                    if ($('input[name=radiobutton]:checked').val() == "2") {
		                        addTableRowDetails1('#autocompleteTable1', msg);
		               
		                    }
		                    $('#btndownload').attr('disabled', null);
		                    $('#btnview').attr('disabled', null);
		                    $('#wait').hide();
		                }
		                else {

		                    $('#btndownload').attr('disabled', 'disabled');
		                    $('#wait').hide();
		                    jAlert('Record is not there.', 'Information Message', function (r) {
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
		        $('#wait').hide();
		    }
		});
        }
        function addTableRowDetails(jQtable, msg) {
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
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:7%;'align='center'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            //								 case 2: 
                            //									tds += "<td style='width:5%;' >"; 
                            //									tds += msg.d[z].GRNumber; 
                            //									tds += "</td>"; 
                            //									break;   
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
//                            case 6:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].NO;
//                                tds += "</td>";
//                                break;
//                            case 6:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].DiscountAmount;
//                                tds += "</td>";
//                                break;
                         
                         
                       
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
        }         
        function addTableRowDetails1(jQtable, msg) {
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
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 3:
                            if (msg.d[z].BranchName == "True") {
                                tds += "<td style='width:25%; color:red; 'align='left' >";
                                tds += msg.d[z].Name + ' (Cancelled)';
                                tds += "</td>";
                                }
                                else {
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                }
                                break;
                            //								 case 2:  
                            //									tds += "<td style='width:5%;' >";  
                            //									tds += msg.d[z].GRNumber;  
                            //									tds += "</td>";  
                            //									break;    
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                         
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].uniform;
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].size;
                                tds += "</td>";
                                break;

                            case 8:
                                tds += "<td style='width:5%;'align='right' >";
                                if (msg.d[z].num == 1)
                                    tds += msg.d[z].DiscountFee+".00";
                                else
                                // tds += msg.d[z].DiscountFee + "%";
                                    tds += msg.d[z].DiscountFee+".00";
                                //								tds +=  msg.d[z].DiscountFee ;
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
                            tds += "<td colspan='8' align='right'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].BalanceFee) + ".00</b>";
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
        //Downloadfile.aspx?Heading=Daily Collection Register&Name=Daily Collection Register
        function DownloadFile() {
            $('#wait').show();
            if ($('input[name=radiobutton]:checked').val() == "1") {
                window.location = 'Downloadfile.aspx?Heading=RTE Student Register&Name=RTE Student Register';
                $('#wait').hide();
            }
            else {
                window.location = 'DiscountStudRegister.aspx?Heading=Concession Student Report&Name=Concession Student Report';
                $('#wait').hide();
            }
            //            $.ajax
            //            ({
            //                type: "POST",
            //                url: "BusFeeRegister.aspx/getdownloadfile",
            //                data: "{Batch:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
            //                contentType: "application/json;charset=utf-8",
            //                dataType: "json",
            //                success: function(msg) 
            //                {
            //                    if (msg.d == "success")
            //                    {
            //                        getExcelFile(0);
            //                    }
            //                    else
            //                    {
            //                        jAlert('Error While Generation Report', 'Error Message', function(r) {
            //                        });
            //                    }
            //                },
            //                error: function() 
            //                {
            //                    $('#btndownload').attr('disabled', 'disabled');
            //                    $('#btnview').attr('disabled', 'disabled');
            //                }
            //            });
        }

         function GetAcadmicyear() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "DiscountStudRegister.aspx/GetAcadmicyear",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlacadmicyear").empty();
                    $("#ddlacadmicyear").append("<option value='0'>SELECT</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlacadmicyear").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                    });
                },
                
            });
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=DiscountStudentRegister.xls'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{Discount_type:" + $('input[name=radiobutton]:checked').val() + "}",
                url: "DiscountStudRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Reports/ReportViewer.aspx?FileName=ConcessionStudentReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Concession Student Report </span>--%>
    <div class="header" style="padding-left: 38%; display:none; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;RTE CONCESSION 
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" / checked="checked">&nbsp;&nbsp;MANAGMENT CONCESSION</div>
    <div class="form">
        <table class="data-table" style="width: 100%;">

         <tr>
                <td align="right" class="Label" style="width: 35%">
                    Academic Year
                </td>
                <td style="width: 15%">
                    <select id="ddlacadmicyear" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                    <%-- <td id="Td1" align="left" colspan="2">
                </td>--%>
           <%-- </tr>

            <tr>--%>
                <td class="Label" align="right" style="width: 15%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 35%;">
                    <select id="ddlbatch" style="width: 150px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <%--<td align="left">
                    &nbsp;
                </td>--%>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
           <%-- </tr>
            <tr>--%>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="1">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                       <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
            <td class="Label" align="right" style="width: 15px;">
                    Active/Inactive&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select id="ddlactive" style="width: 150px;" class="form-control input-sm">
                     <option value="9">All</option>
                        <option value="0" >Active</option>
                        <option value="1">InActive</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="GetDiscountedDetails();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" disabled="disabled"
                        onclick="DownloadFile()" />
                    <input class="button btn-danger" id="Button4" value="Clear" type="button"style="background-color:lightgrey; border-color:green;" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 2%; color:#2A11CB ;font-weight: bold;" align="left">
                    Sr No.
                </td>
                       <td style="width: 5%; color:#2A11CB ;font-weight: bold;" align="left">
                   Date
                </td>
                       <td style="width: 6%;color:#2A11CB ; font-weight: bold;" align="left">
                 Receipt No.
                </td>
                <%--<td style="width: 5%;">
                    Student Code
                </td>--%>
                <td style="width: 15%; color:#2A11CB ;font-weight: bold;" align="left">
                    Student Name
                </td>
                <%--<td style="width: 5%;">
                    GR
                </td>--%>
                <td style="width: 3%; color:#2A11CB ;font-weight: bold;" align="left">
                    Standard/Div
                </td>
                <td style="width: 8%; color:#2A11CB ;font-weight: bold;" align="left">
                   Roll No.
                </td>
               <%-- <td style="width: 8%; font-weight: bold;" align="center">
                    Discount Amount
                </td>--%>
            </tr>
        </table>
        <table id="autocompleteTable1" class="data-table" style="width: 100%; display: none;">
            <tr>
                <td style="width: 2%; color:#2A11CB ;font-weight: bold;" align="left">
                    Sr.No
                </td>
                    <td style="width: 5%; color:#2A11CB ;font-weight: bold;" align="left">
                    Date
                </td>
                           
                    <td style="width: 6%; color:#2A11CB ;font-weight: bold;" align="left">
                    Receipt No.
                </td>
                <td style="width: 15%; color:#2A11CB ;font-weight: bold;" align="left">
                    Student Name
                </td>
                <%--<td style="width: 5%;">
                    GR
                </td>--%>
                <td style="width: 8%;color:#2A11CB ; font-weight: bold;" align="left">
                    Standard/Div
                </td>
                <td style="width: 5%; color:#2A11CB ;font-weight: bold;" align="left">
                    Roll No.
                </td>
                <td style="width: 8%;color:#2A11CB ; font-weight:bold;"  align="left">
                 Fee Type
                </td>
                 <td style="width: 8%;color:#2A11CB ; font-weight: bold;" align="left">
                    Description
                </td>
                <td style="width: 8%; color:#2A11CB ;font-weight: bold;" align="right">
                    Concession Amount
                </td>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
