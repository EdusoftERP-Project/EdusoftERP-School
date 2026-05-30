<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="SubjectwiseHSCResult.aspx.cs" Inherits="Document_SubjectwiseHSCResult" %>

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
            $('#ddldivision').focus();
            fngetstandard();
          //  $('#txttotalmarks')[0].value = 900;

            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlclass option:selected')[0].text);


                }
            });
        });

        function fngetstandard() {

            debugger;

            $.ajax
            ({
                type: "POST",
                url: "SubjectwiseHSCResult.aspx/getstandard",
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

        function fngetDivison(Standartd) {
            debugger;

            $.ajax
            ({
                type: "POST",
                url: "SubjectwiseHSCResult.aspx/GetDivision",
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

        function fngetdata() {
            debugger;
            $('#wait').show();
            $.ajax
            ({
                type: "POST",
                url: "SubjectwiseHSCResult.aspx/GetHSCDetails",
                data: "{Standard:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',BatchCode:'" + $('#ddldivision option:selected').text() + "'}",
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
                        $('#ddldivision').focus();
                        $('#wait').hide();
                    });
                    return;
                }
            });
        }

        function addTableRowDetails(jQtable, msg) {
            debugger;
            deleteRow('autocompleteTable');
            var Access = '<%= Session["Access"] %>';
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
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:7%;'align='left' >";
                                tds += msg.d[z].StudentCode
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;


                            case 4:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject1
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject2
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject3
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject4
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject5
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject6
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject7
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject8
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject9
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].subject10
                                tds += "</td>";
                                break;
                            //                       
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
        function OnRadioClick() {
            $('#autocompleteTable').html('');
            $('#autocompleteTable').append("<tr><td align='center' rowspan='2' style='font-weight: bold;'>Sr No</td><td align='center' rowspan='2' style='font-weight: bold;'>Category</td><td align='center' colspan='3' style='font-weight: bold;'>No of Student Appear in Board Exam</td><td align='center' colspan='3' style='font-weight: bold;'>No of Student Passed in Board Exam</td></tr><tr><td align='center' style='font-weight: bold;'>Boys</td><td align='center' style='font-weight: bold;'>Girls</td><td align='center' style='font-weight: bold;'>Total</td><td align='center' style='font-weight: bold;'>Boys</td><td align='center' style='font-weight: bold;'>Girls</td><td align='center' style='font-weight: bold;'>Total</td></tr>");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            //            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            $('#btnsubmit').prop('disabled', null);
            //            $('#rbtexisting').prop('checked', null);
            //            $('#rbtnew').prop('checked', 'checked');
            //            if (ratio.value == "2") {
            //                $('#rbtexisting').prop('checked', 'checked');
            //                $('#rbtnew').prop('checked', null);
            //            }
            $('#ddldivision').focus();
        }


        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();


            $.ajax
            ({
                type: "POST",
                url: "SubjectwiseHSCResult.aspx/CreateMarksListinHtml",
                data: "{}",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    // getExcelFile(0);
                    // window.open('../reports/ReportViewer.aspx?FileName=BonafideCertificate.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    window.open('../reportfiles/Admin/StudentsList1.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    // document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnbtndownload').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
   

      
    </script>

<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Examination >> HSC Board Result Details Subject Wise Result </span>
    
        <div class="header" style="padding-left: 0px; font-family:Book Antiqua">
        <center>
        <table>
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
                        <input type="radio" value="4" id="Radio1" class="inputRadio" name="menu" onclick="window.open('HSCTopperDocument.aspx','_self');" />&nbsp;&nbsp;TOPPERS LIST&nbsp;&nbsp;
                    </a>
                </td>
                  <td id="g46">
                    <a href="SummaryhscDocument.aspx">
                        <input type="radio" value="5" id="Radio2"  class="inputRadio" name="menu"
                            onclick="window.open('SummaryhscDocument.aspx','_self');" />&nbsp;&nbsp;SUMMARY REPORT&nbsp;&nbsp; </a>
                </td>
                 <td id="g47">
                    <a href="SubjectwiseHSCResult.aspx">
                        <input type="radio" value="5" checked="checked" id="Radio3"  class="inputRadio" name="menu"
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
                <td colspan="3" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <%--<input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();"style="display:none;" />--%>

                    <input class="button" id="btndownload" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <%--   <tr>
                <td colspan="2" align="right">
                </td>
                <td>
                    <strong>&emsp;&emsp;&emsp;&emsp;&emsp;Pass- P / Fail- F / Absent- A</strong>
                </td>
            </tr>--%>
            <table id="autocompleteTable" class="data-table" align="center" style="width: 90%; font-family:Book Antiqua">
                <tr style="color:Blue">
                     <td align="center">
                        <b>Sr No</b>
                    </td>
                    <td align="center">
                        <b>Student Code</b>
                    </td>
                    <td align="center">
                        <b>Roll No</b>
                    </td>
                    <td align="center">
                        <b>Student Name</b>
                    </td>
                     <td align="center">
                        <b>ENGLISH</b>
                    </td>
                     <td align="center">
                        <b>HINDI</b>
                    </td>
                     <td align="center">
                        <b>MARATHI</b>
                    </td>
                     <td align="center">
                        <b>MATHS</b>
                    </td>
                     <td align="center">
                        <b>I.T.C</b>
                    </td>
                  
                     <td align="center">
                        <b>SCIENCE</b>
                    </td>
                     <td align="center">
                        <b> SOCIAL SCIENCE-1</b>
                    </td>
                     <td align="center">
                        <b> SOCIAL SCIENCE-2</b>
                    </td>
                      <td align="center">
                        <b> SOCIAL SERVICE</b>
                    </td>
                    <td align="center">
                        <b>Total</b>
                    </td>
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

