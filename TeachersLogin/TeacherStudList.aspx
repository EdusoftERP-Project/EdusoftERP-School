<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="TeacherStudList.aspx.cs" Inherits="TeachersLogin_TeacherStudList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <%--<style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>--%>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            var array;

            $('#ddlbatch').focus();
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

            function fngetDivison(batch, standard) {

                $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        $('#ddldivision').get(0).options.length = 0
                        $('#ddldivision').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision').get(0).options[$('#ddldivision').get(0).options.length] = new Option(item.Division, item.strClass);
                        });
                        $('#ddldivision').focus();
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
            });
            }


            $('#chkselectall').bind('change', function (e) {
                var a;
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
            });

        });


        function fngetStandard(BatchCode) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStandard",
                data: "{BatchCode:'" + BatchCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass').children('option').remove();
                        $("#ddlclass").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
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

        function fngetdataforEntry() {
            debugger;
            $('#wait').show();
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                    document.body.style.cursor = "default";
                });
                return;
            }
            document.body.style.cursor = "wait";
            //            $('#btnsubmit').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "TeacherStudList.aspx/GetStudentDetailsBatchwise",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',Gender:" + $('input[name="Chkfm"]:checked').val() + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                if ($('input[name=Chkfm]:checked').val() == 5) {
                                    $('#autocompleteTable').hide();
                                    $('#autocompleteTable1').show();
                                    addTableRow1('#autocompleteTable1', msg);
                                    $('#wait').hide();
                                }
                                else {
                                    $('#autocompleteTable1').hide();
                                    $('#autocompleteTable').show();
                                    addTableRow('#autocompleteTable', msg);
                                    $('#wait').hide();
                                }

                                $('#btndownload').attr('disabled', null);
                                $('#btnbtndownload').attr('disabled', null);
                                $('#btndownload').focus()
                                document.body.style.cursor = "default";
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    document.body.style.cursor = "default";
                                    $('#wait').hide();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg);
                    document.body.style.cursor = "default";
                    $('#btnsubmit').attr('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#ddlbatch').focus();
                    $('#wait').hide();
                }
            });
        }


        function addTableRow1(jQtable, msg) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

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
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:40%;'align='left' >";
                                tds += msg.d[z].Name; //stu name
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name1; // mom name
                                tds += "</td>";
                                break;




                            case 6:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].BirthDate;
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].FatherMobile;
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




        function addTableRow(jQtable, msg) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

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
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:15%;' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:50%;'align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            //                            case 4: 
                            //                                tds += "<td style='width:20%;'align='left' >"; 
                            //                                tds += msg.d[z].Name1; 
                            //                                tds += "</td>"; 
                            //                                break; 
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].BirthDate;
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:10%;' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:30%;' >";
                                tds += msg.d[z].Uid;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].FatherMobile;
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
        function fnListOfStudent() {
            $('#wait').show();
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            //  $('#btnbtndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "TeacherStudList.aspx/CreateStudentListinHtml",
                data: "{}",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    getExcelFile(0);
                    $('#wait').hide();
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnbtndownload').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

        //        function fnListOfStudent() {

        ////            getExcelFile(0);
        //        }
        function fnCreateMarksheet() {
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnbtndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "TeacherStudList.aspx/CreateMarksheet",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    document.body.style.cursor = "default";
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "Success") {
                                jAlert('Student List Created.', 'Information Message', function (r) {
                                    getExcelFile(0);
                                    $('#btnclear').focus();
                                });
                            }
                            else {
                                jAlert('Error while creating file.', 'Information Message', function (r) {
                                    $('#btndownload').attr('disabled', null);
                                    $('#btnbtndownload').attr('disabled', null);
                                    $('#btndownload').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnbtndownload').attr('disabled', 'disabled');
                }
            });

        }

        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            //  $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            //   $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            // $("#ddlbatch").append('<option value="0">Select</option>');
                            $("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentsList.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function ClearForm() {
            $('#chkselectall').prop('checked', false);
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnbtndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
            deleteRow('autocompleteTable1');
            fngetbatchcode("3");
            $('#hiddenBatchId')[0].value = "";
            $('#btnsubmit').attr('disabled', null);
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            $('#txtbatchfor')[0].innerHTML = "";
            $('#ddlbatch').focus();
        }
        function OnChkfmClick(control) {

            // deleteRow('autocompleteTable1');

        }
        function OnRadioClick(ratio) {
            $('#ddlbatch').focus();
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $('#ddlclass').val("0");
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').attr('disabled', null);
            fngetbatchcode("3");
            $('#btnview').attr('disabled', 'disabled');
            if (ratio.value == 1) {
                $('#ddlbatch').focus();
                $('#btnaddmobile').css('display', 'none');
                $('#btnaddemail').css('display', 'none');
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                deleteRow('autocompleteTable');
            }
            else if (ratio.value == 2) {
                $('#ddlbatch').focus();
                $('#btnaddmobile').css('display', 'none');
                $('#btnaddemail').css('display', 'none');
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                deleteRow('autocompleteTable');
                $('#rbtall').attr('checked', true)
                $('#rbtf').attr('disabled', true)
                $('#rbtm').attr('disabled', true)
            }
        }
        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }

        function addmobile(tableID, isCheck) {
            try {
                debugger;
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
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "TeacherStudList.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();

                            //window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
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
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "TeacherStudList.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                                });
                            }
                            else
                                fnGetMailPage();
                            //window.open("../EMAIL/Send_MAIL.aspx");

                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
        function fngetexcel() {
            debugger;
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                window.location = 'TeacherStudList.aspx?Heading=Student List Register&Name=Student List For ALL Batches';
            }
            else
                window.location = 'TeacherStudList.aspx?Heading=Student List Register&Name=Student List';
        }                    
    </script>
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../SMS/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    <div><br /></div><br /><br />
    <div class="header" style="background-color: #060613; color: FloralWhite;">
       <%-- <input type="radio" value="11" id="rbtnew1" checked="checked" class="inputRadio" checked="checked" onclick="window.open('TeacherStudList.aspx','_self');"
            name="Chknewupdate1"  />&nbsp;&nbsp;Student List&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>
   
          
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 184px;  color: black;" >
                    <select id="ddlbatch" style="width: 150px;">
                      <%--  <option value="0">Select</option>--%>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 150px;">
                      <%--  <option value="0">-----Select-----</option>--%>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddldivision" style="width: 150px;">
