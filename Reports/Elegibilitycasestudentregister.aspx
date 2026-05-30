<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Elegibilitycasestudentregister.aspx.cs" Inherits="Reports_Elegibilitycasestudentregister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript">
        $(document).ready(function() {


            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function() {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });

            jQuery('.back-to-top').click(function(event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });


            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function() {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function(event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });


            $('#chkselectall').bind('change', function(e) {

                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }


            });

            $("#txtbatchcode").focus();
            //fngetBatchCode($('#txtbatchcode'));
            $('#txtbatchcode').bind('keyup', function(e) {
                if ($('#txtbatchcode')[0].value != "") {
                    if ($('#txtbatchcode')[0].value.length >= 1) {
                        fngetBatchCodeOnKeyPress($('#txtbatchcode'));
                    }
                }
            });

            $('#txtbatchcode').bind('keydown', function(e) {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbatchcode')[0].value == "") {
                        jAlert('Please enter value', 'Warning Message', function(r) {
                            $('#txtbatchcode').focus();
                        });
                        return;
                    }
                    else {
                        if ($('#txtbatchcode')[0].value.length < 5) {
                            fngetdataOnBatchCodeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });

        });
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCode",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete({ source: msg.d });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
        function ClearForm() {
            $('#txtbatchcode')[0].value = "YYY";
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate')[0].value = fngetTodaysDate();
            $('#txtenddate')[0].value = fngetTodaysDate();
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "Elegibilitycasestudentregister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../reports/ReportViewer.aspx?FileName=ElegibilitystudentRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function() {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdata() {
            if ($('#txtbatchcode')[0].value == "") {
                jAlert('Please enter batch code.', 'Information Message', function(r) {
                    $('#txtbatchcode').focus();
                });
                return;
            }
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#txtbatchcode')[0].value + "',IsFilled:" + $('input[name=fillednotfilled]:checked').val() + ",IsGiven:" + $('input[name=givennotgiven]:checked').val() + "}",
                url: "Elegibilitycasestudentregister.aspx/GetElegibilitytudentDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {
                                deleteRow('autocompleteTable');
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchcode').focus();
                                });
                            }
                        }
                        else {
                            deleteRow('autocompleteTable');
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtbatchcode').focus();
                            });
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    deleteRow('autocompleteTable');
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        //get data on enter batch code

        function fngetdataOnBatchCodeEnter() {
            if ($('#txtbatchcode')[0].value == "") {
                jAlert('Please enter batch code.', 'Information Message', function(r) {
                    $('#txtbatchcode').focus();
                });
                return;
            }
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#txtbatchcode')[0].value + "',IsFilled:" + $('input[name=fillednotfilled]:checked').val() + ",IsGiven:" + $('input[name=givennotgiven]:checked').val() + "}",
                url: "Elegibilitycasestudentregister.aspx/GetPrivatestudentDetailsOnBatchcodeEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                deleteRow('autocompleteTable');
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbatchcode').focus();
                                });
                            }
                        }
                        else {

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            deleteRow('autocompleteTable');
                            jAlert('Record not found.', 'Information Message', function(r) {
                                $('#txtbatchcode').focus();
                            });
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    deleteRow('autocompleteTable');
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
                    var $table = $(this);
                    // Number of td's in the last table row         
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
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].FilledDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].EnrollNo;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].GivenDate;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Remarks;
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
        function fnClickFilled(control) {
            if (control.value == "1") {
                $('#chkfilled').attr('checked', 'checked');
                $('#chknotfilled').prop('checked', null);
            } else {

                $('#chknotfilled').attr('checked', 'checked');
                $('#chkfilled').prop('checked', null);
            }
        }
        function fnClickGiven(control) {
            if (control.value == "1") {
                $('#chkgiven').attr('checked', 'checked');
                $('#chknotgiven').prop('checked', null);
            } else {
                $('#chknotgiven').attr('checked', 'checked');
                $('#chkgiven').prop('checked', null);
            }
        }

        function addmobile(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var phn = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var phnid = "#hiddenphn_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0" || phoneno != "" || phoneno != null || phoneno != '')
                                    phn = phn + "," + phoneno;
                            }

                        }
                    }

                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function(r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "Elegibilitycasestudentregister.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function(r) {
                                });
                            else
                                window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function() {
                            jAlert('Loading Error', 'Error Message', function(r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
        function addemail(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var email = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var eid = "#hiddeemail_" + array[1];
                            var eno = $(eid)[0].value;
                            if (eno.length > 5) {
                                if (email == "")
                                    email = eno;
                                else {

                                    email = email + "," + eno;
                                }

                            }
                        }
                    }

                }
                email = LTrim(RTrim(email));
                //  if (email != "" || email != "0")
                if (email == "" || email == "0") {
                    jAlert('NO VALID EMAIL FOUND !!', 'ERROR MESSAGE', function(r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "Elegibilitycasestudentregister.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function(r) {
                                });
                            }
                            else
                                window.open("../EMAIL/Send_MAIL.aspx");

                        },
                        error: function() {
                            jAlert('Loading Error', 'Error Message', function(r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }


            } catch (e) {
                alert(e);
            }
        }         		    
    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
            <li class="first"><a href="#" style="z-index: 9;"><span></span>REPORT</a></li>
            <li><a href="#" style="z-index: 8;">ELIGIBILITY CASES STUDENT REGISTER</a></li>
            <li><a href="#" style="z-index: 7;">*</a></li>
        </ul>
    </div>
    <div class="LeftColumn">
    </div>
    <a href="#" class="goto-to-bottom">Goto to Bottom</a>
    <div class="RightColumn">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    For Batch&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Submission of Eligibility Form&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="checkbox" id="chknotfilled" name="fillednotfilled" value="0" checked="checked"
                        onclick="fnClickFilled(this);" />&nbsp;&nbsp;Not Filled&nbsp;&nbsp;<input type="checkbox"
                            id="chkfilled" name="fillednotfilled" value="1" onclick="fnClickFilled(this);" />&nbsp;&nbsp;Filled
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Elegibility Certificate&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="checkbox" id="chknotgiven" name="givennotgiven" value="0" checked="checked"
                        onclick="fnClickGiven(this);" />&nbsp;&nbsp;Not Given&nbsp;&nbsp;<input type="checkbox"
                            id="chkgiven" name="givennotgiven" value="1" onclick="fnClickGiven(this);" />&nbsp;&nbsp;Given
                </td>
                <td>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="4" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="window.location='Downloadfile.aspx?Heading=Pending Exam Fee Register'"
                        disabled="disabled" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='Reportmenu.aspx'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr align="center">
                <td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Batch Code
                </td>
                <td style="width: 20%;">
                    Name
                </td>
                <td style="width: 5%;">
                    RN
                </td>
                <td style="width: 10%;">
                    Contact
                </td>
                <td style="width: 10%;">
                    Filled Date
                </td>
                <td style="width: 10%;">
                    Certificate No
                </td>
                <td style="width: 10%;">
                    Given Date
                </td>
                <td style="width: 20%;">
                    Remarks
                </td>
            </tr>
        </table>
        <div id="test">
        </div>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
    <a href="#" class="back-to-top">Back to Top</a>
</asp:Content>
