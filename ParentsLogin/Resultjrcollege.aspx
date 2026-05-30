<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Resultjrcollege.aspx.cs" Inherits="ParentsLogin_Resultjrcollege" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
          a
          {
      	    color:#E8FAFA;
          }
          a:hover 
          {
      	    color:#ABD5DA;
      	    text-decoration:none;
          }
    </style>
        <link rel="stylesheet" href="css/bootstrap.min.css" />
    <script type="text/javascript" src="Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="Javascript/jquery.alerts.js"></script>
    <link rel="stylesheet" type="text/css" href="App_Themes/jquery.alerts.css" />
    <link href="bower_components/style.css" rel="stylesheet" type="text/css" />
    <script src="Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#txtstudent')[0].value=<%=Session["StudentCode"]%>;
           //  GetMenusDetails();
//            $('#txtdate')[0].innerHTML = fngetTodaysDate();
//            fngetbatchcodes("1");
            $('#ddlbatch').prop('disabled', 'disabled');
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        if ($('#txtstudent')[0].value.length >= 1) {
//                            fngetStudentCode($('#txtstudent'));

                        }
                    }
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });


            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }
                }
            });
            $('#ddlclass').focus();
        });

         function fngetbatchcodes(cnt) {
         debugger;
            $.ajax({
                type: "POST",
                url: "Result.aspx/GetBatchcodemastercourse",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d[0] != "") {
                    debugger;
                        fnGreesheet111(msg);

                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
        function GetMenusDetails() {
            var arr = [];
            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                data: '{Type: "' + 81 + '"}',
                success: function (msg) {
                    if (msg.d.length > 0) {
                        var id = "", pre = 0, pri = 0, sec = 0;
                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                            if (parseInt(ad) == "81")
                                pre = 1;
                            if (parseInt(ad) == "82")
                                pri = 1;
                            if (parseInt(ad) == "83")
                                sec = 1;
                        }
                        if (parseInt(msg.d.length) > "1" && parseInt(pre) == "1") {
                            for (var k = 81; k < 84; k++) {
                                var b = true;
                                for (var p = 0; p < arr.length; p++) {
                                    if (k == arr[p]) {
                                        b = false;
                                        var id = "#g" + k;
                                        $(id).show();
                                    }
                                }
                                if (b) {
                                    var id = "#g" + k;
                                    $(id).hide();
                                }
                            }
                        }
                        var data = document.location.pathname.match(/[^\/]+$/)[0];
                        if (data == "PrePrimaryResultNew.aspx" && parseInt(pre) == "1")
                            return false;

                        if (parseInt(pre) == "1")
                            window.parent.location = "../Document/PrePrimaryResultNew.aspx";
                        else if (parseInt(pre) != "1" && parseInt(pri) == "1")
                            window.parent.location = "../Document/PrimaryResultNew.aspx";
                        else if (parseInt(pre) != "1" && parseInt(sec) == "1")
                            window.parent.location = "../Document/SecondaryResultNew.aspx";
                    }
                    else {
                        for (var k = 81; k < 84; k++) {
                            var id = "#g" + k;
                            $(id).show();
                        }
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function fngetStudentCodeOnEnter(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:''}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
                                //$('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                //$('#txtbatchfor')[0].innerHTML =msg.d[0].BatchFor;
                                //fnGetClass(msg.d[0].Class);
                                $('#txtdivision')[0].value = msg.d[0].Division;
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
        function fngetStudentCode(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByBatch",
                data: "{surname:'" + $(control)[0].value + "',Batch:'" + $('#hiddenBatchID')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4])); ;
                            $('#txtdivision')[0].value = LTrim(RTrim(loc_array[8]));
                            fngetSubjectCode($('#txtsubjectCode'));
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
           function fnGreesheet111(batch) {
           debugger;
        
        if(batch=="PRIMARY")
        {
         var myvar = $('#txtstudent')[0].value;
            '<%Session["STD"] = "' + myvar +'"; %>' ;

         var myvar1 = $('#ddlsemester option:selected').val();
            '<%Session["SEM"] = "' + myvar1 +'"; %>' ;
         fnGreesheet();
        }else if(batch=="PRE-PRIMARY"){
         var myvar = $('#txtstudent')[0].value;
            '<%Session["STD"] = "' + myvar +'"; %>' ;

         var myvar1 = $('#ddlsemester option:selected').val();
            '<%Session["SEM"] = "' + myvar1 +'"; %>' ;
        }
        else if(batch=="SECONDARY"){
         var myvar = $('#txtstudent')[0].value;
            '<%Session["STD"] = "' + myvar +'"; %>' ;

         var myvar1 = $('#ddlsemester option:selected').val();
            '<%Session["SEM"] = "' + myvar1 +'"; %>' ;
        }
        else if(batch=="JR.COLLEGE"){
         var myvar = $('#txtstudent')[0].value;
            '<%Session["STD"] = "' + myvar +'"; %>' ;

         var myvar1 = $('#ddlsemester option:selected').val();
            '<%Session["SEM"] = "' + myvar1 +'"; %>' ;
        }
           
           
           
      }

        function fnGreesheet() {
        debugger;
            if ($('#ddlsemester option:selected').val() == "6") {

                url = "Result.aspx/GetResultDetailsPrimaryFinal";
            }
            else {
                url = "Result.aspx/GetResultDetailsPrimary";
            }
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $.ajax({
              type: "POST",
       
               url: url,
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
 
                success: function (msg) {
                debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                fndownload();
//                                $('#btndownload').prop('disabled', null);
//                                $('#btnview').prop('disabled', null);
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
//                                    $('#btndownload').attr('disabled', 'disabled');
//                                    $('#btnview').attr('disabled', 'disabled');
                                }); return;
                            }
                        }
                        else {
                            jAlert('result not ready.', 'Information Message', function (r) {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                    });
                    return;
                }
            });
        }
        function addTableRow(jQtable, msg) {
        debugger;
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

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRO;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades;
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
        function ClearForm() {
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
           // fngetbatchcodes("1");
            $('#txtname')[0].innerHTML = "";
            $('#txtstudent')[0].value = "YYY";
            $('#ddldivision').val("0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
           // fngetbatchcodes("1");
            $('#ddlsemester').focus();
            //            $('#txtdivision')[0].value=""; 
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
//            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=PrePrimaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
           var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=PrimaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function fnClearsubjectocde() {
//            fngetBatchCode($('#ddlbatch option:selected').text());
            if ($('#ddlbatch option:selected').val() != "0")
                $('#ddlclass').focus();
            else
                $('#ddlsemester').focus();
        }
    
    </script>
<%--<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Documents >> Pre-Primary Result</span>--%>
    <%--<div class="header" style="padding-left:38%;background-color:#060613">
        <table style="font-size: 16px;">
        <tr>
            <td id="g81" style="">
            <a href="PrePrimaryResultNew.aspx" > <input type="radio" value="9" id="rbtmonth" checked="checked" class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryResultNew.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g82" style="">
            <a href="ResultPrimary28.aspx"><input type="radio" value="3" id="rbtcomputer"  class="inputRadio" 
                   name="menu" onclick="window.open('ResultPrimary28.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g83" style="">
            <a href="ResultSecondary28.aspx"> <input type="radio" value="4" id="rbtterm" class="inputRadio"  
                    name="menu" onclick="window.open('ResultSecondary28.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
            </td>
        </tr>
    </table>
    </div>--%>
    <div class="form">
     <table style="width: 100%;">
            <tr align="center">
                <td align="center" class="header">
                   &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; Student Result
                </td>
            </tr>
        </table>
        <table class="data-table" width="90%" id="table1">
            <tr style="display:none;">
                <td class="Label" align="right">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="">
                </td>
                <td class="Label" align="right">
                  Semester&nbsp;&nbsp;  
                </td>
                <td colspan="" style="">
                    <%--<select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnClearsubjectocde();">
                   <select class="inputText" id="Select1" style="width: 133px;">
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                        <option value="3">First Unit Test</option>
                        <option value="4">Second Unit Test</option>
                    </select>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="display:none;">
                    <%--Batch Code--%>&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;display:none;">
                    <select id="ddlbatch" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <%--<td class="Label" id="txtbatchfor" colspan="2">
                </td>--%>
            </tr>
            <tr style="display:none;">
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                            <option>Select</option>
                        </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" style="width:145px" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" disabled="disabled" />
                </td>

                <td class="Label" align="right">
                  Semester&nbsp;&nbsp;  
                </td>
                <td colspan="" style="">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnClearsubjectocde();">              
                        <option value="1">First Semester</option>
                        <option value="2">Second Semester</option>
                       <%-- <option value="3">First Unit Test</option>
                        <option value="4">Second Unit Test</option>
                         <option value="5">CCE</option>--%>
                        <option value="6">Final Report</option>
                    </select>
                </td>


                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetbatchcodes();" />
                    <input class="button" style="display:none;" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fndownload();" />
                    <input class="button" id="btnclear" style="display:none;" value="Clear" type="button" onclick="ClearForm();" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td class="Label">
                    Sr
                </td>
                <td class="Label">
                    RN
                </td>
                <td class="Label">
                    Code
                </td>
                <td class="Label" align="center">
                    Name
                </td>
                <td class="Label" align="center">
                    STD
                </td>
                <td class="Label">
                    Subject
                </td>
                <td class="Label" id="tdCheckBox1">
                    UNM</td>
                <td class="Label" id="tdCheckBox2">
                    BHR
                </td>
                <td class="Label" id="tdCheckBox3">
                    SBM
                </td>
                <td class="Label" id="td1">
                    ATD
                </td>
                <td class="Label" id="tdCheckBox4">
                    PRAC
                </td>
                <td class="Label" id="tdCheckBox5">
                    WRT
                </td>
                <td class="Label" id="tdCheckBox6">
                    ORAL
                </td>
                <td class="Label">
                    Total
                </td>
                <td class="Label">
                    Grade
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

