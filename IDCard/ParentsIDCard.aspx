<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ParentsIDCard.aspx.cs" Inherits="IDCard_ParentsIDCard" %>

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
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#tddwonload').hide();

            $('#trstud').hide();
            fngetbatchcode("1");
            $('#ddlbatch').val("0");
            $('#ddlbatch').focus();
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    //                    fnGetBookType();
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

        });
        function OnRadioClick(radio) {
            debugger;
            deleteRow('autocompleteTable');
            fngetbatchcode("1");
            fngetbatchcode("1");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            deleteRow('autocompleteTable');
            fnClearSession();
            if (radio.value == "2") {
                $("#tdBatch").hide();
                $('#trstud').show();
                $('#parents').show();
                $('#txtstudent').focus();
                $('#rbtstudent').attr('checked', 'checked');
                $('#rbtbatch').prop('checked', null);


            }
            else {
                $("#tdBatch").show();
                $('#trstud').hide();
                $('#parents').show();
                $('#ddlbatch').focus();
                $('#rbtbatch').prop('checked', 'checked');
                $('#rbtstudent').prop('checked', null);
            }
            $("#tddwonload").hide();
            $('#btnsubmit').prop('disabled', null);
            $('#btndownload').attr('disabled', 'disabled');
            $('#tdbatchfor')[0].innerHTML = "";

            $('#txtstudent')[0].value = "";
        }
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + $(control)[0].value + "',fee_type:'" + '' + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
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
        function fnInsert() {
            debugger;
            if ($('input[name=radiobutton]:checked').val() == "1") {
                fnInsertStudent()
            }
            else if ($('input[name=radiobutton]:checked').val() == "2") {
                fnStudentWise();
            }
        }
        function fnStudentWise() {
            if ($('#txtstudent')[0].value == "") {
                jAlert('Please enter Student code', 'Message', function (r) {
                    $('#txtstudent').focus();
                });
                return;
            }
            //            $('#btnsubmit').attr('disabled', 'disabled');
            $.ajax({
                type: "POST",
                data: "{studentID:'" + $('#txtstudent')[0].value + "'}",
                url: "ParentsIDCard.aspx/GetIDCardStudentWise",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d.length > 0) {
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            document.body.style.cursor = "default";
                            $('#tddwonload').show();
                            $('#btndownload').prop('disabled', null);
                            $('#btnview').prop('disabled', null);
                        }

                        else {
                            jAlert('Record not found', 'Information Message', function (r) {
                                $('#tddwonload').hide();
                                $('#btnsubmit').prop('disabled', null);
                                document.body.style.cursor = "default";
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                            }); return;
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error while id card generation.', 'Error generation', 'Error Message', function (r) {
                        $('#tddwonload').show();
                        document.body.style.cursor = "default";
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                    });
                    return;
                }
            });
        }
        function fnInsertStudent() {
           
                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select Section', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                    });
                    return;
                }
                if ($('#ddlclass option:selected').val() == "0") {
                    jAlert('Please select class.', 'Information Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
           
            document.body.style.cursor = "wait";
            $('#btnsubmit').attr('disabled', 'disabled');
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{BatchId:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Student:'" + $('#txtstudent')[0].value + "',Division:'" + $('#ddldivision option:selected').text() + "',Radio:'" + $('input[name=radiobutton1]:checked').val() + "'}",
                url: "../IDCard/ParentsIDCard.aspx/GetIDCardDate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#autocompleteTable').show();
                                addTableRow('#autocompleteTable', msg);
                                
                                document.body.style.cursor = "default";
                                $('#tddwonload').show();
                                if (blnk == "0")
                                    $('#btndownload').prop('disabled', null);
                                else
                                    $('#btndownload').prop('disabled', true);
                                $('#btnview').prop('disabled', null);
                            }
                            else {
                                jAlert('Record not found or Photo not updated', 'Information Message', function (r) {
                                    $('#tddwonload').hide();
                                    $('#btnsubmit').prop('disabled', null);
                                    document.body.style.cursor = "default";
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                }); return;
                            }
                        }
                        else {
                            jAlert('Record not found or Photo not updated.', 'Information Message', function (r) {
                                $('#tddwonload').hide();
                                $('#btnsubmit').prop('disabled', null);
                                document.body.style.cursor = "default";
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                            }); return;
                        }
                    }
                    else {
                        jAlert('Record not found or Photo not updated.', 'Information Message', function (r) {
                            $('#tddwonload').hide();
                            document.body.style.cursor = "default";
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while id card generation.', 'Error generation', 'Error Message', function (r) {
                        $('#tddwonload').show();
                        document.body.style.cursor = "default";
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                    });
                    return;
                }
            });
        }
        var blnk = 0;
        function addTableRow(jQtable, msg) {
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
                                if (($('input[name=radiobutton1]:checked').val() == "1" && (msg.d[z].ImagepathF == "1" || msg.d[z].Source == "")) || ($('input[name=radiobutton1]:checked').val() == "2" && (msg.d[z].ImagepathM == "2" || msg.d[z].Destination == ""))) {
                                    tds += "<td style='width:5%;background-color: #ffcccc;'align='center'>";
                                    blnk = 1;
                                }
                                else
                                    tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                if (($('input[name=radiobutton1]:checked').val() == "1" && (msg.d[z].ImagepathF == "1" || msg.d[z].Source == "")) || ($('input[name=radiobutton1]:checked').val() == "2" && (msg.d[z].ImagepathM == "2" || msg.d[z].Destination == "")))
                                    tds += "<td style='width:5%;background-color: #ffcccc;'align='center'>";
                                else
                                    tds += "<td style='width:5%;'align='left' >";
                                if (z == 0)
                                    tds += msg.d[z].StudentCode;
                                else
                                    if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode)
                                        tds += msg.d[z].StudentCode;
                                    else
                                        tds += "-";

                                tds += "</td>";
                                break;
                            case 2:
                                if (($('input[name=radiobutton1]:checked').val() == "1" && (msg.d[z].ImagepathF == "1" || msg.d[z].Source == "")) || ($('input[name=radiobutton1]:checked').val() == "2" && (msg.d[z].ImagepathM == "2" || msg.d[z].Destination == "")))
                                    tds += "<td style='width:5%;background-color: #ffcccc;text-transform: uppercase;'align='center'>";
                                else
                                    tds += "<td style='width:20%;text-transform: uppercase;'align='left' >";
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
                                if (($('input[name=radiobutton1]:checked').val() == "1" && (msg.d[z].ImagepathF == "1" || msg.d[z].Source == "")) || ($('input[name=radiobutton1]:checked').val() == "2" && (msg.d[z].ImagepathM == "2" || msg.d[z].Destination == "")))
                                    tds += "<td style='width:5%;background-color: #ffcccc;text-transform: uppercase;'align='center'>";
                                else
                                    tds += "<td style='width:20%;text-transform: uppercase;'align='left' >";
                                if ($('input[name=radiobutton1]:checked').val() == "1")
                                    tds += msg.d[z].FatherName;
                                else if ($('input[name=radiobutton1]:checked').val() == "2")
                                    tds += msg.d[z].MotherName;
                                tds += "</td>";
                                break;
                            case 3:
                                if (($('input[name=radiobutton1]:checked').val() == "1" && (msg.d[z].ImagepathF == "1" || msg.d[z].Source == "")) || ($('input[name=radiobutton1]:checked').val() == "2" && (msg.d[z].ImagepathM == "2" || msg.d[z].Destination == "")))
                                    tds += "<td style='width:5%;background-color: #ffcccc;'align='center'>";
                                else
                                    tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;

                            case 4:
                                if (($('input[name=radiobutton1]:checked').val() == "1" && (msg.d[z].ImagepathF == "1" || msg.d[z].Source == "")) || ($('input[name=radiobutton1]:checked').val() == "2" && (msg.d[z].ImagepathM == "2" || msg.d[z].Destination == "")))
                                    tds += "<td style='width:5%;background-color: #ffcccc;'align='center'>";
                                else
                                    tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].ClassFor + "/" + msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 5:
                                if (($('input[name=radiobutton1]:checked').val() == "1" && (msg.d[z].ImagepathF == "1" || msg.d[z].Source == "")) || ($('input[name=radiobutton1]:checked').val() == "2" && (msg.d[z].ImagepathM == "2" || msg.d[z].Destination == "")))
                                    tds += "<td style='width:5%;background-color: #ffcccc;'align='center'>";
                                else
                                    tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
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
            window.open('../idcardDetails.aspx', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        }
        function ClearForm() {
            fnClearSession();
            $('#ddlbatch').val("0");
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#btnsubmit').prop('disabled', null);
            $('#tddwonload').hide();
            fngetbatchcode("1");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').val("0");
            deleteRow('autocompleteTable');
            $('#ddlbatch').focus();

            $('#txtstudent')[0].value = "YYY";
        }
        function fnClearSession() {
            $.ajax({
                type: "POST",
                url: "ParentsIDCard.aspx/ClearSession",
                contentType: "application/json;charset=utf-8",
                dataType: "",
                success: function () {
                },
                error: function () {
                    alert('Error while downloading file.');

                }
            });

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
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=ParentsIDCard.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function fnGetClass(selectedval) {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetClass",
                data: "{Batch_ID:'" + $('#hiddenbatchid')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlclass').get(0).options.length = 0
                        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
                        });
                        $('#ddlclass').bind("change", function () {
                            $('#ddldivision').focus();
                        });
                        $('#ddlclass').text();
                    }
                    else {
                        jAlert('Please create class master', 'Information Message', function (r) {
                            $('#ddlclass').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }
        function Download() {
            debugger;
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "ParentsIDCard.aspx/CreateParentsIDCard",
                data: "{Radio:'" + $('input[name=radiobutton1]:checked').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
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
       
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Documents >> Parents ID Card </span>
    <div class="header" style="padding-left: 38%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43">
                    <a href="IDCard.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('IDCARD_New.aspx','_self');" />&nbsp;&nbsp;STUDENT
                    </a>&nbsp;&nbsp;
                </td>
                <td id="g44">
                    <a href="ParentsIDCard.aspx">
                        <input type="radio" checked="checked" value="3" id="rbtcomputer" class="inputRadio"
                            name="menu" onclick="window.open('ParentsIDCard.aspx','_self');" />&nbsp;&nbsp;PARENTS
                    </a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <input type="radio" value="1" id="rbtbatch" checked="checked" class="inputRadio"
            onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;Section wise&nbsp;&nbsp;<input
                type="radio" value="2" id="rbtstudent" class="inputRadio" onclick="OnRadioClick(this);"
                name="radiobutton" />&nbsp;&nbsp;Student wise
    </div>
    <div class="form">
    <div>
        <table id="tdBatch" class="data-table" style="width: 100%">
            <tr>
                <td class="Label" align="right" style="width: 40%">
                    Section &nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="left" id="tdbatchfor">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
  <%--          <tr id="trstud" style="width: 100%;">
                <td height="50px" class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtstudent"  value="YYY" style="width: 150px;" onfocus="DoFocus(this);"
                        class="inputText" />
                </td>
             
            </tr>--%>
            </table>
   </div>
   <div>
         <table id="trstud" style="width: 100%;" class="data-table">
            <tr>
                <td height="50px" class="Label" align="right">
                    Student Code&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtstudent" onfocus="DoFocus(this);" class="inputText" />
                </td>
            </tr>
          
        </table>
        </div>
        <div>
                 <table id="parents"  class="data-table" style="width: 100%" >
   
            <tr >
                <td style="padding-left: 40%;" colspan="3">
                    <input type="radio" checked="checked" value="1" id="Radio1" name="radiobutton1" />&nbsp;&nbsp;FATHER
                    <input type="radio" value="2" id="Radio2" name="radiobutton1" />&nbsp;&nbsp;MOTHER
                </td>
            </tr>
        </table>
      </div>
        <table style="width: 100%;">
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnInsert();" />
                    <input class="button" id="btndownload" disabled="disabled" value="Download" type="button"
                        onclick="Download();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
            <%--<tr id="tddwonload">
                <td align="center" colspan="4">
                    <asp:ImageButton ID="Button1" runat="server" OnClick="Button1_Click" Height="70px"
                        ImageUrl="~/Images/print_idcard.jpg" Width="64px" />
                </td>
            </tr>--%>
        </table>
        <table id="autocompleteTable" class="data-table" align="center" style="width: 80%;">
            <tr>
                <td align="center" style="width: 6%;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 15%;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 30%;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                <td style="width: 30%;color:#2A11CB ;" align="center">
                    <b>Parent Name</b>
                </td>
                   <td style="width: 10%;color:#2A11CB ;" align="center">
                    <b>Standard</b>
                </td>
                <td style="width: 10%;color:#2A11CB ;" align="center">
                    <b>Roll No</b>
                </td>
             
            </tr>
        </table>
    </div>
</asp:Content>
