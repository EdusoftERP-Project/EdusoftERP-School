<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="HallTicket.aspx.cs" Inherits="Document_HallTicket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">

        $(document).ready(function () {
            //fngetbatchcode_();
            fngetbatchcode("1");
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    fngetsem_();
                }
            });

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

        function fngetsem_() {
            debugger;
            $.ajax({
                type: "POST",
                url: "subject_master_update.aspx/fngetsem_",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlsemester').children('option').remove();
                        //                        $("#ddlbatch").append('<option value="0">Select</option>');
                        $("#ddlsemester").append("<option >SELECT</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                        }

                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        } 
        //function fngetbatchcode_() {

        //    $.ajax({
        //        type: "POST",
        //        url: "workingdaymaster.aspx/GetBatchcodemaster_forworkingday",
        //        data: "{}",
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: function (msg) {

        //            $('#ddlbatch').children('option').remove();
        //            // $("#ddlbatch").append('<option value="0">Select</option>');
        //            $("#ddlbatch").append('<option value="1">Select</option>');
        //            for (var i = 0; i < msg.d.length; i++) {
        //                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
        //            }


        //        },
        //        error: function (msg) {


        //        }





        //    });

        //}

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
            debugger;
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
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "',Isupdate:'" + $('input[name=radiobutton]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#autocompleteTable').show();
                                addTableRow('#autocompleteTable', msg);
                                if (image == "0")
                                    $('#btndownload').attr('disabled', null);
                                else
                                    $('#btndownload').attr('disabled', true);
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#btndownload').attr('disabled', 'disabled');
                                }); return;
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');

                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');

                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error occured while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');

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
                                    tds += "<td style='width:2%;'align='center'>";
                                else {
                                    tds += "<td style='width:2%;background-color: #ffcccc;'align='center'>";
                                    image = msg.d[z].Imagepath;
                                }
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:3%;' align='left' >";
                                else {
                                    tds += "<td style='width:3%;background-color: #ffcccc;' align='left' >";
                                }
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:5%;'align='left' >";
                                else {
                                    tds += "<td style='width:5%;background-color: #ffcccc;' align='left' >";
                                }
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:20%;'align='left' >";
                                else {
                                    tds += "<td style='width:20%;background-color: #ffcccc;' align='left' >";
                                }
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                if (msg.d[z].Imagepath == "0")
                                    tds += "<td style='width:5%;'align='left' >";
                                else {
                                    tds += "<td style='width:5%;background-color: #ffcccc;' align='left' >";
                                }
                                tds += msg.d[z].strClass;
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
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "HallTicket.aspx/CreateHallTicket",
                data: "{Isupdate:'" + $('input[name=radiobutton]:checked').val() + "',BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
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
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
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
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination >> Print Hall Ticket For Examination</span>--%>
    <div class="header" style=" color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;New Hall Ticket&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;Duplicate
        Hall Ticket
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1" style="width: 46%;">
            <tr>
                 <td class="col-sm-2" align="right" style="width: 45%;">
                    Section &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 140px;" name="D1">
                        <option value="0">Select</option>
                    </select>
                </td>
            <%--</tr>
            <tr>--%>
               
                                <td class="col-sm-2" align="right" style="width: 45%;">
                    Standard&nbsp;&nbsp;
                <td colspan="1" class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 140px;">
                        <option value="0">Select</option>
                    </select>
                </td>

            </tr>
            <tr>

           <%-- </tr>
            <tr>--%>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Division&nbsp;&nbsp;
                </td>
                <td colspan="0" class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;">
                        <option>Select</option>
                    </select>
                </td>
                
                        <td class="col-sm-2" align="right" style="width: 45%;">
                    Semester&nbsp;&nbsp;
                </td>
                <td >
                    <select id="ddlsemester" style="width: 140px;">
                      <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 140px" value="YYY" />
                </td>
                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" colspan="4" align="center">
                    <input class="button" id="btngetdata" value="Submit" type="button" onclick="fnGetStudentDetails();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btndownload" disabled="disabled" value="Download" type="button"
                        onclick="fninsert();" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 90%;
            display: none;">
            <tr style="color:Blue;">
                <td class="Label" align="center" style="width: 5px;">
                    <b>Sr</b>
                </td>
                <td class="Label" style="width: 5px;">
                    <b>RN</b>
                </td>
                <td class="Label" style="width: 10px;">
                    <b>Code</b>
                </td>
                <td class="Label" align="center" style="width: 20px;">
                    <b>Name</b>
                </td>
                <td class="Label" align="center" style="width: 10px;">
                    <b>STD</b>
                </td>
                <%--<td class="Label">
                    Download
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
