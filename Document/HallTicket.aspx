<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="HallTicket.aspx.cs" Inherits="Document_HallTicket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">

        $(document).ready(function () {
            $('#wait').hide();



//            $('#ddlclass').bind('change', function () {
//                debugger;
//                if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
//                    debugger;
//                    //                    $("option[value='5']").remove();
//                    //                    $("option[value='6']").remove();
//                    $("option[value='2']").remove();
//                    $("option[value='4']").remove();
//                    $("#ddlsemester").append('<option value="4">First Preliminary</option>');
//                    $("#ddlsemester").append('<option value="2">Second Preliminary</option>');


//                }
//                else {
//                    $("option[value='4']").remove();
//                    $("option[value='2']").remove();
//                    $("#ddlsemester").append('<option value="4">Second UNIT TEST</option>');
//                    $("#ddlsemester").append('<option value="2">Second TERM</option>');


//                }
            //            });


            $('#ddlclass').bind('change', function () {
                debugger;
                if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
                    debugger;
                    //                        $("option[value='2']").remove();
                    //                        $("option[value='4']").remove();

                    $("#ddlsemester option[value='2']").remove();
                    $("#ddlsemester option[value='4']").remove();

                    $("#ddlsemester").append('<option value="4">FIRST PRELIMINARY</option>');
                    $("#ddlsemester").append('<option value="2">SECOND PRELIMINARY</option>');


                }
                else {
                    $("#ddlsemester option[value='2']").remove();
                    $("#ddlsemester option[value='4']").remove();

                    $("#ddlsemester").append('<option value="4">SECOND UNIT TEST</option>');
                    $("#ddlsemester").append('<option value="2">SECOND TERM</option>');
                }


            });




            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            fngetbatchcode("1");
            $("#txtlastdateattended").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $('#ddlbatch').val("0");
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });
            $('#ddlbatch').focus();
        });
       
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:10,surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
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
        function fnGetStudentDetails() {
            $('#wait').show();
            if ($('#txtstudent')[0].value.toLowerCase() == "yyy") {
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select Section', 'Information Message', function (r) {

                        $('#ddlbatch').focus();
                        $('#btnsubmit').prop('disabled', null);
                    });
                    return;
                }
            }
            if ($('#txtstudent')[0].value.toLowerCase() == "yyy") {
                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select class', 'Information Message', function (r) {

                        $('#ddlclass').focus();
                        $('#btnsubmit').prop('disabled', null);
                    });
                    return;
                }
            }
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "HallTicket.aspx/GetstudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "',Isupdate:'" + $('input[name=radiobutton]:checked').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#autocompleteTable').show();
                                addTableRow('#autocompleteTable', msg);
                                $('#wait').hide();
                                if (image == "0") {
                                    $('#btndownload').attr('disabled', null);
                                    $('#wait').hide();
                                }
                                else {
                                    $('#btndownload').attr('disabled', false);
                                    $('#wait').hide();
                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#wait').hide();
                                }); return;
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#wait').hide();
                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#wait').hide();

                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error occured while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#wait').hide();

                    });
                    return;
                }
            });
        }
        var image = "0";
        //add /del col in table
        function addTableRow(jQtable, msg) {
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

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:10%;'align='center'>";
                                else {
                                    tds += "<td style='width:10%;color: RED;'align='center'>";
                                    image = msg.d[z].Imagepath;
                                }
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                              if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:20%;'align='left' >";
                                else {
                                    tds += "<td style='width:20%;color: RED;' align='left' >";
                                }
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;

                            case 2:
                                if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:10%;'align='left' >";
                                else {
                                    tds += "<td style='width:10%;color: RED;' align='left' >";
                                }
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:10%;'align='left' >";
                                else {
                                    tds += "<td style='width:10%;color: RED;' align='left' >";
                                }
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                
                                if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:30%;' align='left' >";
                                else {
                                    tds += "<td style='width:30%;color: RED;' align='left' >";
                                }
                                tds += msg.d[z].Name;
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
        function fninsert() {
            $('#wait').show();
            $('#wait').show();
           // document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', null);
            $.ajax
            ({
                type: "POST",
                url: "HallTicket.aspx/CreateHallTicket",
                data: "{Isupdate:'" + $('input[name=radiobutton]:checked').val() + "',BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#btndownload').attr('disabled', null);
                    //                    document.body.style.cursor = "default";
                    //                    if (msg != null) {
                    //                        if (msg.d != null && msg.d != "") {
                    //                            if (msg.d == "Success") {
                    //                                jAlert('Student Hall Ticket Created.', 'Information Message', function (r) {
                    //                                    window.open('../reports/ReportViewer.aspx?FileName=HallTicket.html', null, 'status:no;dialogWidth:720px;dialogHeight:840px;dialogHide:true;help:no;scroll:yes');
                    //                                });
                    //                            }
                    //                            else {
                    //                                jAlert('Error while creating file.', 'Information Message', function (r) {
                    //                                    $('#btndownload').attr('disabled', null);
                    //                                    $('#btndownload').focus();
                    //                                });
                    //                            }
                    //                        }
                    //                    }
                    fndownload();
                    $('#wait').hide();
                    $('#wait').hide();
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                        $('#wait').hide();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', null);
                    $('#wait').hide();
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
                $('#' + tableID).hide();
            }
            catch (e) {
                alert(e);
            }
        }
        function ClearForm() {
            deleteRow('autocompleteTable');
            $('#txtstudent')[0].value = "YYY";
            fngetbatchcode("1");
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#btndownload').attr('disabled', 'disabled');
            $('#trremarks').hide();
            $('#tdheader').hide();
            $('#ddlbatch').val("0");
            $('#ddlbatch').focus();
        }
        function fndownload() {
            getExcelFile(0);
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
            debugger; fileName.value = encodeURI(FileId);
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=HallTickets.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function OnRadioClick(ratio) {
            ClearForm();
            $("#rbtnew").prop('checked', 'checked');
            $("#rbtexisting").prop('checked', null);
            if (ratio.value == "1") {
                $("#rbtnew").prop('checked', 'checked');
               
            }
            else if(ratio.value=="2"){
                $("#rbtexisting").prop('checked', 'checked');
                $("#rbtnew").prop('checked', null);
            }
        }
    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        EXAMINATION >> Print Hall Ticket For Examination</span>
    <div class="header" style=" color: FloralWhite;padding-left:30%;">

    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;New Hall Ticket&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;Duplicate
        Hall Ticket
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
               
                <td class="col-sm-2" align="right"  style="width: 15%;">
                    Section &nbsp;&nbsp;
                </td>
                <td  class="Label" style="width: 7%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1">
                        <option value="0">Select</option>
                    </select>
                </td>

                 <td class="col-sm-2" align="right"  style="width: 7%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td  class="Label" align="left"  style="width: 15%;">
                    <select id="ddlclass" style="width: 140px;">
                        <option value="0">Select</option>
                    </select>
                </td>

            </tr>
            <tr>
               
            
                <td class="col-sm-2" align="right" style="width: 7%;">
                    Division&nbsp;&nbsp;
                </td>
                <td  class="Label" align="left" style="width: 7%;">
                    <select id="ddldivision" style="width: 140px;">
                        <option>Select</option>
                    </select>
                </td>


                 <td class="col-sm-2" align="right" style="width: 1%;">
                    Semester&nbsp;&nbsp;
                </td>
                <td  style="width: 15%;">
                    <select id="ddlsemester" style="width: 140px;">
                        <option value="3">FIRST UNIT TEST</option>
                     <option value="1">FIRST TERM</option>
                     <%--      <option value="4">Second Unit Test</option>
                        <option value="2">Second Term</option>--%>
                    </select>
                </td>
            

            </tr>
            <tr>
                <td  align="right" >
                  For  Student &nbsp;&nbsp;
                </td>
                <td  colspan="2">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 140px" value="YYY" />
                </td>
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" colspan="4" align="center">
                    <input class="button" id="btngetdata" value="Submit" type="button" onclick="fnGetStudentDetails();" />
                     <input class="button" id="btndownload"  value="Generate" type="button"
                        onclick="fninsert();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'">
                   
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%; 
            display: none;">
            <tr>
                <td class="Label" align="center" style="width: 10%;font-family: Book Antiqua; font-weight: bold; color: Blue;">
                    <b>Sr</b>
                </td>
                <td class="Label" style="width:20%;font-family: Book Antiqua; font-weight: bold; color: Blue;">
                    <b>STADARD/DIVISION</b>
                </td>
                <td class="Label" style="width: 10%;font-family: Book Antiqua; font-weight: bold; color: Blue;">
                    <b>ROLL NO</b>
                </td>
                <td class="Label" align="center" style="width:10%;font-family: Book Antiqua; font-weight: bold; color: Blue;">
                    <b>STUDENT CODE</b>
                </td>
                <td class="Label" align="center" style="width: 30%;font-family: Book Antiqua; font-weight: bold; color: Blue;">
                    <b>STUDENT NAME</b>
                </td>
                <%--<td class="Label">
                    Download
                </td>--%>
            </tr>
        </table>
    </div>
       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" style="position:fixed;" />

        </div>
    </div>
</asp:Content>