<%--                        <option>Select</option>--%>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Gender&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                  <input type="radio" value="3" id="rbtall" class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;All
                    <input type="radio" value="1" id="rbtf"  class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Female
                    <input type="radio" value="2" id="rbtm" class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Male
                        <input type="radio" value="4" id="rbtroll" name="Chkfm"  checked="checked" class="inputRadio" onclick="OnChkfmClick(this);" />&nbsp;&nbsp;Roll Number
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                      <input type="radio" value="5" id="rbtpending" name="Chkfm" class="inputRadio" onclick="OnChkfmClick(this);" />&nbsp;&nbsp;Only New Student (Not Generated Student Code)
                </td>
            </tr>
            <tr>
                <td align="center" colspan="6">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforEntry();" />
                <%--    <input class="button" id="btndownload" value="Display" type="button" disabled="disabled"
                        onclick="fnListOfStudent();" />--%>
                        <input class="button" id="btnbtndownload" value="Download" type="button" disabled="disabled" onclick="fngetexcel();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                   <%-- <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" align="center" class="data-table" style="width: 100%;display: none; color:Black;">
            <tr align="center">
              <td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                 <td style="width: 15%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>Standard/Division</b>
                </td>
                   <td style="width: 10%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>Roll No</b>
                </td>
                <td style="width: 50%;color:#2A11CB ; font-weight: bold;" align="center">
                    <b> Student Name</b>
                </td>
              <%--   <td style="width:20%" align="left">
                <b>Mother Name</b>
                </td>--%>
                <td style="width: 10%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>Student Code</b>
                </td>
                
               
                <td style="width: 10%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>BirthDate</b>
                </td>
                   <td style="width: 10%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>G.R. No</b>
                </td>
               <td style="width: 30%;color:#2A11CB ; font-weight: bold;" align="left">
                   <b>UID No</b>
                </td>
                               <td style="width: 15%;color:#2A11CB ; font-weight: bold;">
                               <b>Contact</b>
                               </td>
         
            </tr>
        </table>


        <table id="autocompleteTable1" align="center" class="data-table" style="width: 80%;
            display: none;">
            <tr align="center">
              <td style="width: 5%;color:#2A11CB ; font-weight: bold;">
                    <input id="Checkbox1" type="checkbox" />
                </td>
                <td style="width: 5%;color:#2A11CB ; font-weight: bold;">
                    <b>Sr No</b>
                </td>
                  <td style="width: 5%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>Standard</b>
                </td>
                <td style="width: 10%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>StudentCode</b>
                </td>
                <td style="width: 20%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b> Student Name</b>
                </td>
                <td style="width:20%;color:#2A11CB ; font-weight: bold;" align="left">
                <b>Mother Name</b>
                </td>
              
                   <td style="width: 10%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>Form No</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>BirthDate</b>
                </td>
                   <td style="width: 15%;color:#2A11CB ; font-weight: bold;" align="left">
                    <b>Admission Date</b>
                </td>
                  <td style="width: 15%;color:#2A11CB ; font-weight: bold;">
                  <b>Contact</b>
                </td>
            </tr>
        </table>
    </div>
     <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
            <table style="width: 100%;">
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
        </div>
           <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>
    </asp:Content>