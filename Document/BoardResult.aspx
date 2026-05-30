<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"  CodeFile="BoardResult.aspx.cs" Inherits="Document_BoardResult" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
        });
        function fngetdata() {
            $('#wait').show();
            $.ajax
            ({
                type: "POST",
                url: "BoardResult.aspx/GetResult",
                data: "{Standard:'" + $('#ddlclass option:selected').text() + "'}",
                //                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {

                        $('#autocompleteTable').show();
                        addTableRowDetails('#autocompleteTable', msg);
                        $('#ddlclass').focus();
                        $('#btnsubmit').prop('disabled', true);
                        $('#btndownload').prop('disabled', false);
                        $('#wait').hide();
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#ddldivision').focus();
                            $('#wait').hide();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision').focus();
                        $('#wait').hide();
                    });
                    return;
                }
            });
        }
//        function addTableRowDetails(jQtable, msg) {
//            //            deleteRow('autocompleteTable');
//            var Access = '<%= Session["Access"] %>';
//            var table = document.getElementById(jQtable.replace('#', ''));
//            jQtable = $(jQtable);
//               
//                $('#paper1')[0].innerHTML = msg.d[0].Paper1;
//                $('#paper2')[0].innerHTML = msg.d[0].Paper2;
//                $('#paper3')[0].innerHTML = msg.d[0].Paper3;
//                $('#paper4')[0].innerHTML = msg.d[0].Paper4;
//                $('#paper5')[0].innerHTML = msg.d[0].Paper5;
//                $('#paper6')[0].innerHTML = msg.d[0].Paper6;
//            var d = 1;
//            for (var z = 0; z < msg.d.length; z++) {
//                var count = table.rows.length;
//                jQtable.each(function () {
//                    var $table = $(this);
//                    //                    var n = $('tr:last td', this).length + 1;
//                    var n = 30;
//                    var tds;
//                    if (((count) % 2) === 0)
//                        tds = "<tr class='odd'>";
//                    else
//                        tds = "<tr class='even'>";
//                    for (var i = 0; i < n; i++) {
//                        switch (i) {
//                            case 0:
//                                tds += "<td style='width:5%;'align='center'>";
//                                tds += d++;
//                                tds += "</td>";
//                                break;
//                            case 1:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].strClass
//                                tds += "</td>";
//                                break;
//                            case 2:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Total1;
//                                tds += "</td>";
//                                break;
//                            case 3:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper1P;
//                                tds += "</td>";
//                                break;
//                            case 4:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper1F;
//                                tds += "</td>";
//                                break;
//                            case 5:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper1A;
//                                tds += "</td>";
//                                break;
//                            case 6:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper1T;
//                                tds += "</td>";
//                                break;
//                            case 7:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper2P;
//                                tds += "</td>";
//                                break;
//                            case 8:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper2F;
//                                tds += "</td>";
//                                break;
//                            case 9:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper2A;
//                                tds += "</td>";
//                                break;
//                            case 10:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper2T;
//                                tds += "</td>";
//                                break;
//                            case 11:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper3P;
//                                tds += "</td>";
//                                break;
//                            case 12:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper3F;
//                                tds += "</td>";
//                                break;
//                            case 13:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper3A;
//                                tds += "</td>";
//                                break;
//                            case 14:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper3T;
//                                tds += "</td>";
//                                break;
//                            case 15:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper4P;
//                                tds += "</td>";
//                                break;
//                            case 16:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper4F;
//                                tds += "</td>";
//                                break;
//                            case 17:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper4A;
//                                tds += "</td>";
//                                break;
//                            case 18:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper4T;
//                                tds += "</td>";
//                                break;
//                            case 19:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper5P;
//                                tds += "</td>";
//                                break;
//                            case 20:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper5F;
//                                tds += "</td>";
//                                break;
//                            case 21:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper5A;
//                                tds += "</td>";
//                                break;
//                            case 22:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper5T;
//                                tds += "</td>";
//                                break;
//                            case 23:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper6P;
//                                tds += "</td>";
//                                break;
//                            case 24:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper6F;
//                                tds += "</td>";
//                                break;
//                            case 25:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper6A;
//                                tds += "</td>";
//                                break;
//                            case 26:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper6T;
//                                tds += "</td>";
//                                break;
//                            case 27:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Source;
//                                tds += "</td>";
//                                break;
//                            case 28:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].GrandAdmission;
//                                tds += "</td>";
//                                break;
//                            case 29:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += "";
//                                tds += "</td>";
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

//Commented NK

//        function addTableRowDetails(jQtable, msg) {
//            debugger;
//            //            deleteRow('autocompleteTable');
//            var Access = '<%= Session["Access"] %>';
//            var table = document.getElementById(jQtable.replace('#', ''));
//            jQtable = $(jQtable);

