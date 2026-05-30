<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="TeacherMarksSheet.aspx.cs" Inherits="Document_TeacherMarksSheet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').focus();
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $('#ddlbatch').bind('change', function () {
                //                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                debugger;
                if ($(this).val() != "0") {
                    if ($(this).val() == "NINTH" || $(this).val() == "TENTH") {
                        // $('#tdCheckBox1').html('Unit Test');

                        $('#tdCheckBox1').html('Unit Test');
                        $('#tdCheckBox2').html('<b>ASSIGNMENT</b>');
                        $('#tdCheckBox3').html('<b>ABILITY</b>');
                        $('#tdCheckBox4').html('<b>ACTIVITY/PRACTICAL</b>');
                        $('#tdCheckBox5').html('<b>INTERNAL</b>');
                        $('#tdCheckBox6').html('<b>Written</b>');
                        $('#tdCheckBox7').html('<b>NA</b>');
                        $('#tdCheckBox8').html('<b>NA</b>');
                        $('#tdCheckBox10').html('<b>INTERNAL</b>');
                    }
                    else {
                        if ($('#ddlbatch option:selected').text() == "JR.COLLEGE") {

                            $('#tdCheckBox1').html('<b>First Unit</b>');
                            $('#tdCheckBox2').html('<b>First Semester</b>');
                            $('#tdCheckBox3').html('<b>Second Unit</b>');
                            $('#tdCheckBox4').html('<b>Second Semester</b>');
                            $('#tdCheckBox5').html('<b>Oral/Project/ Pactical</b>');
                            $('#tdCheckBox6').html('Total');
                            $('#tdCheckBox7').html('');
                            $('#tdCheckBox8').html('');
                            $('#tdCheckBox10').html('');
                            $('#tdCheckBox9').html('');
                            $('#tdCheckBox11').html('');
                            $('#t1').hide();
                            $('#tdCheckBox6Max').hide();
                            $('#tdCheckBox7Max').hide();
                            $('#tdCheckBox8Max').hide();
                            $('#tdCheckBox9Max').hide();
                            $('#tdCheckBox10Max').hide();
                            $('#tdCheckBox11Max').hide();
                            

                        } else {
                            $('#tdCheckBox1').html('<b>O W</b>');
                            $('#tdCheckBox2').html('<b>PRAC/EXP</b>');
                            $('#tdCheckBox3').html('<b>ACT</b>');
                            $('#tdCheckBox4').html('<b>PROJ</b>');
                            $('#tdCheckBox5').html('<b>TOB</b>');
                            $('#tdCheckBox6').html('<b>HCW</b>');
                            $('#tdCheckBox7').html('<b>UT</b>');
                            $('#tdCheckBox8').html('<b>OTHR</b>');
                            $('#tdCheckBox10').html('<b>Oral</b>');
                        }

                    }
                    GetSubject();
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        });
        function GetSubject() {
            $.ajax
		({
		    type: "POST",
		    url: "TeacherMarksSheet.aspx/GetSubjectType",
		    data: "{Semester:" + $('#ddlsemester option:selected').val() + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
		            $('#ddlsubjectCode').get(0).options.length = 0
		            $('#ddlsubjectCode').get(0).options[0] = new Option("Select", "0");
		            $.each(msg.d, function (index, item) {
		                $('#ddlsubjectCode').get(0).options[$('#ddlsubjectCode').get(0).options.length] = new Option(item.Title, item.Code);
		            });
		        }
		        else {
		            jAlert('Record not found', 'Error Message', function (r) {
		                $('#ddlsubjectCode').focus();
		            });
		            return;
		        }
		    },
		    error: function (msg) {
		        jAlert('Loading Error', 'Error Message', function (r) {
		            $('#ddlsubjectCode').focus();
		        });
		        return;
		    }
		});
        }
        function GetStudentDetail() {
            debugger;
         //   deleteRow('ExamTable');
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select batch', 'Information Message', function (r) {

                    $('#ddlbatch').focus()
                });
                return;
            }
            if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") {
                jAlert('Please select class', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text() == "Select") {
                jAlert('Please select division', 'Information Message', function (r) {

                    $('#ddldivision').focus();
                });
                return;
            }
            if ($('#ddlsubjectCode').val() == "0") {
                jAlert('Please select subject', 'Information Message', function (r) {
                    $('#ddlsubjectCode').focus();
                });
                return;
            }
            var ExamID = "";
            for (var i = 1; i < 12; i++) {
                if (ExamID == "") {
                    ExamID = (i + 7);
                }
                else {
                    ExamID = ExamID + "," + (i + 7);
                }
            }
            //            $('#btnsubmit').attr('disabled', 'disabled');
            $.ajax({
                type: "POST",
                url: "TeacherMarksSheet.aspx/GetStudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',Semester:" + $('#ddlsemester option:selected').val() + ",ExamID:'" + ExamID + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + ",ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                //                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',Semester:" + $('#ddlsemester option:selected').val() + ",Isupdate:" + $('input[name=radiobutton]:checked').val() + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        debugger;
                        if (msg.d.length > 0) {
                             $('#ExamTable').empty();
                            $('#ExamTable').append(msg.d);
                          $('#btndownload').prop('disabled', null);
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#ddlsubjectCode').focus();
                            });
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', null);
                            $('#ddlsubjectCode').focus();
                        });
                    }
                },
                error: function () {
                    $('#btnsubmit').prop('disabled', null);
                    alert('Error occured load.')
                }
            });
        }
        function AddMaxMarks(Isexists) {
            var ExamID = "";
            for (var i = 1; i < 12; i++) {
                $('#tdCheckBox' + i).show();
                $('#tdCheckBox' + i + 'Max').show();
                if (ExamID == "") {
                    ExamID = (i + 7);
                }
                else {
                    ExamID = ExamID + "," + (i + 7);
                }
            }
            $.ajax
            ({
                type: "POST",
                url: "TeacherMarksSheet.aspx/GetMaxMarks",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',Semester:" + $('#ddlsemester option:selected').val() + ",ExamID:'" + ExamID + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            Isexists = true;
                            for (var z = 0; z < msg.d.length; z++) {
                                var exam = parseInt(msg.d[z].Exam) - 7;
                                if ($('#ddlbatch option:selected').val() == "JR.COLLEGE") {
                                } else {
                                    $('#tdCheckBox' + exam + 'Max')[0].innerHTML = "(" + msg.d[z].MaxMarks + ")";
                                }
                            }
                        }
                        else {
                            Isexists = false;
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#ddlsubjectCode').focus();
                            });
                        }
                    }
                    else {
                        Isexists = false;
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', null);
                            $('#ddlsubjectCode').focus();
                        });
                    }
                },
                error: function () {
                    Isexists = false;
                    $('#btnsubmit').prop('disabled', null);
                    alert('Error occured load.')
                }
            });
            return Isexists;
        }
        function addTableRow(jQtable, msg) {
            debugger;
            var Access = '<%= Session["Access"] %>';
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length;
                for (var z = 0; z < msg.d.length; z++) {
                    $('#totxl')[0].innerHTML = "(" + msg.d[z].DanceCode + ")";
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5.35%;'align='center' >";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5.35%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5.35%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            default:
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    debugger;
                                    if ($('#ddlbatch option:selected').text() == "JR.COLLEGE") {
                                        debugger;
                                        //                                        for (var i = 0; i < 3; i++) {
                                        //                                            debugger;
//                                        for (var p=0; p < 5; p++) {
//                                            tds += "<td style='width:5.35%;'align='left' >";
//                                            tds += "";
//                                            tds += "</td>";
//                                      
//                                        }
                                        
                                    } else {
                                        tds += "<td style='width:5.35%;'align='left' >";
                                        tds += "";
                                        tds += "</td>";
                                    }
                                }
                                else if ($('input[name=radiobutton]:checked').val() == "2") {
                                    var marks = fngetObtainedMarks(msg.d[z].StudentCode, msg.d[z].RollNumber, $('#ddldivision option:selected').text(), (i + 5));
                                    if (marks != "") {
                                        tds += "<td style='width:5.35%;'align='left' >";
                                        //                                        if (marks.toLowerCase() == "na")
                                        //                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='2' value='" + marks + "' disabled='disabled'/></td>";
                                        //                                        else
                                        //                                            tds += "<input name='ddo' id='txtCheckbox" + (i - 2) + "_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + (i + 5) + "' type='text'  onfocus='DoFocus(this);' onblur='onblurcheckvalue(this);' class='form-control input-sm' style='width:45px;'  maxlength='2' value='" + marks + "'/></td>";
                                        tds += marks;
                                        tds += "</td>";
                                    }
                                    else {
                                        tds += "<td style='width:5.35%;'align='left' >";
                                        tds += "NA";
                                        tds += "</td>";
                                    }
                                    break;
                                }
                                break;
                        }
                    }
                    tds += '</tr>';
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else
                        $(this).append(tds);
                }
            });
            $('#ExamTable input:text').each(function (index) {

            });
        }
        function fngetObtainedMarks(studentcode, rollnumber, division, exam) {
            var Marks = "0";
            $.ajax
            ({
                type: "POST",
                data: "{SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',studentcode:" + studentcode + ",RollNumber:" + rollnumber + ",Exam:" + exam + ",Semester:" + $('#ddlsemester option:selected').val() + ",BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "',Division:'" + division + "'}",
                url: "TeacherMarksSheet.aspx/GetMarkDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    Marks = msg.d;
                },
                error: function (msg) {
                    alert(msg.d);
                }
            });
            return Marks;
        }
        function deleteRow(tableID) {
            for (var i = 1; i < 12; i++) {
                $('#tdCheckBox' + i + 'Max')[0].innerHTML = "";
            }
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (i = 2; i < rowCount; i++) {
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
        function fnMarksheet() {
            document.body.style.cursor = "wait";
          //  $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "TeacherMarksSheet.aspx/CreatesheetinHtml",
                data: "{SubjectCode:'" + $('#ddlsubjectCode option:selected').val() + "',Semester:" + $('#ddlsemester option:selected').val() + ",Isupdate:" + $('input[name=radiobutton]:checked').val() + ",ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Title:'" + $('#ddlsubjectCode option:selected').text() + "',BatchCode:'" + $('#ddlbatch option:selected').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    getExcelFile(0);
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=TeacherMarksSheet.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function OnRadioClick(radio) {
            $('#autocompleteTable').hide();
            $('#ddlsemester').val("0");
            $('#ddldivision').val("0");
            deleteRow('ExamTable');
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddlsubjectCode').val("0");
            $('#rbtnew').attr('checked', 'checked');
            $('#rbtexisting').prop('checked', null);
            $('#btndownload').prop('disabled', true);
            $('#btnsubmit').prop('disabled', null);
            if (radio.value == "2") {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
            }
        }
    </script>
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination >> Print Blank Marksheet For Teacher</span>--%>
    <div class="header" style="background-color: #D6E5F5; color: #050D14; display:none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION&nbsp;
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Date&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 150px" />
                </td>
                <td class="col-sm-2" align="right" style="width: 13%;">
                    Semester
                </td>
                <td colspan="3">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnClearsubjectocde();">
                      
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Batch&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 13%;">
                    Standard
                </td>
                <td colspan="3">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Division&nbsp;
                </td>
                <td class="Label" style="width: 15%;">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 13%;">
                    Subject
                </td>
                <td colspan="3">
                    <select id="ddlsubjectCode" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="8" align="center">
                    <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="GetStudentDetail();" />
                    <input class="button" id="btndownload" value="Download" type="button" disabled="disabled"
                        onclick="fnMarksheet();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(1);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <div style="font-size: 13px;">
            <table class="data-table" id="ExamTable" style="width: 90%"> 
            </table>

        </div>
    </div>
</asp:Content>
