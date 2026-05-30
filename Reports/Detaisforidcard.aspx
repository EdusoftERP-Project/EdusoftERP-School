<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Detaisforidcard.aspx.cs" Inherits="Document_Detaisforidcard" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

        <script src="../Javascript/json2.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
        <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
        <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
        <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
        <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
        <style type="text/css">
            .fancybox-custom .fancybox-skin {
                -box-shadow: 0 0 50px #222;
            }
        </style>
        <style>
            /* Hide native radio */
            .inputRadio {
                display: none;
            }

            /* Hover: invert colors */
            a.toggle-btn:hover {
                background-color: white;
                color: black;
            }

            /* When checked, highlight background white and text black */
            .inputRadio:checked+span {
                background-color: white;
                color: black;
                border-radius: 3px;
                padding: 4px 12px;
            }

            /* Prevent span blocking clicks */
            a.toggle-btn>span {
                pointer-events: none;
            }

            .toggle-btn {
                display: inline-flex;
                align-items: center;
                justify-content: center;
                padding: 0px 0px;
                margin: 0 5px;
                font-size: 14px;
                font-weight: 600;
                border: 1px solid #ccc;
                border-radius: 8px;
                background: #f8f9fa;
                color: #333;
                text-decoration: none;
                transition: all 0.25s ease-in-out;
                cursor: pointer;
            }

            /* Hover effect */
            .toggle-btn:hover {
                background: #e9ecef;
                border-color: #999;
                text-decoration: none;
            }

            /* Active / selected state */
            .toggle-btn.active,
            .toggle-btn input:checked+span {
                background: #007bff;
                border-color: #007bff;
                color: #fff;
                box-shadow: 0 2px 6px rgba(0, 123, 255, 0.4);
            }

            /* Hide the actual radio */
            .toggle-btn input {
                display: none;
            }
        </style>

        <script language="javascript" type="text/javascript">
            $(document).ready(function () {
                var array;
                $('#wait').hide();
                $('#ddlbatch').focus();
                fngetbatchcode("4");
                $('#ddlbatch').bind('change', function () {

                    if ($(this).val() != "0") {
                        fngetStandard($('#ddlbatch option:selected').text());
                    }
                });
                $('#ddlclass').bind("change", function () {
                    if ($(this).val() != "0") {
                        fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    }
                });
                $('#txtstudent').bind('keyup', function (e) {
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        if ($('#ddlbatch option:selected').val() != "0") {
                            if ($('#txtstudent')[0].value.length >= 1) {
                                fngetStudentCode($('#txtstudent'));
                            }
                        }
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

            });
            function fngetStudentCodeOnEnter(control) {
                $.ajax({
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
                                    $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                    $('#txtbatchfor')[0].innerHTML = msg.d[0].BatchFor;
                                    //                                fnGetClass(msg.d[0].Class);
                                    //                                $('#txtdivision')[0].value=msg.d[0].Division;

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
                $.ajax({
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
                                    $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[5]));
                                    $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));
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
            function fngetdataforEntry() {
                debugger;
                $('#wait').show();
                $('#autocompleteTable').show();

                if ($('#ddlbatch option:selected').val() == "0") {
                    jAlert('Please select Section', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                        document.body.style.cursor = "default";
                    });
                    return;
                }
                deleteRow('autocompleteTable');
                document.body.style.cursor = "wait";
                //            $('#btnsubmit').attr('disabled', 'disabled');
                $.ajax
                    ({
                        type: "POST",
                        url: "Detaisforidcard.aspx/GetStudentDetailsBatchwise",
                        //data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                        data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',StudentCode:'" + $('#txtstudent')[0].value + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg != "null" && msg != null) {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d.length > 0) {
                                        debugger;
                                        if ($('input[name=Chkfm]:checked').val() == 5) {
                                            $('#autocompleteTable').hide();
                                            $('#autocompleteTable1').show();
                                            addTableRow1('#autocompleteTable1', msg);
                                            $('#wait').hide();
                                        }
                                        else {
                                            $('#autocompleteTable1').hide();
                                            $('#autocompleteTable').show();
                                            addTableRow('#autocompleteTable', msg);
                                            $('#wait').hide();
                                        }

                                        $('#btndownload').attr('disabled', null);
                                        $('#btnbtndownload').attr('disabled', null);
                                        $('#btndownload').focus()
                                        document.body.style.cursor = "default";
                                        $('#wait').hide();
                                    }
                                    else {
                                        $('#wait').hide();
                                        jAlert('Record is not there.', 'Information Message', function (r) {
                                            $('#ddlbatch').focus();
                                            document.body.style.cursor = "default";

                                        });
                                    }
                                }
                            }
                        },
                        error: function (msg) {
                            $('#wait').hide();
                            alert(msg);
                            document.body.style.cursor = "default";
                            $('#btnsubmit').attr('disabled', null);
                            $('#autocompleteTable').hide();
                            $('#ddlbatch').focus();

                        }
                    });
            }


            function addTableRow(jQtable, msg) {
                $('#btnaddmobile').css('display', 'inline');
                $('#btnaddemail').css('display', 'inline');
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
                                    tds += "<input type='checkbox'  class='checkbox1' style='/*display:none;*/' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                    tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                    tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                    tds += "</td>";
                                    tds += "<td style='width:4%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:20%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:4%;'align='center' >";
                                    tds += msg.d[z].Stdand;
                                    tds += "</td>";
                                    break;

                                case 3:
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += msg.d[z].Division;
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                    break;

                                case 5:
                                    tds += "<td style='width:8%;'align='center'>";
                                    tds += msg.d[z].StudentCode;
                                    tds += "</td>";
                                    break;

                                //case 6:
                                //    tds += "<td style='width:8%;' >";
                                //    tds += msg.d[z].AadharNo;
                                //    tds += "</td>";
                                //    break;
                                case 7:
                                    tds += "<td style='width:10%;'align='center' >";
                                    tds += msg.d[z].BloodGroup;
                                    tds += "</td>";
                                    tds += "<td style='width:10%;'align='center' >";
                                    tds += msg.d[z].Handicap_Des;
                                    tds += "</td>";
                                    break;


                                case 8:
                                    tds += "<td style='width:8%;'align='center'>";
                                    tds += msg.d[z].ContactNo;
                                    tds += "</td>";
                                    tds += "<td style='width:8%;'align='center'>";
                                    tds += msg.d[z].ContactNo1;
                                    tds += "</td>";
                                    tds += "<td style='width:8%;'align='center'>";
                                    tds += msg.d[z].ContactNo2;
                                    tds += "</td>";
                                    break;
                                case 9:
                                    tds += "<td style='width:8%;' >";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                case 10:
                                    tds += "<td style='width:15%;'align='left' >";
                                    tds += msg.d[z]._StuAddress;
                                    tds += "</td>";
                                    break;
                                case 11:
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += "<img style=' width:100px; height:100px;'  src='" + msg.d[z].Imagepath + "' />";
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

            function ShowmodaldialogueBox() {
                debugger;
                $('#wait').show();
                $.ajax({
                    type: "POST",
                    url: "Detaisforidcard.aspx/ViewFile",

                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function () {

                        window.open('../reportfiles/Detaisforidcard.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                        $('#wait').hide();
                    },
                    error: function () {
                        // alert(msg.d);
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#wait').hide();
                    }
                });
            }


            function fngetdataexcel() {
                $('#wait').show();
                debugger;
                //            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                window.location = 'Detaisforidcard.aspx?Heading=Details for Id Card&Name=Detailsforidcards';
                $('#wait').hide();
                //            }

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
            function fnBatchDisplay() {

                var $tableClone = $('#autocompleteTable').clone();
                if ($tableClone.find('input[type="checkbox"].checkbox1:checked').length != 0) {
                    $tableClone.find('tr').each(function (index) {
                        if (index === 0) return;
                        var $checkbox = $(this).find('input[type="checkbox"].checkbox1'); if (!$checkbox.is(':checked')) { $(this).remove(); }
                    }); var srNo = 1; $tableClone.find('tr').each(function (index) { if (index > 0) { $(this).find('td:nth-child(2)').text(srNo++); } });
                }
                $tableClone.find('tr').each(function () { $(this).find('td:first-child, th:first-child').remove(); });
                $.ajax({
                    type: "POST",
                    url: "Detaisforidcard.aspx/createhtml",
                    data: JSON.stringify({ dtsb: $tableClone.html(), FileName: 'Detaisforidcard', HearderName: 'Details for ID Card' }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function () {
                        window.open('../reports/ReportViewer.aspx?FileName=Detaisforidcard.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    },
                    error: function (xhr, status, error) {
                        console.error("Error:", error);
                        console.log("Response:", xhr.responseText);
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#btnsubmit').attr('disabled', 'disabled');
                    }
                });
            }

            function getSessionValues(callback) {
                $.ajax({
                    type: "POST",
                    url: "Detaisforidcard.aspx/GetSessionValues",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        callback(response.d);
                    }
                });
            }

            function fnBatchExcel() {
                getSessionValues(function (sessionData) {
                    var section = sessionData.SectionText || "";
                    var standard = sessionData.ClassID || "";
                    var division = sessionData.DivisionText || "";
                    var studentCode = sessionData.StudentCode || "";
                    var fileName = 'Detailsforidcards';
                    var isStudentCodeWise = !isNullOrEmpty(studentCode) && studentCode.toUpperCase() !== "YYY";
                    var isAllSection = isNullOrEmpty(section) || section.toUpperCase() === "YYY";
                    if (isAllSection) {
                        fileName = "ALL_SECTIONS";
                    } else {
                        fileName = section.toUpperCase().replace(/ /g, "_");
                    }
                    if (!isAllSection) {
                        var standardNotSelected = isNullOrEmpty(standard) || standard === "0" || standard.toUpperCase() === "SELECT";
                        if (standardNotSelected) {
                            fileName += "_ALL_STANDARDS";
                        } else {
                            fileName += "_" + standard.toUpperCase().replace(/ /g, "_");
                        }
                    }

                    if (!isNullOrEmpty(division) && division.toUpperCase() !== "SELECT") {
                        fileName += "_" + division.toUpperCase().replace(/ /g, "_");
                    }

                    if (isStudentCodeWise) {
                        fileName += "_" + studentCode.toUpperCase().replace(/ /g, "_");
                    }

                    var $tableClone = $('#autocompleteTable').clone();

                    if ($tableClone.find('input[type="checkbox"].checkbox1:checked').length != 0) {
                        $tableClone.find('tr').each(function (index) {
                            if (index === 0) return;
                            var $checkbox = $(this).find('input[type="checkbox"].checkbox1');
                            if (!$checkbox.is(':checked')) {
                                $(this).remove();
                            }
                        });
                        var srNo = 1;
                        $tableClone.find('tr').each(function (index) {
                            if (index > 0) {
                                $(this).find('td:nth-child(2)').text(srNo++);
                            }
                        });
                    }

                    $tableClone.find('tr').each(function () {
                        $(this).find('td:first-child, th:first-child').remove();
                        $(this).find('td:last-child, th:last-child').remove();
                    });

                    $.ajax({
                        type: "POST",
                        url: "Detaisforidcard.aspx/createExcel",
                        data: JSON.stringify({ dtsb: $tableClone.html(), FileName: fileName, HearderName: 'Details for ID Card' }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function () {
                            window.open('../reportfiles/' + fileName + '.xls', '_blank');
                        }
                    });
                });
            }

            function isNullOrEmpty(str) {
                return !str || str.trim() === "";
            }

        </script>

        <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
            href="../SMS/Single_SMS.aspx"></a>
        <a id="myfancymail" style="display: none;" href="../SMS/Single_MAIL.aspx">
        </a>
        <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
        <input type="hidden" id="hdnSection" value="<%=Session[" SectionText"] ?? "" %>" />
        <input type="hidden" id="hdnClassID" value="<%=Session[" ClassID"] ?? "" %>" />
        <input type="hidden" id="hdnDivision" value="<%=Session[" DivisionText"] ?? "" %>" />
        <input type="hidden" id="hdnStudentCode" value="<%=Session[" StudentCode"] ?? "" %>" />
        <div class="header"
            style="display: none;background-color: #060613; color: FloralWhite; font-family:Book Antiqua">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" style="display: none;" />&nbsp;&nbsp;
        </div>

        <div class="header"
            style="display: flex; justify-content: center; align-items: center; background: #3b3c3c14 !important; width: 100%; box-sizing: border-box; padding: 0;">
            <div class="btn-group btn-group-toggle" data-toggle="buttons">
                <a href="../Reports/Detaisforidcard.aspx" class="toggle-btn"
                    onclick="window.open('../Reports/Detaisforidcard.aspx', '_self'); return false;">
                    <input type="radio" name="Chknewupdate" value="2" id="rbtIdDetail" class="inputRadio" checked />
                    <span>ID DETAIL</span>
                </a>
                <a href="../Reports/photodol.aspx" class="toggle-btn" style="padding:3px;"
                    onclick="window.open('../Reports/photodol.aspx', '_self'); return false;">
                    <input type="radio" name="Chknewupdate" value="1" id="rbtZip" class="inputRadio" />
                    <span>&nbsp;&nbsp;&nbsp;ZIP&nbsp;&nbsp;&nbsp;</span>
                </a>
            </div>
        </div>


        <div class="form">
            <table class="data-table" style="width: 100%; font-family:Book Antiqua" id="table2">
                <tr>
                    <td class="Label" align="right" style="width: 34%;">
                        Section &nbsp;&nbsp;
                    </td>
                    <td style="width: 184px">
                        <select id="ddlbatch" style="width: 150px;">
                            <option value="0">Select</option>
                        </select>
                    </td>

                    <td class="Label" align="left">
                        Standard&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left" style="width: 45%">
                        <select id="ddlclass" style="width: 150px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <td class="Label" id="txtbatchfor" style=" display:none;" align="left" colspan="2">
                    </td>
                </tr>

                <tr>
                    <td class="Label" align="right">
                        Division&nbsp;&nbsp;
                    </td>
                    <td class="Label" align="left">
                        <select id="ddldivision" style="width: 150px;">
                            <option value="0">Select</option>
                        </select>
                    </td>
                    <td class="Label" align="left">
                        Student Code&nbsp;&nbsp;
                    </td>
                    <td class="Label" style="width: 35%;">
                        <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                            class="form-control input-sm" value="YYY" style="width:150px" />
                    </td>
                </tr>

                <tr>
                    <td align="center" colspan="6">
                        <input class="button" id="btnsubmit" value="Submit" type="button"
                            onclick="fngetdataforEntry();" />

                        <input class="button" id="btndownload" value="Display" type="button" disabled="disabled"
                            onclick="fnBatchDisplay();" />
                        <input class="button" id="btnbtndownload" value="Excel" type="button" disabled="disabled"
                            onclick="fnBatchExcel();" />

                        <input class="button btn-danger" id="btnclear" value="Clear" type="button"
                            onclick="location.reload();" />
                        <input class="button" id="btnexit" value="Exit" type="button"
                            onclick="window.location='../Home/HomPg.aspx'" />
                    </td>
                </tr>
            </table>

            <table id="autocompleteTable" align="center" class="data-table" style="width: 100%; font-family:Book Antiqua;
            display: none;">
                <tr align="center">
                    <td style="width: 5%;">
                        <input id="chkselectall" type="checkbox" />
                    </td>
                    <td style="width: 4%;color:#2A11CB ;">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 20%;color:#2A11CB ;" align="left">
                        <b>Student Name</b>
                    </td>
                    <td style="width: 4%;color:#2A11CB ;" align="left">
                        <b>Standard</b>
                    </td>
                    <td style="width: 5%;color:#2A11CB ;" align="left">
                        <b>Division</b>
                    </td>
                    <td style="width: 5%;color:#2A11CB ;" align="left">
                        <b>Roll No</b>
                    </td>
                    <td style="width: 8%;color:#2A11CB ;" align="left">
                        <b>Student Code</b>
                    </td>
                    <%--<td style="width: 8%;color:#2A11CB ;" align="left">
                        <b>Aadhar No</b>
                        </td>--%>
                        <td style="width: 10%;color:#2A11CB ;" align="left">
                            <b>Blood Group</b>
                        </td>
                        <td style="width: 10%;color:#2A11CB ;" align="left">
                            <b>House</b>
                        </td>


                        <td style="width: 8%;color:#2A11CB ;">
                            <b>F-Contact</b>
                        </td>
                        <td style="width: 8%;color:#2A11CB ;">
                            <b>M-Contact</b>
                        </td>
                        <td style="width: 8%;color:#2A11CB ;">
                            <b>S-Contact</b>
                        </td>
                        <td style="width: 8%;color:#2A11CB ;" align="left">
                            <b>DOB</b>
                        </td>

                        <td style="width: 15%;color:#2A11CB ;" align="left">
                            <b>Address</b>
                        </td>
                        <td style="width: 10%;color:#2A11CB ;" align="left">
                            <b>Photo</b>
                        </td>


                </tr>
            </table>

            <div align="center" id="wait" style="display: none;">
                <div id="ChaleKy"
                    style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
                    <img src="../img/loader.gif" style="width: 80px; height: 80px;">
                </div>
            </div>

    </asp:Content>