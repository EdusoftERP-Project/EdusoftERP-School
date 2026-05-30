<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ExamAttendanceReport.aspx.cs" Inherits="Reports_ExamAttendanceReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script language="javascript" type="text/javascript">
        $(document).ready(function() {
        $('#wait').hide();
            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function() {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });

            jQuery('.back-to-top').click(function(event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });


            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function() {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function(event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });


            $('#chkselectall').bind('change', function(e) {

                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }


            });

            $('#chkselectall1').bind('change', function(e) {

                var a;
                var cnt = $('input[class="checkbox2"]:checked').length;
                if ($("#chkselectall1").is(':checked')) {
                    $('input[class="checkbox2"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox2"]').attr("checked", false);
                }
            });

            $('#txtbatchcode').bind('keyup', function(e) {
                if ($('#txtbatchcode')[0].value != "") {
                    if ($('#txtbatchcode')[0].value.length >= 1) {
                        fngetBatchCode($('#txtbatchcode'));
                    }
                }
            });

            $('#txtcoursecode').bind('keyup', function(e) {
            if ($('#txtcoursecode')[0].value != "" && $('#txtcoursecode')[0].value !="YYY") {
                if ($('#txtcoursecode')[0].value.length >= 1) {
                        fngetCourseCode($('#txtcoursecode'));
                    }
                }
            });
            
            $('#txtbatchcode').focus();

        });

        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "ExamAttendanceReport.aspx/GetBatchCodeOnKeyEnter",
                data: "{DegreeJunior:" + $('input[name="degreejunior"]:checked').val() + ",BatchCode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#hiddenBatchId')[0].value = LTrim(RTrim(loc_array[7]));
                                $('#txtcoursecode').focus();
                            }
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

        function fngetCourseCode(control) {
            var url, data;
            if ($('input[name=degreejunior]:checked').val() == "3") {
                url = "ExamAttendanceReport.aspx/GetSubjectCodewithbatchidsemesterdegree";
                data ="{DegreeJunior:" + $('input[name="degreejunior"]:checked').val() + ",type:" + $('input[name=examtype]:checked').val() + ",semester:'" + $('#ddlsemester option:selected').val() + "',ExamEnd:" + $('input[name=examEnd]:checked').val() + ",batchid:" + $('#hiddenBatchId')[0].value + ",SubjectCode:'" + $(control)[0].value + "'}";
            }
            else {
                url = "ExamAttendanceReport.aspx/GetSubjectCodewithbatchidsemesterjunior";
                data = "{ExamAttempt:" + $('#ddlAttepmt option:selected').val() + ",ExamEnd:" + $('input[name=examEnd]:checked').val() + ",batchid:" + $('#hiddenBatchId')[0].value + ",SubjectCode:'" + $('#txtcoursecode')[0].value + "'}";

            }
            $.ajax({
                type: "POST",
                //url: "ExamAttendanceReport.aspx/GetSubjectCodewithbatchidsemester",
                //data: "{DegreeJunior:" + $('input[name="degreejunior"]:checked').val() + ",type:" + $('input[name=examtype]:checked').val() + ",semester:'"+$('#ddlsemester option:selected').val()+"',ExamEnd:" + $('input[name=examEnd]:checked').val() + ",batchid:"+$('#hiddenBatchId')[0].value+",SubjectCode:'" + $(control)[0].value + "'}",
                url:url,
                data:data,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#tdcoursetitle')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                            }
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


        function addTableRow(jQtable, msg) {

            
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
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
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                if (z == 0)
                                    tds += msg.d[z].Name;
                                else
                                    if (msg.d[z].Name != msg.d[z - 1].Name)
                                    tds += msg.d[z].Name;
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;' align='center'>";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;
                            case 4:
                                    tds += "<td style='width:10%;' align='center'>";
                                    tds += msg.d[z].BatchCode;
                                    tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 6:
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += msg.d[z].Class;
                                    tds += "</td>";
                                break;
                            case 7:
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].Division;
                                    tds += "</td>";
              
                                break;
                            case 8:
                                tds += "<td style='width:10%;'>";
                                tds += msg.d[z].SubjectCode;
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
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

        function addTableRow1(jQtable, msg) {

            $('#btnaddmobile1').css('display', 'inline');
            $('#btnaddemail1').css('display', 'inline');
            
            if($('#txtcoursecode')[0].value.toUpperCase()=="YYY") {
                $('#tdsubject').show();
            }
            else {
                $('#tdsubject').hide();
            }
            
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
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
                                tds += "<input type='checkbox'  class='checkbox2' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                if (z == 0)
                                    tds += msg.d[z].Name;
                                else
                                    if (msg.d[z].Name != msg.d[z - 1].Name)
                                    tds += msg.d[z].Name;
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;' align='center'>";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;' align='center'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 5:
                                if ($('#txtcoursecode')[0].value.toUpperCase() != "YYY")
                                { }
                                else {
                                    tds += "<td style='width:10%;'>";
                                    tds += msg.d[z].SubjectCode;
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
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

        function fngetdataforEntry() {
            $('#wait').show();
            deleteRow('autocompleteTable');
            var url, data, GetSem;
            var semester = "0", stream = "";
            if ($('input[name=degreejunior]:checked').val() == "3") {
                semester = $('#ddlsemester option:selected').val();
            }
            else
                stream = $('input[name=degreejunior]:checked').val();

            var ExamAttempt = 0;
            if ($('input[name=degreejunior]:checked').val() == 4) {
                ExamAttempt = $('#ddlAttepmt option:selected').val();
            }
            if ($('input[name=degreejunior]:checked').val() == "3") {
                url = "ExamAttendanceReport.aspx/GetStudentDetailsSemesterWiseDegree";
                //data = "{ExamCode:'" + $('#txtcoursecode')[0].value + "',type:" + $('input[name=examtype]:checked').val() + ",semester:'" + semester + "',batchcode:'" + $('#txtbatchcode')[0].value + "',ExamEnd:" + $('input[name=examEnd]:checked').val() + ",ExamAttempt:" + ExamAttempt + "}";
                data = "{type:" + $('input[name=examtype]:checked').val() + ",semester:'" + semester + "',ExamEnd:" + $('input[name=examEnd]:checked').val() + ",batchcode:'" + $('#txtbatchcode')[0].value + "',ExamCode:'" + $('#txtcoursecode')[0].value + "',ExamAttempt:" + ExamAttempt + "}";

            }
            else {
                url = "ExamAttendanceReport.aspx/GetStudentDetailsSemesterWiseJunior";
                //data = "{ExamCode:'" + $('#txtcoursecode')[0].value + "',type:" + $('input[name=examtype]:checked').val() + "}";
                data = "{ExamAttempt:" + ExamAttempt + ",ExamEnd:" + $('input[name=examEnd]:checked').val() + ",batchcode:'" + $('#txtbatchcode')[0].value + "',ExamCode:'" + $('#txtcoursecode')[0].value + "'}";

            }

            $.ajax({
                type: "POST",
                url: url,
                data: data,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#txtbatchcode')[0].value.toUpperCase() == "YYY") {
                                    $('#autocompleteTable').show();
                                    $('#Table1').hide();
                                    addTableRow('#autocompleteTable', msg);
                                    $('#wait').hide();
                                    $('#btnaddmobile').show();
                                    $('#btnaddemail').show();
                                    $('#btndownload').prop('disabled', null);
                                    $('#btndownload').focus()
                                    document.body.style.cursor = "default";
                                }
                                else {
                                    $('#autocompleteTable').hide();
                                    $('#Table1').show();
                                    addTableRow1('#Table1', msg);
                                    $('#wait').hide();
                                    $('#btnaddmobile1').show();
                                    $('#btnaddemail1').show();
                                    $('#btndownload').prop('disabled', null);
                                    $('#btndownload').focus()
                                    document.body.style.cursor = "default";
                                }
                            } else {
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchcode').focus();
                                    document.body.style.cursor = "default";
                                });
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    document.body.style.cursor = "default";
                    $('#btnsubmit').prop('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#txtbatchcode').focus();
                }
            });
        }

        function OnChangecheckbox(checkbox) {

            if (checkbox.value == "3") {
                $('#rbtdegree').attr('checked', 'checked');
                $('#rbtjunior').prop('checked', null);
                $('#trdegreeexam').show(); $('#trjuniorexam').hide();
                $('#trsemester').show();
                $('#trExam').show();
                $('#TrAttempt').hide();


            }
            else {
                $('#rbtjunior').attr('checked', 'checked');
                $('#rbtdegree').prop('checked', null);
                $('#trdegreeexam').hide(); $('#trjuniorexam').show();
                $('#trsemester').hide();
                $('#trExam').hide();
                $('#TrAttempt').show();
            }
            $('#txtbatchcode')[0].value = "YYY";
            $('#txtcoursecode')[0].value = "YYY";
            $('#txtbatchcode').focus();
        }

        function OnRadioClick(radio) {
            deleteRow('autocompleteTable');
            if (radio.value == "2") {
                if ($('input[name=degreejunior]:checked').val() == "3") {
                    $('#autocompleteTable').hide();

                } else {
                    $('#autocompleteTable').show();
                    $('#Table1').hide();
                }
            }
            else if (radio.value == "1" || radio.value == "0" || radio.value == "3") {
                if ($('input[name=degreejunior]:checked').val() == "3") {
                    $('#Table1').hide();
                    $('#autocompleteTable').show();
                }
                else {
                    $('#Table1').show();
                    $('#autocompleteTable').hide();
                }
            }
            $('#btnsubmit').prop('disabled', null);
            $('#btndownload').attr('disabled', 'disabled');
            if (radio != 1) {
                if (radio == 0) {
                    $('#rbtReExam').attr('checked', 'checked');
                    $('#btnaddmobile').hide();
                    $('#btnaddemail').hide();
                }
                $('#ddlsemester').val("1");
            }
            $('#txtcoursecode')[0].value = "YYY";
            $('#txtbatchcode')[0].value = "YYY";
            $('#tdcoursetitle')[0].innerHTML = "";
            $('#ddlsemester').focus();
        }

        function fnClear() {
            
            $('#btnsubmit').prop('disabled', null);
            $('#btndownload').attr('disabled', 'disabled');
            $('#rbtReExam').attr('checked', 'checked');
            $('#btnaddmobile').hide();
            $('#btnaddemail').hide();
            $('#btnaddmobile1').hide();
            $('#btnaddemail1').hide();
            $('#ddlsemester').val("1");
            $('#txtcoursecode')[0].value = "YYY";
            $('#txtbatchcode')[0].value = "YYY";
            $('#tdcoursetitle')[0].innerHTML = "";
            
            deleteRow('autocompleteTable');
            deleteRow('Table1');
            $('#autocompleteTable').hide();
            $('#Table1').hide();
            
            $('#ddlsemester').focus();
        }

        function fnCreateMarksheet() {
            
            var url, data;
            var semester = "0";
            var exam_type = "";
            if ($('input[name=degreejunior]:checked').val() == "3") { semester = $('#ddlsemester option:selected').val(); }
            if ($('input[name=examEnd]:checked').val() == "1") {
                exam_type = "Internal Exam";
            }
            else {
                exam_type = "Semester-End Exam";
            }

            if ($('#txtcoursecode')[0].value == "YYY" || $('#txtcoursecode')[0].value == "") {
                url = "SemesterWiseAtktReexamReport.aspx/DownLoadFile";
                data = "{sem:'" + $('#ddlsemester option:selected').text() + "'}";
            }
            else {
                url = "ExamAttendanceReport.aspx/CreateMarksheet";
                data = "{type:'" + $('input[name=examtype]:checked').val() + "',examcode:'" + $('#txtcoursecode')[0].value + "',semester:'" + semester + "',batchcode:'" + $('#hiddenBatchId')[0].value + "',exam_type:'" + exam_type + "'}";
            }
            document.body.style.cursor = "wait";
            $.ajax({
                type: "POST",
                url: url,
                data: data,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    //getExcelFile(0);
                    document.body.style.cursor = "default";
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "Success") {
                                jAlert('File Created.', 'Information Message', function(r) {
                                    getExcelFile(0);
                                    // $('#btndownload').prop('disabled', null);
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=studentlist.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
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

        function addmobile(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var phn = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var phnid = "#hiddenphn_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0" || phoneno != "" || phoneno != null || phoneno != '')
                                    phn = phn + "," + phoneno;
                            }

                        }
                    }

                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function(r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "ExamAttendanceReport.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function(r) {
                                });
                            else
                                window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function() {
                            jAlert('Loading Error', 'Error Message', function(r) {
                            });
                        }
                    });
                }

            } catch (e) {
                alert(e);
            }
        }
        function addemail(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var email = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var eid = "#hiddeemail_" + array[1];
                            var eno = $(eid)[0].value;
                            if (eno.length > 5) {
                                if (email == "")
                                    email = eno;
                                else {

                                    email = email + "," + eno;
                                }

                            }
                        }
                    }

                }
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('NO VALID EMAIL FOUND !!', 'ERROR MESSAGE', function(r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "ExamAttendanceReport.aspx/addTOSession",
                        data: "{data:'" + email + "'}", 
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function(r) {
                                });
                            }
                            else
                                window.open("../EMAIL/Send_MAIL.aspx");

                        },
                        error: function() {
                            jAlert('Loading Error', 'Error Message', function(r) {
                            });
                        }
                    });
                }


            } catch (e) {
                alert(e);
            }
        }
    </script>

    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>REPORT</a></li>
            <li><a href="#" style="z-index: 8;">SEMESTER RE-EXAM/ATKT REPORT</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <a href="#" class="goto-to-bottom">Goto to Bottom</a>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td align="center" colspan="4" valign="middle">
                    <input name="degreejunior" type="checkbox" id="rbtdegree" checked="checked" value="3"
                        onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;DEGREE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                            type="checkbox" name="degreejunior" id="rbtjunior" value="4" onclick="OnChangecheckbox(this);" />&nbsp;&nbsp;JUNIOR
                </td>
            </tr>
            <tr id="trExam">
                <td colspan="4" align="center">
                    <input name="examtype" type="radio" id="rbtReExam" value="2" checked="checked" />RE-EXAM
                    STUDENTS
                    <input name="examtype" type="radio" id="rbtAtkt" value="3" onclick="OnRadioClick(3)" />ATKT-EXAM
                    STUDENTS
                </td>
            </tr>
            <tr id="trsemester">
                <td class="Label" align="right">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select class="inputText" id="ddlsemester" style="width: 200px;" onchange="OnRadioClick(1);">
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                        <option value="3">Third Semester</option>
                        <option value="4">Fourth Semester</option>
                        <option value="5">Fifth Semester</option>
                        <option value="6">Sixth Semester</option>
                    </select>
                </td>
            </tr>
            <tr id="TrAttempt" style="display: none">
                <td colspan="4" align="center">
                    Re-exam Attempt&nbsp;&nbsp;
                    <select class="inputText" id="ddlAttepmt" style="width: 70px;">
                        <option value="1">1st</option>
                        <option value="2">2nd</option>
                        <option value="3">3rd</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Exam Type&nbsp;&nbsp;
                </td>
                <td colspan="2">
                    <input name="examEnd" type="radio" id="Radio1" value="1" checked="checked" />Internal
                    Assesment
                    <input name="examEnd" type="radio" id="Radio2" value="2" />Semester End
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Batch Code&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;BATCH&nbsp;&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Subject's&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcoursecode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                <td>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SUBJECT'S
                </td>
            </tr>
            <tr>
                <td class="Label" id="tdcoursetitle" align="center" colspan="4">
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Generate" type="button" onclick="fngetdataforEntry();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnCreateMarksheet();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="fnClear();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='ReportMenu.aspx'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr align="center">
                <td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Date
                </td>
                <td style="width: 25%;">
                    Name
                </td>
                <td style="width: 10%;">
                    Contact No.
                </td>
                <td style="width: 10%;" id="tdbatch">
                    Batch Code
                </td>
                <td style="width: 5%;">
                    RN
                </td>
                <td style="width: 3%;" id="tdclass">
                    Class
                </td>
                <td style="width: 3%;" id="tddivision">
                    Division
                </td>
                <td style="width: 10%;" id="tdsubjectname">
                    Subject Name
                </td>
            </tr>
        </table>
        <table id="Table1" class="data-table" style="width: 100%; display: none;">
            <tr align="center">
                <td style="width: 5%;">
                    <input id="chkselectall1" type="checkbox" />
                </td>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 5%;">
                    RN
                </td>
                <td style="width: 25%;">
                    Name
                </td>
                <td style="width: 10%;">
                    Contact No.
                </td>
                <td style="width: 10%;">
                    Date
                </td>
                <td style="width: 10%;" id="tdsubject">
                    Subject Name
                </td>
            </tr>
        </table>
        <div id="test">
        </div>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;" id="SMS1">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
        <table style="width: 100%;" id="SMS2">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile1" value="SEND SMS"
                        type="button" onclick="addmobile('Table1',1);" />
                </td>
                <td>
                    <input class="button" style="display: none;" id="btnaddemail1" value="SEND E-MAIL"
                        type="button" onclick="addemail('Table1',1);" />
                </td>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>
    <a href="#" class="back-to-top">Back to Top</a>
</asp:Content>
