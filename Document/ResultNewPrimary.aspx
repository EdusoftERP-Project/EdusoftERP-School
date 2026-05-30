<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ResultNewPrimary.aspx.cs" 
Inherits="Document_ResultNewPrimary" %>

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
            $("#txtreopen").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtreopen")[0].value = fngetDate();
            $("#txtreopen").blur(function () {
                return validateDate($("#txtreopen")[0].value, $("#txtreopen"));
            });

           // $("#txtreopen").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //  $("#txtdatet").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdatet").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdatet")[0].value = fngetDate();
            $("#txtdatet").blur(function () {
                return validateDate($("#txtdatet")[0].value, $("#txtdatet"));
            });
            debugger;
            //           onclickMenu(49);
            GetMenuSubmDetails("81");
            fngetbatchcodes("2");
            $('#ddlbatch').prop('disabled', 'disabled');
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
        });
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
            var url = "";
            if ($('#ddlclass option:selected').text() == "FIRST" || $('#ddlclass option:selected').text() == "SECOND")
                stand = 1;
            else
                stand = 2;
            if ($('#ddlsemester option:selected').val() == "6") {

                url = "ResultNewPrimary.aspx/GetResultDetailsPrimaryFinal";
              //  url = "ResultSecondary28.aspx/GetResultDetailsPrimary";
            }
            else {
                 url = "ResultNewPrimary.aspx/GetResultDetailsPrimary";
               // url = "ResultSecondary28.aspx/GetResultDetailsPrimary";
            }
            if ($('#ddlsemester option:selected').val() == "6") {
                $('#autocompleteTablefinal').show();
                $('#autocompleteTable').hide();
                deleteRow('autocompleteTablefinal');
                deleteRow('autocompleteTable');
            }
            else {
                $('#autocompleteTable').show();
                $('#autocompleteTablefinal').hide();
                deleteRow('autocompleteTable');
                deleteRow('autocompleteTablefinal');
            }
            $.ajax({
                type: "POST",
                data: "{BatchId:'" + $('#ddlbatch option:selected').val() + "',studentCode:'" + $('#txtstudent')[0].value + "',standard:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',semester:'" + $('#ddlsemester option:selected').val() + "',batchcode:'" + $('#ddlbatch option:selected').val() + "',reopen:'" + $('#txtreopen')[0].value + "',date:'" + $('#txtdatet')[0].value + "',stand:" + stand + "}",
               // data: "{BatchId:'" + $('#ddlbatch option:selected').val() + "',studentCode:'" + $('#txtstudent')[0].value + "',standard:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',semester:'" + $('#ddlsemester option:selected').val() + "',batchcode:'" + $('#ddlbatch option:selected').val() + "',stand:" + stand + " , reopen:'" + $('#txtreopen')[0].value + "',curdate:'" + $('#txtdatet')[0].value + "'}",
                url: url,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                if ($('#ddlsemester option:selected').val() == "6") {
                                    addTableRowfinal('#autocompleteTablefinal', msg);
                                    $('#final').show();
                                    $('#autocompleteTable').hide();
                                    //enable download button
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                    $('#wait').hide();

                                } else {
                                    debugger;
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
                                //tds += msg.d[z].RollNumber;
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
                                //tds += msg.d[z].StudentCode;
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
                                //                                if(z>0)
                                //                                {
                                //                                    if(msg.d[z].strClass==msg.d[z-1].strClass)
                                //                                        tds+="";
                                //                                    else
                                //                                        tds += msg.d[z].strClass;
                                //                                }
                                //                                else
                                //                                    tds += msg.d[z].strClass;
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            //                             case 5: 
                            //                                tds += "<td style='width:20%;' >"; 
                            //                                tds += msg.d[z].Title; 
                            //                                tds += "</td>"; 
                            //                                break;     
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
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 17:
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
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0; //encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            debugger;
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
            debugger;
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

            debugger;

            var today = new Date();
var dd = today.getDate();
var mm = today.getMonth() + 1; //January is 0!

var yyyy = today.getFullYear();
if (dd < 10) {
  dd = '0' + dd;
} 
if (mm < 10) {
  mm = '0' + mm;
} 
var today = dd + '/' + mm + '/' + yyyy;


//var docname = "PrimaryResult" + today;
var docname = "PrimaryResult" ;

debugger;
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName="+docname+".html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function fnClearsubjectocde() {
           // fngetBatchCode($('#ddlbatch option:selected').text());
            if ($('#ddlbatch option:selected').val() != "0")
                $('#ddlsemester').focus();
            else
                $('#ddlsemester').focus();
        }
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Examination >> Print Student Marksheet - Progress Report</span>
    <div class="header" style="padding-left:38%;">
        <table style="font-size: 16px;">
                <tr>
            <td id="Td2" <%--style="display:none;"--%>>
            <a href="PrePrimaryResultNew.aspx" > <input type="radio" value="9" id="Radio1"  class="inputRadio"
                    name="menu" onclick="window.open('PrePrimaryResultNew.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="Td3" <%--style="display:none;"--%>>
            <a href="ResultNewPrimary.aspx"><input type="radio" value="3" id="Radio2" checked="checked" class="inputRadio" 
                   name="menu" onclick="window.open('ResultNewPrimary.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
            </td>
            <td id="Td4" <%--style="display:none;"--%>>
            <a href="ResultSecondary28.aspx"> <input type="radio" value="4" id="Radio3" class="inputRadio"  
                    name="menu" onclick="window.open('ResultSecondary28.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>
            </td>
             <%--<td id="g84" style=" display:none;" >
            <a href="JuniorCollegeResult.aspx"> <input type="radio" value="5"  id="Radio4" class="inputRadio"  
                    name="menu" onclick="window.open('JuniorCollegeResult.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>
            </td>--%>
        </tr>

    </table>
    </div>
    <div class="form">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td class="Label" style="width: 30%;display:none;" align="right">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" id="txtdate" colspan="1" style="display:none;">
                </td>
             <td class="Label" align="right" style="display:none;">
                    Section &nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px; display:none;">
                    <select id="ddlbatch" style="width: 134px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 133px;">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" colspan="2" style="display:none;">
                </td>
                 <td class="Label" align="right" style="width: 10%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 120px;">
                            <option>Select</option>
                        </select>
                </td>
                
            </tr>
            <tr>
               
            </tr>
           
            <tr>
                <td class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 25%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width:133px"
                        value="YYY" />
                </td>
                <td class="Label" align="right">
                    Semester&nbsp;&nbsp;
                </td>
                <td colspan="1">
                    <select class="inputText" id="ddlsemester" style="width: 133px;" onchange="fnClearsubjectocde();">
                        <option value="3">FIRST UNIT</option>
                        <option value="1">FIRST TERM</option>
                         <option value="4">SECOND UNIT </option>
                        <option value="2">SECOND TERM</option>
                       <%-- <option value="6">Final Report</option>--%>
                      
                       
                    </select>
                </td>
                <td class="Label" id="txtname" colspan="1" style="display:none;"s>
                </td>
           </tr>
           <tr>
              <td class="Label" align="right">
                    School Reopen On:&nbsp;&nbsp;
                </td>
                <td class="Label">
                    <input id="txtreopen" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width:145px"
                        />
                </td>              
                  <td class="Label" align="right" style="width: 14%;">
                Result Declared On:&nbsp;&nbsp; 
            </td>
            <td class="Label" colspan="0">
            <input id="txtdatet" onfocus="DoFocus(this);" class="form-control input-sm" style="width:145px"/>
            </td>
            </tr>
            <td colspan='3'></td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fndownload();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr style="color:Blue;">
                <td class="Label" style=" color:Blue; font-weight:bold;">
                    Sr
                </td>
                <td class="Label" style=" color:Blue; font-weight:bold;">
                    Roll No
                </td>
                <td class="Label" style=" color:Blue; font-weight:bold;">
                    Student Code
                </td>
                <td class="Label" align="center" style=" color:Blue; font-weight:bold;">
                   Student Name
                </td>
                <td class="Label" align="center" style=" color:Blue; font-weight:bold;">
                    Standard
                </td>
                <td class="Label" style=" color:Blue; font-weight:bold;">
                    Subject
                </td>
                <td class="Label" id="tdCheckBox1" style=" color:Blue; font-weight:bold;">
                    DDO
                </td>
                <td class="Label" id="tdCheckBox2" style=" color:Blue; font-weight:bold;">
                    OW
                </td>
                <td class="Label" id="tdCheckBox3" style=" color:Blue; font-weight:bold;">
                    PE
                </td>
                <td class="Label" id="td1" style=" color:Blue; font-weight:bold;">
                    ACT
                </td>
                <td class="Label" id="tdCheckBox4" style=" color:Blue; font-weight:bold;">
                    PRO
                </td>
                <td class="Label" id="tdCheckBox5" style=" color:Blue; font-weight:bold;">
                    TOB
                </td>
                <td class="Label" id="tdCheckBox6" style=" color:Blue; font-weight:bold;">
                    HCW
                </td>
                <td class="Label" id="tdCheckBox7" style=" color:Blue; font-weight:bold;">
                    OTH
                </td>
                <td class="Label" id="tdCheckBox8" style=" color:Blue; font-weight:bold;">
                    THE
                </td>
                <td class="Label" id="tdCheckBox9" style=" color:Blue; font-weight:bold;">
                    OP
                </td>
                <td class="Label" style=" color:Blue; font-weight:bold;">
                    Total
                </td>
                <td class="Label" style=" color:Blue; font-weight:bold;">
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
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Sr.No
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Roll No
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                   Student Code
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                   Student Name
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Standard
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Subject
                </td>
                <td class="Label" id="td5" style="text-align:center;font-weight:bold;">
                    OW
                </td>
                <td class="Label" id="td6" style="text-align:center;font-weight:bold;">
                    PE
                </td>
                <td class="Label" id="td7" style="text-align:center;font-weight:bold;">
                    ACT
                </td>
                <td class="Label" id="td8" style="text-align:center;font-weight:bold;">
                    PRO
                </td>
                <td class="Label" id="td9" style="text-align:center;font-weight:bold;">
                    TOB
                </td>
                <td class="Label" id="td10" style="text-align:center;font-weight:bold;">
                    HCW
                </td>
                <td class="Label" id="td11" style="text-align:center;font-weight:bold;">
                    UT
                </td>
                <td class="Label" id="td12" style="text-align:center;font-weight:bold;">
                    OTH
                </td>
                <td class="Label" id="td13" style="text-align:center;font-weight:bold;">
                    THE
                </td>
                <td class="Label" id="td14" style="text-align:center;font-weight:bold;">
                    OP
                </td>
                <td class="Label" id="td15" style="text-align:center;font-weight:bold;">
                    PRA
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Total
                </td>
                <td class="Label" style="text-align:center;font-weight:bold;">
                    Grade
                </td>
            </tr>
        </table>
        </div>
    </div>
           <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