////            $('#paper1')[0].innerHTML = msg.d[0].Paper1;
////            $('#paper2')[0].innerHTML = msg.d[0].Paper2;
////            $('#paper3')[0].innerHTML = msg.d[0].Paper3;
////            $('#paper4')[0].innerHTML = msg.d[0].Paper4;
////            $('#paper5')[0].innerHTML = msg.d[0].Paper5;
////            $('#paper6')[0].innerHTML = msg.d[0].Paper6;
//            var d = 1;
//            for (var z = 0; z < msg.d.length; z++) {
//                debugger;
//                var count = table.rows.length;
//                jQtable.each(function () {
//                    var $table = $(this);
//                    //                    var n = $('tr:last td', this).length + 1;
//                    var n = 30;
//                    var tds;
//                        if (((count) % 2) === 0)
//                            tds = "<tr class='odd'>";
//                        else
//                            tds = "<tr class='even'>";

//                    for (var i = 0; i < n; i++) {
//                        switch (i) {
//                            case 0: 
//                                tds += "<td style='width:5%;'align='center'>"; 
//                                tds += d++; 
//                                tds += "</td>"; 
//                                break; 
//                            case 1: 
//                                tds += "<td style='width:5%;'align='center' >"; 
//                                tds += msg.d[z].Paper1      // Division 
//                                tds += "</td>"; 
//                                break; 
//                            case 2:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper1T;       // Totalstudent
//                                tds += "</td>";
//                                break;
//                            case 3:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper1P;        // Pass
//                                tds += "</td>";
//                                break;
//                            case 4:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper1F;
//                                tds += "</td>";
//                                break;
//                            case 5:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper1A;      //
//                                tds += "</td>";
//                                break;
//                            case 6:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper3A;      // Division total
//                                tds += "</td>";
//                                break;
//                            case 7:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Paper3P;      // totalpass
//                                tds += "</td>";
//                                break;
//                            case 8:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].Grade4;      // %
//                                tds += "</td>";
//                                break;
//                            case 9:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].TotalCheque;      //sign
//                                tds += "</td>";
//                                break;

//                        }
//                    }
//                        tds += '</tr>';

//                    if ($('tbody', this).length > 0) {
//                        $('tbody', this).append(tds);
//                    }
//                    else {
//                        $(this).append(tds);
//                    }
//                });
//            }
//            $('#autocompleteTable input:text').each(function (index) {
//                var textbox = $(this)[0];
//                keypress(textbox);
//                fnkeydown(textbox);
//            });
//        }



        //Code NK
        function addTableRowDetails(jQtable, msg) {
            debugger;
            //            deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var d = 1;
            var totalsp = 0;
            var totalsp11 = 0;
            tds = "<tr class='even'>";
                               
            for (var z = 0; z < msg.d.length; z++) {
                debugger;
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);

                    if (z == 0) {
                        tds += "<td style='width:5%;'align='center'>1</td>";
                        tds += "<td style='width:5%;'align='center'>TENTH</td>";
                        tds += "<td style='width:5%;'align='center' >";
                        tds += msg.d[z].Paper1T;       // Totalstudent
                        tds += "</td>";
                    }

                    var n = 6;
                    var tds;
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {


                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Paper1P;

                                totalsp += msg.d[z].Paper1P;
                                // Pass
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Paper1F; //p
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Paper1A;      //
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Paper3A;
                                totalsp11 += msg.d[z].Paper3A;    // Division total
                                tds += "</td>";
                                break;


                        }
                    }
                    if (z == 1) {
                        tds += "<td style='width:5%;'align='center' >";
                        tds += totalsp;     //
                        tds += "</td>";
                        var firnalpercentage = 0;
                        firnalpercentage = (totalsp / totalsp11) * 100;

                        tds += "<td style='width:5%;'align='center' >";
                        tds += firnalpercentage.toFixed(2);     //
                        tds += "</td>";
                        tds += "<td style='width:5%;'align='center' >";
                        tds += "";     //
                        tds += "</td>";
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
            $('#autocompleteTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
                fnkeydown(textbox);
            });
        }

//        function ShowmodaldialogueBox() {

