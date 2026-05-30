<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ElegibilityCasesStudentList.aspx.cs" Inherits="Reports_ElegibilityCasesStudentList"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript">
        $(document).ready(function() {
            //fngetbatchcode($('#txtbatchcode'));
            $('#txtbatchcode').bind('keyup', function(e) {
                if ($('#txtbatchcode')[0].value != "") {
                    if ($('#txtbatchcode')[0].value.length >= 1) {
                        fngetBatchCodeOnKeyPress($('#txtbatchcode'));
                    }
                }
            });


            $("#txtbatchcode").focus();

                

            $('#txtbatchcode').bind('keydown', function(e) {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbatchcode')[0].value == "") {
                        jAlert('Please enter value', 'Warning Message', function(r) {
                            $('#txtbatchcode').focus();
                        });
                        return;
                    }
                }
            });

        });


        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCode",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                    });
                    return;
                }
            });
        }

        function fngetdata() {
            debugger;
            if ($('#txtbatchcode')[0].value == "") {
                jAlert('Please enter batch code.', 'Information Message', function(r) {
                    $('#txtbatchcode').focus();
                });
                return;
            }
            if ($('#txtbatchcode')[0].value == "11") {
                $('#chkgrnumber').attr('checked', true);
                $('#chkprnnumber').attr('checked', false);
            }
            if ($('#txtbatchcode')[0].value == "14") {
                $('#chkprnnumber').attr('checked', true);
                $('#chkgrnumber').attr('checked', false);
            }
            var strcheck = "";
            $('#tablecheckbox input:checkbox').each(function(index) {
                var checkbox = $(this)[0];
                if (checkbox.checked) {
                    $('#' + checkbox.value).show();
                    if (strcheck == "")
                        strcheck = checkbox.value;
                    else
                        strcheck += "," + checkbox.value;
                } else
                    $('#' + checkbox.value).hide();

            });

            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#txtbatchcode')[0].value + "',checkbox:'" + strcheck + "'}",
                url: "ElegibilityCasesStudentList.aspx/Getstudentstatus",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg, strcheck);

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                deleteRow('autocompleteTable');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchcode').focus();
                                });
                            }
                        }
                        else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            deleteRow('autocompleteTable');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtbatchcode').focus();
                            });
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    deleteRow('autocompleteTable');
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg, strcheck) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            if ($("#txtbatchcode")[0].value.toLowerCase() == "" || $("#txtbatchcode")[0].value.toLowerCase() == "yyy" || $("#txtbatchcode")[0].value.length == 2)
                $("#tdbatch").show();
            else
                $("#tdbatch").hide();

            if ($("#txtbatchcode")[0].value.toLowerCase() == "yyy") {
                $("#tdboard").show();
                $("#tduniversity").show();
            }
            else {
                //       if($("#txtbatchcode")[0].value == "14" || $("#txtbatchcode")[0].value == "15" && $("#txtbatchcode")[0].value.length >= 2)
                if (msg.d[0].Stream != '' || msg.d[0].Stream != '' || $("#txtbatchcode")[0].value.toLowerCase() == "yyy") {
                    $("#tduniversity").show();
                    $("#tdboard").hide();
                    $("#tdGR").hide();
                    $("#tdPRN").show();            
                }
                else {
                    $("#tduniversity").hide();
                    $("#tdboard").show();
                    $("#tdGR").show();
                    $("#tdPRN").hide();               
                }
            }

            // alert(strcheck);
            var array = strcheck.split(",");
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
                    debugger;
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    tds += "<td style='width:5%;'align='center'>";
                    tds += count;
                    tds += "</td>"
                    if ($("#txtbatchcode")[0].value.toLowerCase() == "" || $("#txtbatchcode")[0].value.toLowerCase() == "yyy" || $("#txtbatchcode")[0].value.length == 2) {
                        tds += "<td style='width:5%;'align='left' >";
                        tds += msg.d[z].BatchCode;
                        tds += "</td>";
                    }
                    // for (var i = 0; i < n; i++) {
                    for (var i = 0; i < array.length; i++) {
                        debugger;
                        switch (array[i]) {
                            case "1":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case "2":
                                tds += "<td style='width:30%;' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case "3":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;

                            case "4":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case "5":
                                tds += "<td style='width:30%;'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                            case "6":
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;
                            case "7":
                                if (msg.d[z].Stream != '' || msg.d[z].Stream != '' || msg.d[z].Stream !='' || $("#txtbatchcode")[0].value.toLowerCase() == "yyy") {
                                    tds += "<td style='width:20%;'align='left' >";
                                    tds += msg.d[z].Remarks;
                                    tds += "</td>";

                                }
                                break;
                            case "8":
                                if (msg.d[z].Stream != '' || msg.d[z].Stream != '' || $("#txtbatchcode")[0].value.toLowerCase() == "yyy") {
                                    tds += "<td style='width:20%;'align='left' >";
                                    tds += msg.d[z].Remark1;
                                    tds += "</td>";

                                }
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
        function fnReport() {
            //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
            document.body.style.cursor = "wait";

            $('#btndownload').attr('disabled', 'disabled');
            var strcheck = "";
            $('#tablecheckbox input:checkbox').each(function(index) {
                var checkbox = $(this)[0];
                if (checkbox.checked) {
                    $('#' + checkbox.value).show();
                    if (strcheck == "")
                        strcheck = checkbox.value;
                    else
                        strcheck += "," + checkbox.value;
                }
            });
            $.ajax({
                type: "POST",
                url: "ElegibilityCasesStudentList.aspx/CreateReport",
                // data:"{checkbox:'"+strcheck+"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    //getExcelFile(0);
                    document.body.style.cursor = "default";
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "Success") {
                                jAlert('Report File Created.', 'Information Message', function(r) {
                                    getExcelFile(0);
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnclear').focus();
                                });
                            }
                            else {
                                jAlert('Error while creating file.', 'Information Message', function(r) {
                                    $('#btndownload').prop('disabled', null);
                                    $('#btndownload').focus();
                                });
                            }
                        }
                    }
                    //window.open('../reports/ReportViewer.aspx?FileName=DailyCollectionRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function(msg) {
                    jAlert('Error while creating file.', 'Error Message', function(r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });

        }

        function ClearForm() {
            deleteRow('autocompleteTable');
            $('#txtbatchcode')[0].value = "YYY";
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=elegibilitystudentcasesreport.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "ElegibilityCasesStudentList.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {

                    window.open('../reports/ReportViewer.aspx?FileName=ArrearsReports.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {

                    //$('#btndownload').attr('disabled', 'disabled');
                    //$('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

        function fngetexcel() {
            debugger;

            window.location = 'ElegibilityCasesStudentList.aspx?Heading=SummaryReport&Name=Arrears Report';

        }   


    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
        <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Elegibility Case Studentlist </span>

<%--    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>REPORT</a></li>
            <li><a href="#" style="z-index: 8;">ELEGIBILITY CASE STUDENT LIST</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>--%>
    <div class="LeftColumn">
    </div>
    <div class="RightColumn">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td style="height: 1px;" colspan="4">
                </td>
                <td rowspan="7" align="left" style="width: 50%;">
                    <table class="notes" id="tablecheckbox">
                        <tr>
                            <td class="Label">
                                Roll Number
                            </td>
                            <td>
                                <input type="checkbox" id="chkrn" class="inputCheckbox" checked="checked" value="1"
                                    disabled="disabled" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                               Student Name
                            </td>
                            <td>
                                <input type="checkbox" id="chkname" class="inputCheckbox" checked="checked" value="2"
                                    disabled="disabled" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                               Student Code
                            </td>
                            <td>
                                <input type="checkbox" id="chkcode" class="inputCheckbox" checked="checked" value="3" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                GR Number
                            </td>
                            <td align="left">
                                <input type="checkbox" id="chkgrnumber" class="inputCheckbox" checked="checked" value="4" />
                            </td>
                        </tr>
                            <tr>
                            <td class="Label">
                               PRN
                            </td>
                            <td align="left">
                                <input type="checkbox" id="chkprnnumber" class="inputCheckbox"checked="checked"  value="4" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Address
                            </td>
                            <td>
                                <input type="checkbox" id="chkaddress" class="inputCheckbox" checked="checked" value="5" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Contact No
                            </td>
                            <td>
                                <input type="checkbox" id="chkcontact" class="inputCheckbox" checked="checked" value="6" />
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                Board
                            </td>
                            <td>
                                <input type="checkbox" id="chkschoolname" class="inputCheckbox" checked="checked"
                                    value="7" disabled="disabled"/>
                            </td>
                        </tr>
                        <tr>
                            <td class="Label">
                                University
                            </td>
                            <td>
                                <input type="checkbox" id="chkuniversityname" class="inputCheckbox" checked="checked"
                                    value="8" disabled="disabled"/>
                            </td>
                        </tr>
                       <%-- <tr>
                            <td class="Label">
                                Birth Date
                            </td>
                            <td>
                                <input type="checkbox" id="chkbirthdate" class="inputCheckbox" checked="checked"
                                    value="8" />
                            </td>
                        </tr>--%>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 27%;" colspan="3">
                    For Batch&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" value="YYY"/>
                </td>
               
            </tr>
            <%--<tr>
                <td class="Label" align="right">
                    For School&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtschool" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left" colspan="3">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;BATCH
                </td>
            </tr>--%>
          <%--  <tr>
                <td class="Label" align="right">
                    For Gender&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtsex" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left" colspan="3">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;GENDER
                </td>
            </tr>--%>
             <%-- <tr>
                <td class="Label" align="right">
                    Birth Date To&nbsp;&nbsp;
                </td>
                <td align="left" colspan="4">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
               <td class="Label" align="right">
                    To
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>--%>
            <tr>
          
            <td colspan="4" align="center">
                   

                    <input class="button" id="btndownload" style=" display:none;" value="DownLoad File" type="button" disabled="disabled"  onclick="fnReport();" />


                     <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />




                     <input class="button" id="Button1" value="Display" style=" background: orange" type="button" disabled="disabled"  onclick="ShowmodaldialogueBox();" />
                  <input class="button" id="btnbtndownload" value="Excel"   style=" background: green" type="button" disabled="disabled" onclick="fngetexcel();" />


                    


                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='Reportmenu.aspx'" />
            </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%; font-weight:bold; color:Blue;">
                    Sr
                </td>
                <td style="width: 5%; font-weight:bold; color:Blue;" id="tdbatch">
                    Section
                </td>
                <td style="width: 9%; font-weight:bold; color:Blue;" id="1">
                    Roll Number
                </td>
                <td style="width: 20%; font-weight:bold; color:Blue;" id="2">
                    Student Name
                </td>
                <td style="width: 7%; font-weight:bold; color:Blue;" id="tdGR">
                    Gr No
                </td>
                    <td style="width: 5%; font-weight:bold; color:Blue;" id="tdPRN">
                  PRN
                </td>
                <td style="width: 10%; font-weight:bold; color:Blue;" id="3">
                   Student Code
                </td>
                <td style="width: 30%; font-weight:bold; color:Blue;" id="5">
                    Address
                </td>
                <td style="width: 5%; font-weight:bold; color:Blue;" id="6">
                    Contact
                </td>
                <td style="width: 20%; font-weight:bold; color:Blue;" id="tdboard">
                    Board
                </td>
                <td style="width: 20%; font-weight:bold; color:Blue;" id="tduniversity">
                    University
                </td>
               <%-- <td style="width: 15%;" id="7">
                    Birth Date
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
