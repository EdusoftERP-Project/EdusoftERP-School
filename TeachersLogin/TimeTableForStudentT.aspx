<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="TimeTableForStudentT.aspx.cs" Inherits="TeachersLogin_TimeTableForStudentT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../MENUS/ReportMenu.aspx");
            //            $('#subHead').text('List of Students');
            GetPersonalInformation();
            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });

            jQuery('.back-to-top').click(function (event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });


            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function (event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });

            $('#chkselectall').bind('change', function (e) {

                var a;
                //  alert("aaa");
                //var cnt = $('input[type="checkbox"]:checked').prop('checked', true);
                //$('input[type="checkbox"]:checked').attr('checked', true);
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
                //        var ab = $('#chkselectall').checked;
                //        var cnt1 = $('input[type="checkbox"]').atrr("checked");
                //        var cnt = $('input[type="checkbox"]:checked').length;
                //       var a = $('#chkselectall').prop('checked', true);
                //  $('input[type="checkbox"]').attr("checked", "checked");
                //                var cntSel = $('select').val();
                //                var fin = cntSel - cnt;
                //                $(this).find('input[type="checkbox"]:lt(' + fin + ')').prop('checked', true);

            });

            $('#txtbatchcode').bind('keyup', function (e) {
                debugger;
                if ($('#txtbatchcode')[0].value != "") {
                    if ($('#txtbatchcode')[0].value.length >= 1) {
                        fngetBatchCode($('#txtbatchcode'));
                    }
                }

            });
            $('#txtbatchcode').focus();
            //            fngetCaste();
            //            fngetSubcaste();
            //            fngetCategory();
        });

        //        function fngetCaste() {
        //            $.ajax
        //            ({
        //                type: "POST",
        //                url: "StudentList.aspx/GetCaste",
        //                data: "",
        //                contentType: "application/json; charset=utf-8",
        //                dataType: "json",
        //                success: function (msg) {
        //                    if (msg.d.length > 0) {
        //                        $('#ddlcaste').get(0).options.length = 0
        //                        $('#ddlcaste').get(0).options[0] = new Option("YYY", "0");
        //                        $.each(msg.d, function (index, item) {
        //                            $('#ddlcaste').get(0).options[$('#ddlcaste').get(0).options.length] = new Option(item.Caste, item.Caste);
        //                        });
        //                    }
        //                },
        //                error: function (msg) {
        //                    jAlert('Loading Error in book type', 'Error Message', function (r) {
        //                        $('#ddlcaste').focus();
        //                    });
        //                    return;
        //                }
        //            });
        //        }
        //        function fngetSubcaste() {
        //            $.ajax({
        //                type: "POST",
        //                url: "StudentList.aspx/GetSubcaste",
        //                data: "",
        //                contentType: "application/json; charset=utf-8",
        //                dataType: "json",
        //                success: function (msg) {
        //                    if (msg.d.length > 0) {
        //                        $('#ddlSubcaste').get(0).options.length = 0;
        //                        $('#ddlSubcaste').get(0).options[0] = new Option("YYY", "0");
        //                        $.each(msg.d, function (index, item) {
        //                            $('#ddlSubcaste').get(0).options[$('#ddlSubcaste').get(0).options.length] = new Option(item.SubCaste, item.SubCaste);
        //                        });
        //                    }
        //                },
        //                error: function (msg) {
        //                    jAlert("Loading Error", "Information Message", function (r) {
        //                        $('#ddlSubcaste').focus();
        //                    });
        //                    return;
        //                }
        //            });
        //        }

        //        function fngetCategory() {
        //            $.ajax({
        //                type: "POST",
        //                url: "StudentList.aspx/getCategory",
        //                data: "",
        //                contentType: "application/json; charset=utf-8",
        //                dataType: "json",
        //                success: function (msg) {
        //                    if (msg.d.length > 0) {
        //                        $('#ddlcategory').get(0).options.length = 0;
        //                        $('#ddlcategory').get(0).options[0] = new Option("YYY", "0");
        //                        $.each(msg.d, function (index, item) {
        //                            $('#ddlcategory').get(0).options[$('#ddlcategory').get(0).options.length] = new Option(item.Category, item.Category);
        //                        });
        //                    }
        //                },
        //                error: function (msg) {
        //                    jAlert("Loading Error", "Information Message", function (r) {
        //                        $('#ddlcategory').focus();
        //                    });
        //                }
        //            });
        //        }


        function GetPersonalInformation() {
            debugger;
            //Code to get student personal information
            $.ajax({
                type: "POST",
                url: "TimeTableForStudent.aspx/GetBatchCode",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                cache: true,
                success: function (msg) {

                },
                error: function (msg) {
                    alert('Error: ' + msg);
                }
            });
        }

        function fngetBatchCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                data: "{BatchCode:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if (loc_array.length > 0) {
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                                $('#hiddenBatchId')[0].value = LTrim(RTrim(loc_array[7]));
                                $('#btnsubmit').focus();
                            }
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

        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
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


        //on batchcode enter
        //        function fngetdataforEntry() {
        //            debugger;
        //            var textboxbatch = "hiiii";//  $('#txtbatchcode').text();
        //            var textboxsem = "byeeee"; //$('#ddlsemester option:selected').text();
        //                Session["TextBox1"] = textboxbatch; 
        //                Session["TextBox2"] = textboxsem; 
        //                 window.location.replace('../Entry/TimeTable_Day.aspx');
        //                 }

        //add /del col in table
        //var myvar = "Hey Buddy";
        //'Session["temp"] = "' + myvar + '"; ';

        //alert('=Session["temp"] ');
        function fngetdataforEntry() {
            debugger;
            $.ajax({
                type: "POST",
                url: "TimeTableForStudent.aspx/GetPersonal",
                data: "{batchcode:'" + $('#txtbatchcode')[0].value + "',semester:'" + $('#ddlsemester option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.location.replace('../Entry/TimeTable_Day.aspx');
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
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
                                if (phoneno != "0" || LTrim(RTrim(phoneno)) != "" || phoneno != null || phoneno != '' || phoneno.length > 9)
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
                    $.ajax({
                        type: "POST",
                        url: "StudentList.aspx/addTOSessionMobile",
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
                        url: "StudentList.aspx/addTOSession",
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
        function fnCreateMarksheet() {
            debugger;
            //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
            document.body.style.cursor = "wait";

            //$('#btndownload').attr('disabled', 'disabled');

            $.ajax({
                type: "POST",
                url: "StudentList.aspx/CreateMarksheet",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    //getExcelFile(0);
                    document.body.style.cursor = "default";
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "Success") {
                                jAlert('Student List Created.', 'Information Message', function (r) {
                                    getExcelFile(0);
                                    // $('#btndownload').prop('disabled', null);
                                    $('#btnclear').focus();
                                });
                            }
                            else {
                                jAlert('Error while creating file.', 'Information Message', function (r) {
                                    $('#btndownload').prop('disabled', null);
                                    $('#btndownload').focus();
                                });
                            }
                        }
                    }
                    //window.open('../reports/ReportViewer.aspx?FileName=DailyCollectionRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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

        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "StudentList.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=StudentList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {

                    $('#btndownload').attr('disabled', 'disabled');
                    //$('#btnview').attr('disabled', 'disabled');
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

        function ClearForm() {
            $('#txtbatchcode')[0].value = "";
            $('#Radio1').attr('checked', 'checked');
            //            $('#ddlcaste').val("0");
            //            $('#ddlSubcaste').val("0");
            //            $('#ddlcategory').val("0");
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#btnsubmit').prop('disabled', null);
            $('#txtbatchfor')[0].innerHTML = "";
            $('#btnaddmobile').hide();
            $('#btnaddemail').hide();
            deleteRow('autocompleteTable');
            $('#txtbatchcode').focus();
        }                 
    </script>  
    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />   
    <input type="hidden" value="Reports" class="pageHead" /> 
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Report >> List Of Student</span>
    <a href="#" class="goto-to-bottom" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-down fa-4x"></i></a>
  
    <div >
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td  align="right" style="width: 40%;">
                    Batch Code&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" 
                     style=" width:200px;" />
                </td>
                <td>
                    <table>
                        <tr>
                            <td  id="txtbatchfor" align="left" style="width: 15%;">
                            </td>
                        </tr>
                    </table>
                </td>
                <td colspan="3"></td>
            </tr>

             <tr id="trsemester">
                <td class="Label" align="right">
                    <b>Semester</b>&nbsp;&nbsp;
                </td>
                <td colspan="4">
                    <%--<select class="inputText" id="ddlsemester" style="width: 200px;" onchange="fngetSubjectCode(this);">--%>
                    <select class="inputText" id="ddlsemester" style="width: auto;" onchange="fnchangeDropDwon(this)"
                      <%--  onblur="fngetSubjectCode(this);">--%>
                        <option value="0">Select</option>
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                        <option value="3">Third Semester</option>
                        <option value="4">Fourth Semester</option>
                        <option value="5">Fifth Semester</option>
                        <option value="6">Sixth Semester</option>
                        <option value="7">Seventh Semester</option>
                        <option value="8">Eighth Semester</option>
                        <option value="9">Nineth Semester</option>
                        <option value="10">Tenth Semester</option>
                    </select>
                </td>
            </tr>


            <%--<tr>
                <td  align="right" style="width: 40%;">
                    Gender&nbsp;&nbsp;
                </td>
                <td>
                    <input type="radio" value="3" id="Radio1" checked="checked" class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Both
                    <input type="radio" value="2" id="rbtm" class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Male
                    <input type="radio" value="1" id="rbtf" class="inputRadio" onclick="OnChkfmClick(this);"
                        name="Chkfm" />&nbsp;&nbsp;Female
                </td>
                <td colspan="3"></td>
            </tr>--%>
            <%--<tr>
                <td  align="right" style="width: 40%;">
                    Religion&nbsp;&nbsp;
                </td>
                <td  align="left">
                    <select id="ddlcaste" class="form-control input-sm" style="width: 120px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td  id="Td1" align="left" style="width: 15%;">
                </td>
                <td colspan="3"></td>
            </tr>
            <tr>
                <td  align="right" style="width: 40%;">
                    Caste&nbsp;&nbsp;
                </td>
                <td  align="left">
                    <select id="ddlSubcaste" class="form-control input-sm" style="width: 120px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td  id="Td2" align="left" style="width: 15%;">
                </td>
                <td colspan="3"></td>
            </tr>
            <tr>
                <td  align="right" style="width: 40%;">
                    Category&nbsp;&nbsp;
                </td>
                <td  align="left">
                    <select id="ddlcategory" class="form-control input-sm" style="width: 120px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td  id="Td3" align="left" style="width: 15%;">
                </td>
                <td colspan="3"></td>
            </tr>
            <tr>
                <td  align="right" style="width: 40%;">
                    Sub Cast&nbsp;&nbsp;
                </td>
                <td  align="left">
                    <select id="ddlnewsubcast" class="form-control input-sm" style="width: 120px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td  id="Td4" align="left" style="width: 15%;">
                </td>
                <td colspan="3"></td>
            </tr>--%>
            <tr>
                <td></td>
                <td colspan="5">
                <input class="btn btn-github" id="btnsubmit" value="Generate" type="button" onclick="fngetdataforEntry();" />
                <input class="btn btn-github" id="btndownload" value="DownLoad File" type="button" disabled="disabled" onclick="ShowmodaldialogueBox();" />
<%--                <asp:Button ID="Button1" class="btn btn-github" runat="server" Text="Download (EXCEL)" OnClick="Button1_Click" Enabled="true"/>--%>
                <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr align="center">
                <td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Sr No
                </td>
                <td style="width: 10%; font-weight: bold; font-size: small;">
                    Batch Code
                </td>
                <td style="width: 20%; font-weight: bold; font-size: small;">
                    Name
                </td>
                <td style="width: 10%; font-weight: bold; font-size: small;">
                    Student Code
                </td>
            <%--    <td style="width: 10%; font-weight: bold; font-size: small;">
                    GR No
                </td>--%>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    RNO
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Class
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Division
                </td>
                <td style="width: 15%; font-weight: bold; font-size: small;">
                    Contact
                </td>
            </tr>
        </table>
        <div id="test">
        </div>
        <div >
            <table style="width: 100%;">
                <tr>
                    <td  align="right" style="width: 40%;">
                        <input class="btn btn-github" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                            onclick="addmobile('autocompleteTable',1);" />
                        <%--onclick="addmobile('autocompleteTable',1);"--%>
                    </td>
                    <td style="padding-left:1%;">
                        <input class="btn btn-github" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                            type="button" onclick="addemail('autocompleteTable',1);" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>
    <a href="#" class="back-to-top" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-up fa-4x"></i></a>

       



</asp:Content>