//            var data = "";
//            var url = "";
//            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
//                data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}";
//                url = "BoardResult.aspx/ViewFile1";
//            }
//            else {
//                data = "{}";
//                url = "BoardResult.aspx/ViewFile";
//            }
//            $.ajax({
//                type: "POST",
//                url: url,
//                data: data,
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function () {
//                    window.open('../reports/ReportViewer.aspx?FileName=DailyCollectionRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
//                },
//                error: function () {
//                    // alert(msg.d);
//                    $('#btndownload').attr('disabled', 'disabled');
//                    $('#btnview').attr('disabled', 'disabled');
//                }
//            });
//        }



        function fnListOfStudent() {
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "BoardResult.aspx/CreateCategorywiseinHtml",
                data: "{Division:'" + $('#ddldivision option:selected').text() + "'}",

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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=BoardResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function OnRadioClick() {
            $('#autocompleteTable').hide();
//            $('#btnsubmit').attr('diabled', null);
        }
    </script>
    <input type="hidden" id="hiddenstudentid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
          Examination >> SSC Board Result Details Division Wise Result</span>
    <div class="header" style="padding-left: 0px">
    <center>
        <table style="font-size: 14px;font-family:Book Antiqua">
            <tr >
                <td id="g43">
                    <a href="BoardResult.aspx">
                        <input type="radio" value="9" checked="checked" id="rbtmonth" class="inputRadio"
                            name="menu" onclick="window.open('BoardResult.aspx','_self');" />&nbsp;&nbsp;DIVISION WISE RESULT&nbsp;&nbsp;
                        </a>
                </td>
                <td id="g44">
                    <a href="SSCCategoryWIseDocument.aspx">
                        <input type="radio" value="3" id="rbtcomputer" class="inputRadio" name="menu" onclick="window.open('SSCCategoryWIseDocument.aspx','_self');" />&nbsp;&nbsp; CATEGORYWISE REPORT&nbsp;&nbsp;
                    </a>
                </td>
                <td id="g45">
                    <a href="BoardTopperDocument.aspx">
                        <input type="radio" value="4" id="Radio1" class="inputRadio" name="menu" onclick="window.open('BoardTopperDocument.aspx','_self');" />&nbsp;&nbsp;TOPPERS LIST&nbsp;&nbsp;
                    </a>
                </td>
                  <td id="g46">
                    <a href="SummarysscDocument.aspx">
                        <input type="radio" value="5" id="Radio2"  class="inputRadio" name="menu"
                            onclick="window.open('SummarysscDocument.aspx','_self');" />&nbsp;&nbsp;SUMMARY REPORT&nbsp;&nbsp; </a>
                </td>
                 <td id="g47">
                    <a href="SubjectwiseSSCResult.aspx">
                        <input type="radio" value="5" id="Radio3"  class="inputRadio" name="menu"
                            onclick="window.open('SubjectwiseSSCResult.aspx','_self');" />&nbsp;&nbsp;SUBJECTWISE RESULT&nbsp;&nbsp; </a>
                </td>
            </tr>
        </table>
        </center>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 66px">
                    <select id="ddlclass" style="width: 140px;" disabled="disabled" class="form-control input-sm">
                        <option value="0">TENTH</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnListOfStudent();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location='../Document/BoardResult.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <table id="autocompleteTable" class="data-table" align="center" style="width: 90%; font-family:Book Antiqua">
                <tr style="color:Blue">
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Sr No
                    </td>
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Division<br />
                      
                    </td>
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Total
                        Student
                    </td>
                    <td  id="paper1" rowspan="1" align="center" colspan="4" style="font-weight: bold;">
                       A
                    </td>
                    <td align="center" id="paper2" rowspan="1" colspan="4" style="font-weight: bold;">
                        B
                    </td>
                    <%--<td align="center" id="paper3" rowspan="1" colspan="4" style="font-weight: bold;">
                        D
                    </td>
                    <td align="center" id="paper4" rowspan="1" colspan="4" style="font-weight: bold;">
                        F
                    </td>
                    <td align="center" id="paper5" rowspan="1" colspan="4" style="font-weight: bold;">
                        G
                    </td>
                    <td align="center" id="paper6" rowspan="1" colspan="4" style="font-weight: bold;">
                        H
                    </td>--%>
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Total<br />
                        Pass
                    </td>
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Per.<br />
                        %
                    </td>
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Sign
                    </td>
                </tr>
                <tr>
                    <td align="center" style="font-weight: bold;">
                        P
                    </td>
                    <td align="center" style="font-weight: bold;">
                        F
                    </td>
                    <td align="center" style="font-weight: bold;">
                        A
                    </td>
                    <td align="center" style="font-weight: bold;">
                        T
                    </td>
                    <td align="center" style="font-weight: bold;">
                        P
                    </td>
                    <td align="center" style="font-weight: bold;">
                        F
                    </td>
                    <td align="center" style="font-weight: bold;">
                        A
                    </td>
                    <td align="center" style="font-weight: bold;">
                        T
                    </td>
                    <%--<td align="center" style="font-weight: bold;">
                        P
                    </td>
                    <td align="center" style="font-weight: bold;">
                        F
                    </td>
                    <td align="center" style="font-weight: bold;">
                        A
                    </td>
                    <td align="center" style="font-weight: bold;">
                        T
                    </td>
                    <td align="center" style="font-weight: bold;">
                        P
                    </td>
                    <td align="center" style="font-weight: bold;">
                        F
                    </td>
                    <td align="center" style="font-weight: bold;">
                        A
                    </td>
                    <td align="center" style="font-weight: bold;">
                        T
                    </td>
                    <td align="center" style="font-weight: bold;">
                        P
                    </td>
                    <td align="center" style="font-weight: bold;">
                        F
                    </td>
                    <td align="center" style="font-weight: bold;">
                        A
                    </td>
                    <td align="center" style="font-weight: bold;">
                        T
                    </td>
                    <td align="center" style="font-weight: bold;">
                        P
                    </td>
                    <td align="center" style="font-weight: bold;">
                        F
                    </td>
                    <td align="center" style="font-weight: bold;">
                        A
                    </td>
                    <td align="center" style="font-weight: bold;">
                        T
                    </td>
                --%>
                 </tr>
               

            </table>
             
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
