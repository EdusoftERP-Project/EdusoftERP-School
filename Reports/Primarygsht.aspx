<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Primarygsht.aspx.cs" 
Inherits="Reports_Primarygsht" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            //           onclickMenu(49);
            //            GetMenuSubmDetails("81");
            fngetbatchcodes("2");
            // $('#ddlbatch').prop('disabled', 'disabled');
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        if ($('#txtstudent')[0].value.length >= 1) {
                            fngetStudentCode($('#txtstudent'));
                        }
                    }
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#ddlsemester').change(function () {
                if ($('#ddlsemester').val() == "5")
                    window.location = '../Document/PrimaryResultNew.aspx';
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
            $('#ddlsemester').focus();
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
        });
        function fngetStudentCodeOnEnter(control) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#ddlbatch')[0].value = msg.d[0].BatchCode;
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
                            $('#ddlbatch')[0].value = LTrim(RTrim(loc_array[4]));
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


        function fnGreesheet() {
            debugger;
            $('#wait').show();
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {

                    $('#ddlsemester').focus();
                    $('#btnsubmit').prop('disabled', null);
                });
                return;
            }

            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select class', 'Information Message', function (r) {

                    $('#ddlclass').focus();
                    $('#btnsubmit').prop('disabled', null);
                });
                return;
            }
            var stand = "";
            var  url = "";
            if ($('#ddlclass option:selected').text() == "FIRST STD" || $('#ddlclass option:selected').text() == "SECOND STD")
                stand = 1;
            else
                stand = 2;
            if ($('#ddlsemester option:selected').val() == "6") {

                url = "Primarygsht.aspx/GetResultDetailsPrimaryFinal";
            }
            else {
            url="Primarygsht.aspx/GetResultDetailsPrimary";
            }
        if ($('#ddlsemester option:selected').val() == "6") {
            $('#autocompleteTablefinal').show();
            deleteRow('autocompleteTablefinal');
        }
        else {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
        }
            $.ajax({
                type: "POST",
                data: "{BatchId:'" + $('#ddlbatch option:selected').val() + "',studentCode:'" + $('#txtstudent')[0].value + "',standard:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',semester:'" + $('#ddlsemester option:selected').val() + "',batchcode:'" + $('#ddlbatch option:selected').val() + "',stand:" + stand + ", reopen: '" + $('#txtreopen')[0].value + "',date:'"+ $('#txtdatet')[0].value + "'}",
                url: url,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#ddlsemester option:selected').val() == "6") {
                                    addTableRowfinal('#autocompleteTablefinal', msg);
                                    $('#final').show();
                                    $('#autocompleteTable').hide();
                                    //enable download button
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                    $('#wait').hide();

                                }
                                else {
                                    addTableRow('#autocompleteTable', msg);
                                    //enable download button
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                    $('#wait').hide();
                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                    $('#wait').hide();
                                }); return;
                            }
                        }
                        else {
                            jAlert('result not ready.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#wait').hide();
                    });
                    return;
                }
            });
        }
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
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;'align='left' >";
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
                                tds += msg.d[z].TOB;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].HCW;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].OTH;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRA;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 18:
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


        function addTableRowfinal(jQtable, msg) {
            debugger;

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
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
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO1;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW1;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE1;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AC1;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRO1;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].TOB1;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].HCW1;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].OTH1;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE1;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL1;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRA1;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks1;
                                tds += "</td>";
                                break;
                            case 18:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades1;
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
        function ShowmodaldialogueBox() {
            window.open('../reports/ReportViewer.aspx?FileName=Greensheet_Previous.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        }
        function ClearForm() {
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
            $('#txtname')[0].innerHTML = "";
            $('#ddldivision').val("0");
            fngetbatchcodes("2");
            $('#txtstudent')[0].value = "YYY";
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddlbatch').val("0");
            $('#ddlsemester').focus();
        }
        function fndownload() {
            //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=PrimaryResult.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
//        function fnClearsubjectocde() {
//            fngetBatchCode($('#ddlbatch option:selected').text());
//            if ($('#ddlbatch option:selected').val() != "0")
//                $('#ddlsemester').focus();
//            else
//                $('#ddlsemester').focus();
//        }
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Examination >> Primary Greensheet</span>
    <div class="header" style="padding-left:0px">
    <center>
        <table style="font-size: 16px;">
        <tr>
             <td id="g81" <%--style="display:none;"--%>>
            <a href="PrePrimarygsht.aspx"><input type="radio" value="3" id="Radio1"  class="inputRadio" 
                   name="menu" onclick="window.open('PrePrimarygsht.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>

            <td id="g82" <%--style="display:none;"--%>>
            <a href="Primarygsht.aspx"><input type="radio" value="3" id="rbtcomputer" checked="checked" class="inputRadio" 
                   name="menu" onclick="window.open('Primarygsht.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="g83" <%--style="display:none;"--%>>
            <a href="Secondarygsht.aspx"> <input type="radio" value="4" id="rbtterm" class="inputRadio"  
                    name="menu" onclick="window.open('Secondarygsht.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
            </td>
        </tr>
    </table>
    </center>
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td class="Label" align="right" style="width:30%;">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate">
                </td>
            
                <td class="Label" align="right">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 145px;">
                      <%-- <option value="3">First Unit Test</option>--%>
                       <%-- <option value="1">First Semester</option>--%>
                       <%-- <option value="4">Second Unit Test</option>--%>
                     <%--   <option value="2">Second Semester</option>--%>
                    <%--    <option value="5">CCE</option>--%>
                       <option value="6">Final Greensheet</option>
                        
                    </select>
                </td>
                </tr>
            <tr style=" display: none;">
                <td class="Label" align="right" >
                   Section&nbsp;&nbsp;
                </td>
                <td class="Label" colspan="4">
                    <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 145px;"  class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                            <option>Select</option>
                        </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                   For Student&nbsp;&nbsp;
                </td>
                <td class="Label">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width:145px"
                        value="YYY" />
                </td>

              
              <td class="Label" align="right" style ="display:none";>
                    School Reopen On:&nbsp;&nbsp;
                </td>
                <td class="Label" style ="display:none">
                    <input id="txtreopen" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width:145px"
                        />
                </td>


                <td class="Label" id="txtname" colspan="2">
                </td>
            </tr>
            <tr>
            <td class="Label" align="right" style ="display:none">
                Result Declared On:&nbsp;&nbsp; 
            </td>
            <td class="Label" colspan="4" style ="display:none">
            <input id="txtdatet" onfocus="DoFocus(this);" class="form-control input-sm" style="width:145px"/>
            </td>
            </tr>
            
            <%--<tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>--%>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />
                    <input class="button" id="btndownload" value="Download" type="button" disabled="disabled"
                        onclick="fndownload();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
           <%-- <tr>
                <td colspan="4">
                </td>
            </tr>--%>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Sr
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    RN
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Code
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Name
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    STD
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Subject
                </td>
                <td class="Label" id="tdCheckBox1" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OW
                </td>
                <td class="Label" id="tdCheckBox2" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PE
                </td>
                <td class="Label" id="tdCheckBox3" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    ACT
                </td>
                <td class="Label" id="td1" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PRO
                </td>
                <td class="Label" id="tdCheckBox4" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    TOB
                </td>
                <td class="Label" id="tdCheckBox5" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    HCW
                </td>
                <td class="Label" id="tdCheckBox6" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    UT
                </td>
                <td class="Label" id="tdCheckBox7" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OTH
                </td>
                <td class="Label" id="tdCheckBox8" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    THE
                </td>
                <td class="Label" id="tdCheckBox9" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OP
                </td>
                <td class="Label" id="td2" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PRA
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Total
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Grade
                </td>
            </tr>
        </table>
    </div>
     <div  id="final" style="display:none;">
      
      <div style="text-align:center;background-color:ButtonFace;font-size:medium"><strong>Semester-I & Semester-II</strong></div>
        <div>
         <table id="autocompleteTablefinal" class="data-table" style="width: 100%;">
     
            <tr>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold; font-family: Book Antiqua; color: Blue;">
                    Sr
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    RN
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Code
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Name
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    STD
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Subject
                </td>
                <td class="Label" id="td3" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OW
                </td>
                <td class="Label" id="td4" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PE
                </td>
                <td class="Label" id="td5" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    ACT
                </td>
                <td class="Label" id="td6" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PRO
                </td>
                <td class="Label" id="td7" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    TOB
                </td>
                <td class="Label" id="td8" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    HCW
                </td>
                <td class="Label" id="td9" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    UT
                </td>
                <td class="Label" id="td10" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OTH
                </td>
                <td class="Label" id="td11" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    THE
                </td>
                <td class="Label" id="td12" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    OP
                </td>
                <td class="Label" id="td13" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    PRA
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Total
                </td>
                <td class="Label" style=" text-transform:uppercase;text-align:center;font-weight:bold;font-family: Book Antiqua; color: Blue;">
                    Grade
                </td>
            </tr>
        </table>
        </div>
    </div>

     <div align="center" id="wait">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

