<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="hscresult.aspx.cs" Inherits="Document_hscresult" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<script type="text/javascript">

    $(document).ready(function () {
        debugger;
        $('#wait').hide();
        $('#cdata').hide();
        $('#ddldivision').focus();
        fngetstandard();
        $('#txttotalmarks')[0].value = 900;
 
        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlclass option:selected')[0].text);
              

            }
        });
    });

    function fngetdata() {
        $('#wait').show();
        $.ajax
            ({
                type: "POST",
                url: "hscresult.aspx/GetResult",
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

    function fngetstandard() {

        debugger;

        $.ajax
            ({
                type: "POST",
                url: "hscresult.aspx/getstandard",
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
                        tds += "<td style='width:5%;'align='center'>";
                           tds += msg.d[z].YY; //standard
                        tds += "</td>"; 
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
                                tds += msg.d[z].Paper1F; //F
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Paper1A;      //A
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
                    if (z == 0) {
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

        function fnListOfStudent() {
            $('#wait').show();
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "hscresult.aspx/CreateCategorywiseinHtml",
                data: "{Division:'" + $('#ddldivision option:selected').text() + "'}",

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
                }
            });
        }

    function fngetDivison(Standartd) {
        debugger;

        $.ajax
            ({
                type: "POST",
                url: "hscresult.aspx/GetDivision",
                data: "{standard:'" + Standartd + "'}",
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=HSCResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function OnRadioClick() {
            $('#autocompleteTable').hide();
            //            $('#btnsubmit').attr('diabled', null);
        }

    </script>


<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination>> HSC Board Result Details Division Wise Result </span>
    
        <div class="header" style="padding-left: 0px; color:white;">
        <center>
        <table >
            <tr >
                <td id="g43">
                    <a href="hscresult.aspx" style="color: white">
                        <input type="radio" value="9" checked="checked" id="rbtmonth" class="inputRadio"
                            name="menu" onclick="window.open('hscresult.aspx','_self');" />&nbsp;&nbsp;DIVISION WISE RESULT&nbsp;&nbsp;
                        </a>
                </td>
                <td id="g44">
                    <a href="HSCCategoryWIseDocument.aspx" style="color: white">
                        <input type="radio" value="3" id="rbtcomputer" class="inputRadio" name="menu" onclick="window.open('HSCCategoryWIseDocument.aspx','_self');" />&nbsp;&nbsp; CATEGORYWISE REPORT&nbsp;&nbsp;
                    </a>
                </td>
                <td id="g45">
                    <a href="HSCTopperDocument.aspx" style="color: white">
                        <input type="radio" value="4" id="Radio1" class="inputRadio" name="menu" onclick="window.open('HSCTopperDocument.aspx','_self');" />&nbsp;&nbsp;TOPPERS LIST&nbsp;&nbsp;
                    </a>
                </td>
                  <td id="g46">
                    <a href="SummaryhscDocument.aspx" style="color: white">
                        <input type="radio" value="5" id="Radio2"  class="inputRadio" name="menu"
                            onclick="window.open('SummaryhscDocument.aspx','_self');" />&nbsp;&nbsp;SUMMARY REPORT&nbsp;&nbsp; </a>
                </td>
                 <td id="g47">
                    <a href="SubjectwiseHSCResult.aspx" style="color: white">
                        <input type="radio" value="5" id="Radio3"  class="inputRadio" name="menu"
                            onclick="window.open('SubjectwiseHSCResult.aspx','_self');" />&nbsp;&nbsp;SUBJECTWISE RESULT&nbsp;&nbsp; </a>
                </td>
                </tr>
                </table>
                </center>
    </div>
   <%-- <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2" disabled
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION&nbsp;
    </div>--%>
    <div class="form">
        <table class="data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
            <%--<tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="display:none;" />
                </td>
                <td class="Label" align="right" style="width: 20%;display:none;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="display:none;"/>
                </td>
            </tr>--%>
            <%--<tr>
                <td class="Label" align="right" style="width: 359px">
                     Batch&nbsp;&nbsp;
                </td>
                <td style="width: 66px">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td align="left" colspan="2">
                    &nbsp;</td>
            </tr>--%>
             <tr>
                <td class="Label" align="right">
                    Section&nbsp;&nbsp;
                </td>
                <td colspan="3" style="width: 360px">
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
            <%--<tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 140px;">
                        <option>Select</option>
                    </select>
                </td>
            </tr>
             <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Total Marks&nbsp;
                </td>
                <td>
                    <input type="text" id="txttotalmarks" style="width: 140px;" class="form-control input-sm" />
                </td>
            </tr>--%>
           <%-- <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Subject&nbsp;
                </td>
                <td>
                    <select id="ddlsubjectCode" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>--%>
            <%-- <tr>
                <td class="Label" align="right" style="width: 359px">
                    For Student&nbsp;&nbsp;
                </td>
                <td style="width: 66px">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width: 140px"/>
                </td>
                <td align="left" id="tdstudent" colspan="2">
                </td>
            </tr>--%>
            <tr>
                <td colspan="3" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <%-- <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />--%>
                      <input class="button" id="Button1" value="DownLoad File" type="button"
                        onclick="fnListOfStudent();" />

                  <%--  <input class="button" id="btndownload" value="DownLoad File" type="button"
                        onclick="window.location='Downloadfile.aspx?Heading=Fee Chart Register'" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>
             <table id="autocompleteTable" class="data-table" align="center" style="width: 90%; font-family:Book Antiqua">
                <tr style="color:Blue">
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Sr No
                    </td>
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Standard<br />
                      
                    </td>
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Total
                        Student
                    </td>
                    <td  id="paper1" rowspan="1" align="center" colspan="4" style="font-weight: bold;">
                       Division(  &nbsp;&nbsp;)
                    </td>
                   <%-- <td align="center" id="paper2" rowspan="1" colspan="4" style="font-weight: bold;">
                        B
                    </td>
                    <td align="center" id="paper3" rowspan="1" colspan="4" style="font-weight: bold;">
                       C
                    </td>--%>
                     <td align="center" rowspan="2" style="font-weight: bold;">
                        Total Pass
                        
                    </td>
                    <td align="center" rowspan="2" style="font-weight: bold;">
                        Per.%
                        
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
                   <%-- <td align="center" style="font-weight: bold;">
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
                    </td>--%>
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

