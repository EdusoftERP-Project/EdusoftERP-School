<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StudentClassTransfer.aspx.cs" Inherits="Master_StudentClassTransfer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#ddlbatch').focus();
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });


            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    ToSection($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    //fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });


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
            $('#ddldivision').bind('change', function () {
                if ($(this).val != 0) {
                    deleteRow('autocompleteTable');
                    fngetdataforEntry();
                }
            });
        });


        function ToSection(batch, standard) {
            $.ajax
            ({
                type: "POST",
                url: "StudentClassTransfer.aspx/GetToSection",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        if (msg.d[0].GRNEW != "") {
                            $('#ddlbatch1').children('option').remove();
                            $("#ddlbatch1").append("<option value='" + (msg.d[0].GRNEW) + "'>" + (msg.d[0].GRNEW) + "</option>");
                            $('#ddlclass1').children('option').remove();
                            $("#ddlclass1").append("<option value='" + (msg.d[0].state) + "'>" + (msg.d[0].state) + "</option>");
                        }
                        else {
                            jAlert('Note: First create the same section & standard master in the next academic year.', 'Information Message', function (r) {
                            });
                            return;
                        }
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

        function GetCategory1(count, viku) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch1 option:selected').text() + "',classname:'" + $('#ddlclass1 option:selected')[0].text + "',Div:'" + viku + "',id:'" + 2 + "'}",
                url: "StudentClassTransfer.aspx/GetCategory1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        debugger;
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlFeeGroup1_" + count + "").append("<option value='" + (msg.d[i].GRNEW) + "'>" + (msg.d[i].GRNEW) + "</option>");
                           // $("ddlFeeGroup1_1").val(msg.d[0].GRNEW);
                        }
                    }
                    else {

                    }
                },
                error: function (msg) {
                    jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                    });
                }
            });
        }


        function fngetdataforEntry() {
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select Standard', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            document.body.style.cursor = "wait";
            $('#btnsubmit').attr('disabled', 'disabled');
            $('#wait').show();
            $.ajax
            ({
                type: "POST",
                url: "StudentClassTransfer.aspx/GetStudentDetails",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',IsUpdate: '" + $('input[name=radiobutton]:checked').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            debugger;
                            if (msg.d.length > 0) {
                                debugger;
                                $('#autocompleteTable').show();
                                deleteRow('autocompleteTable');
                                addTableRow('#autocompleteTable', msg);
                                $('#btnsubmit').prop('disabled', null);
                                $('#wait').hide();
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    $('#wait').hide();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg);
                    $('#btnsubmit').attr('disabled', null);
                    $('#autocompleteTable').hide();
                    $('#ddlbatch').focus();
                    $('#wait').hide();
                }
            });
        }
        function addTableRow(jQtable, msg) {
            debugger;
//            $('#btnaddmobile').css('display', 'inline');
//            $('#btnaddemail').css('display', 'inline');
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
                                tds += "<input type='hidden' id='hiddenCode_" + count + "' value='" + msg.d[z].StudentCode + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddenEmail_" + count + "' value='" + msg.d[z].FormNumber + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:12%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlCategory_" + count + "' onchange='GetGroups(this);' style='width:70%;' value=''>";
                                tds += "<option value='" + msg.d[z].strClass + "'>" + msg.d[z].strClass + "</option>";
                                tds += "</select>";
                                GetCategory(count, msg.d[z].strClass);
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlclass_" + count + "' onchange='GetGroups(this);' style='width:70%;' value='' disabled>";
                                tds += "<option value='" + $('#ddlclass1 option:selected').text() + "'>" + $('#ddlclass1 option:selected').text() + "</option>";
                                tds += "<option value='" + $('#ddlclass option:selected').val() + "'>" + $('#ddlclass option:selected').val() + "</option>";
                                tds += "</select>";
                                tds += "</td>";
                                break;
                            /*case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlFeeGroup1_" + count + "' onchange='GetGroups(this);' style='width:100%;' value=''>";
                              //  tds += "<option value='" + msg.d[z].FeeGroupName + "'>" + msg.d[z].FeeGroupName + "</option>";
                                tds += "</select>";
                                GetCategory1(count, msg.d[z].FeeGroupName);
                                tds += "</td>";
                                break;*/
                            case 5:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlviku_" + count + "' onchange='GetGroups(this);' style='width:40%;' value=''>";
                                tds += "<option value='N'>N</option>";
                                tds += "<option value='Y'>Y</option>";
                                tds += "</select>";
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



        function GetGroups(count) {
            debugger;
            var count1 = count.id;
            var viku = count1.split('_');
            if (count.value == "Y") {
                $("#ddlclass_" + viku[1] + "").prop('disabled', null);
            }
            else {
                $("#ddlclass_" + viku[1] + "").prop('disabled', 'disabled');
                var viku12 = $("#ddlCategory_" + viku[1] + "")[0].value;
                var viku1 = $("#ddlclass_" + viku[1] + "")[0].value;
                GetCategory3(viku[1], viku1, viku12);
               // GetCategory4(viku[1], viku1, viku12);
            }
        }

        function GetCategory3(count, viku1, viku) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch1 option:selected').text() + "',classname:'" + viku1 + "',Div:'" + viku + "',id:'" + 1 + "'}",
                url: "StudentClassTransfer.aspx/GetCategory",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "[]") {
                        debugger;
                        $("#ddlCategory_" + count + "").children('option').remove();
                        $("#ddlCategory_" + count + "").append("<option value='" + viku + "'>" + viku + "</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#ddlCategory_" + count + "").append("<option value='" + obj.division + "'>" + obj.division + "</option>");
                        });
                    }
                    else {

                    }
                },
                error: function (msg) {
                    jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                    });
                }
            });
        }

        function GetCategory4(count, viku1, viku) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch1 option:selected').text() + "',classname:'" + viku1 + "',Div:'" + viku + "',id:'" + 1 + "'}",
                url: "StudentClassTransfer.aspx/GetCategory12",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "[]") {
                        debugger;
                        $("#ddlFeeGroup1_" + count + "").children('option').remove();
                        //$("#ddlFeeGroup1_" + count + "").append("<option value='" + viku + "'>" + viku + "</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlFeeGroup1_" + count + "").append("<option value='" + (msg.d[i].GRNEW) + "'>" + (msg.d[i].GRNEW) + "</option>");
                            // $("ddlFeeGroup1_1").val(msg.d[0].GRNEW);
                        }
                    }
                    else {

                    }
                },
                error: function (msg) {
                    jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                    });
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
            debugger;
            try {
                debugger;
                var rows = $("#autocompleteTable tr:gt(0)");
                var table = document.getElementById('autocompleteTable');
                var count = table.rows.length;
                var counter = 1;
                rows.each(function (index) {
                    var phn = "", divi = "", std = "",  contact = "", email = "", standard = "", category = "", id = "", Eml = "1";
                    $(this).children("td").each(function () {
                        debugger;
                        var chkbox = this.childNodes[0].id;
                        if (null != chkbox && $("#" + chkbox + "").is(':checked')) {
                            var array = chkbox.split("_");
                            var phnid = "#hiddenCode_" + array[1];
                            var divid = "#ddlCategory_" + array[1];
                            var st = "#ddlclass_" + array[1];
                           // var gp = "#ddlFeeGroup1_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            var Devision = $(divid)[0].value;
                            var standard = $(st)[0].value;
                            //var feegroup = $(gp)[0].value;
                            phn = phoneno;
                            divi = Devision;
                            std = standard;
                            //group = feegroup;
                        }
                    });
                    if (phn != "" && divi != "" && std != "") {
                        $('#wait').show();
                        $.ajax({
                            type: "POST",
                            url: "StudentClassTransfer.aspx/InsertStudentTransferDetails",
                            data: "{Code:'" + phn + "',Form:'" + Eml + "',Div:'" + divi + "',Std:'" + std + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Divisions:'" + $('#ddldivision option:selected').text() + "',Nextsection:'" + $('#ddlbatch1 option:selected').text() + "',NextClass:'" + $('#ddlclass1 option:selected').text() + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                debugger;
                                counter++;
                                if (counter == count) {
                                    if (msg.d != "" && msg.d != "null") {
                                        if (msg.d == "100") {
                                            jAlert('Student successfully transfer to next standard', 'Information Message', function (r) {
                                                $('#btnsubmit').prop('disabled', true);
                                                $('#btndownload').prop('disabled', null);
                                                $('#Button1').prop('disabled', null);
                                                $('#wait').hide();
                                                window.location.reload();
                                            });
                                        }
                                        else if (msg.d == "-10") {
                                            jAlert('Admission Are Not Open For This Fee Group.', 'Information Message', function (r) {
                                                location.reload();
                                            });
                                        }
                                        else if (msg.d == "-2") {
                                            jAlert('Student already transfered to next standard', 'Information Message', function (r) {
                                                $('#wait').hide();
                                                window.location.reload();
                                            });
                                        }
                                        else if (msg.d == "a") {
                                            jAlert('Student not transfered to next standard becouse there is division not created', 'Information Message', function (r) {
                                                $('#wait').hide();
                                            });
                                        }
                                    }
                                }
                            },
                            error: function () {
                                jAlert('Loading Error', 'Error Message', function (r) {
                                    $('#wait').hide();
                                });
                            }
                        });
                    }

                });
            }
            catch (e) {
                alert(e);
            }
        }

        function GetCategory(count,viku) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch1 option:selected').text() + "',classname:'" + $('#ddlclass1 option:selected')[0].text + "',Div:'" + viku + "',id:'" + 1 + "'}",
                url: "StudentClassTransfer.aspx/GetCategory",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "[]") {
                        debugger;
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            //$("#ddlCategory_" + count + "").append("<option value='" + obj.Category + "'>" + obj.Category + "</option>");
                            $("#ddlCategory_" + count + "").append("<option value='" + obj.division + "'>" + obj.division + "</option>");
                        });
                    }
                    else {
                       
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                    });
                }
            });
        }

     



        function ClearForm() {
            $('#ddlclass').val("0");
            $('#ddlbatch').val("0");
            $('#ddldivision').val("0");
//            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $('#btnsubmit').prop('disabled', null);
            $('#btndownload').prop('disabled', true);
            $('#Button1').prop('disabled', true);
        }
        function fnListOfStudent() {
//            document.body.style.cursor = "wait";
            $('#btndownload').prop('disabled', 'disabled');
//            $('#Button1').prop('disabled', true);
            $.ajax
            ({
                type: "POST",
                url: "StudentClassTransfer.aspx/CreateStudentTransferListinHtml",
                data: "{}",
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='../Document/DownloadFileHandler.ashx?FileName=StudentClassTransfer.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Masters   >> Student's Promoted To Next AC Year</span>
        <div class="header" style="background-color: #LIGHTSEAGREEN; color: FloralWhite;">
        </div>
    <div class="header" style="background-color: #LIGHTSEAGREEN; color: FloralWhite;display:none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%; font-family:Book Antiqua" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 36%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" colspan="2" style="display:none">
                </td>
                <td class="Label" align="left" rowspan="2" style="display:none">
                    &nbsp;<span style="color:Red">*Note: First create the same section, standard & division master in next academic year. If Standard I, A, B division is there, in current year set Standard II A, B division then students can promote.</span></td>
           
           
                <td class="Label" align="right" style="width: 106px;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
             <tr>
                <td class="Label" align="right" style="width: 36%;">
                  To  Section &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlbatch1" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right">
                   To Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddlclass1" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>

                <td class="Label" align="left" style="display:none">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="6">
                    <input class="button" id="Button1" value="Get Student List" type="button"
                        onclick="fngetdataforEntry();" />
                    <input class="button" id="btnsubmit" disabled="disabled" value="Promote" type="button" onclick="addmobile('autocompleteTable',1);" />
                   <%-- <input class="button" id="btndownload" value="Display" type="button" disabled="disabled"
                        onclick="fnListOfStudent();" />--%>
                       <%-- <input class="button" id="Button1" value="DownLoad" type="button" disabled="disabled"
                        onclick="window.location='../Reports/Downloadfile.aspx/NormalExcelFile?Heading=StudentClassTransfer Register&Name=Student Transfer List'" />--%>
                       
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" align="center" class="data-table" style="width: 100%; font-family:Book Antiqua;
            display: none;">
            <tr align="center" style=" color:Blue;">
                <td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Student Code</b>
                </td>
                <td style="width: 20%;" align="left">
                    <b>Student Name</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Division</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;" align="left">
                    <b>Retained in same class</b>
                </td>
                
            </tr>
        </table>
    </div>
    
    <div align="center" id="wait" style="display: none;">
        <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>
