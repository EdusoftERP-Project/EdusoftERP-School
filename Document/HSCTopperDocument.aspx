<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HSCTopperDocument.aspx.cs" Inherits="Document_HSCTopperDocument" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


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
            $('#btnsubmit').focus();
            fngetstandard();
            fngetDivison();
            //        fngetDivison();
        });

        function fngetstandard() {

            debugger;

            $.ajax
            ({
                type: "POST",
                url: "HSCTopperDocument.aspx/getstandard",
                data: "{section:'" + $('#ddlbatch option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlclass').get(0).options.length = 0
                        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.BatchCode);
                            //  fngetDivison(item.strClass);
                        });
                        $('#ddlclass').focus();
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });


        }
        function fngetDivison() {

            $.ajax
            ({
                type: "POST",
                url: "HSCTopperDocument.aspx/GetDivision",
                data: "{standard:'" + $('#ddlclass option:selected').text() + "'}",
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
        function fngetdata() {
            $('#wait').show();
            $.ajax
            ({
                type: "POST",
                url: "HSCTopperDocument.aspx/GetHSCDetails",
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
                        jAlert('Record not found', 'Error Message', function (r) {
                            $('#ddldivision').focus();
                            $('#wait').hide();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                        $('#wait').hide();
                    });
                    return;
                }
            });
        }
        function addTableRowDetails(jQtable, msg) {
            //            deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    //                    var n = $('tr:last td', this).length + 1;
                    var n = 8;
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
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Total2;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].LateFee;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:35%;text-transform: uppercase;'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='left' >";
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
            $('#autocompleteTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
                fnkeydown(textbox);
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
        function fnListOfStudent() {
            $('#wait').show();
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "HSCTopperDocument.aspx/CreateCategorywiseinHtml",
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
                        $('#wait').hide();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#wait').hide();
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=ListofTopper.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function OnRadioClick() {
            deleteRow('autocompleteTable');
            $('#btnsubmit').prop('disabled', null);
            $('#btndownload').prop('disabled', true);
        }
</script>


<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
               Examination >> HSC Board Result Details Topper's List </span>
    
        <div class="header" style="padding-left: 0px;  font-family:Book Antiqua">

        <center>
        <table >
            <tr >
                <td id="g43">
                    <a href="hscresult.aspx">
                        <input type="radio" value="9"  id="rbtmonth" class="inputRadio"
                            name="menu" onclick="window.open('hscresult.aspx','_self');" />&nbsp;&nbsp;DIVISION WISE RESULT&nbsp;&nbsp;
                        </a>
                </td>
                <td id="g44">
                    <a href="HSCCategoryWIseDocument.aspx">
                        <input type="radio" value="3" id="rbtcomputer" class="inputRadio" name="menu" onclick="window.open('HSCCategoryWIseDocument.aspx','_self');" />&nbsp;&nbsp; CATEGORYWISE REPORT&nbsp;&nbsp;
                    </a>
                </td>
                <td id="g45">
                    <a href="HSCTopperDocument.aspx">
                        <input type="radio" value="4" checked="checked" id="Radio1" class="inputRadio" name="menu" onclick="window.open('HSCTopperDocument.aspx','_self');" />&nbsp;&nbsp;TOPPERS LIST&nbsp;&nbsp;
                    </a>
                </td>
                  <td id="g46">
                    <a href="SummaryhscDocument.aspx">
                        <input type="radio" value="5" id="Radio2"  class="inputRadio" name="menu"
                            onclick="window.open('SummaryhscDocument.aspx','_self');" />&nbsp;&nbsp;SUMMARY REPORT&nbsp;&nbsp; </a>
                </td>
                 <td id="g47">
                    <a href="SubjectwiseHSCResult.aspx">
                        <input type="radio" value="5" id="Radio3"  class="inputRadio" name="menu"
                            onclick="window.open('SubjectwiseHSCResult.aspx','_self');" />&nbsp;&nbsp;SUBJECTWISE RESULT&nbsp;&nbsp; </a>
                </td>
                </tr>
                </table>
                </center>
    </div>
     <div class="form">
        <table class="data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
            <tr>
                <td class="Label" align="right">
                    Section&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select id="ddlbatch" disabled  style="width: 140px;">
                        <option value="0">Jr.College</option>
                    </select>
                </td>
            </tr>
            <tr>
              
               <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" style="width: 140px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();"style="display:none;" />

                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnListOfStudent();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
           
            <table id="autocompleteTable" class="data-table" align="center" style="width:90%; font-family:Book Antiqua">
                <tr style="color:Blue">
                    <td align="center" style="font-weight:bold;">
                       Sr. No
                    </td>
                    <td align="center" style="font-weight:bold;">
                       Student Name
                    </td>
                    <td align="center" style="font-weight:bold;">
                       Div
                    </td>
                    <td align="center" style="font-weight:bold;">
                       Marks<br /> Obtained
                    </td>
                     <td align="center" style="font-weight:bold;">
                       Percent %
                    </td>
                     <td align="center" style="font-weight:bold;">
                       Address
                    </td>
                     <td align="center" style="font-weight:bold;">
                       Contact
                    </td>
                </tr>
            </table>
        </table>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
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

