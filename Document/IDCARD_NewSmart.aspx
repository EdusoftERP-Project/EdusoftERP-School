<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="IDCARD_NewSmart.aspx.cs" Inherits="IDCard_IDCARD_NewSmart" %>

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
    <script type="text/javascript">

        $(document).ready(function () {

            $('#txtbatchcode').focus();

            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            fngetbatchcode(1);
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    //                    fnGetBookType();
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });

            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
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
            check();
        });

        function check() {
            debugger;
            $.ajax({
                type: "POST",
                url: "IDCARD_New.aspx/checktype",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "") {
                        jAlert('Please be carefull while selecting the ID CARD Type', 'Alert Meesage');

                    }
                    else if (msg.d == "21") {
                        $('#rbtcardnewsmart').attr('disabled', 'disabled');
                        $('#rbtcardnew').attr('disabled', false);
                    }
                    else if (msg.d == "22") {
                        $('#rbtcardnew').attr('disabled', 'disabled');
                        $('#rbtcardnewsmart').attr('disabled', false);
                        
                    }
                },
                error: function (msg) { }

            });
        }
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnterWithClass",
                data: "{BatchCode:'" + $(control)[0].value + "',Class:'11,12,13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#hiddenbatchid')[0].value = loc_array[2];
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#tdbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                            $('#tdclassdivision')[0].innerHTML = LTrim((RTrim(loc_array[3])) + "/" + LTrim(RTrim(loc_array[4])));
                            $('#txtstudent').focus();
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });

        }

        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/GetstudentCodeByClass",
                data: "{surname:'" + $(control)[0].value + "',Class:'11,12,13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#ddlbatch').append('<option>' + LTrim(RTrim(loc_array[4])) + '</option>');
                            $('#hiddenbatchid')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#tdbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));
                            $('#tdclassdivision')[0].innerHTML = LTrim((RTrim(loc_array[7])) + "/" + LTrim(RTrim(loc_array[8])));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });

        }

        function fngetStudentCodeOnEnter(control) {
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:'11,12,13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
                                $('#txtbatchcode')[0].value = msg.d[0].BatchCode;
                                $('#hiddenbatchid')[0].value = msg.d[0].BatchID;
                                $('#tdbatchfor')[0].innerHTML = msg.d[0].BatchFor;
                                $('#tdclassdivision')[0].innerHTML = msg.d[0].Class + "/" + msg.d[0].Division;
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

        function fnInsert() {
            debugger;
            if ($('input[name=radiobutton]:checked').val() == "1") {
                fnGreesheet()
            }
            else if ($('input[name=radiobutton]:checked').val() == "2") {
                fnPendingStudent();
            }
            else {
                //fnDuplicateStudent();
                fnStudentWise();
            }
        }

        function fnGreesheet() {
            debugger;
            // $('#wait').show();
            //            if ($('#txtbatchcode')[0].value.toUpperCase() == "YYY" || $('#txtbatchcode')[0].value.toUpperCase() == "") {
            //                $('#wait').hide();
            //                jAlert('Please enter batch', 'Message', function(r) {
            //                    $('#txtbatchcode').focus();
            //                });
            //                return;
            //            }

            if ($('input[type=checkbox]:checked').length == 0) {
                $('#wait').hide();
                jAlert('Please select student type', 'Message', function (r) {
                    $('#chkold').focus();
                });
                return;
            }

            //            var batchid = "";
            //            if ($('#ddlbatch')[0].value.toUpperCase() == "YYY") {
            //                batchid = 0;
            //            }
            //            else {
            //                batchid = $('#hiddenbatchid')[0].value;
            //            }

            $.ajax({
                type: "POST",
                data: "{BatchId:'" + $('#ddlbatch option:selected').text() + "',ClassId:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',Studentcode:'" + $('#txtstudent')[0].value + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',StudentCheck:'" + $('input[name=chkStu]:checked').val() + "'}",
                url: "IDCARD_NewSmart.aspx/GetIDCardDate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            $('#IdCard').show();
                            deleteRow('IdCard');
                            addTableRow('#IdCard', msg);
                            $('#wait').hide();
                            $('#tddwonload').show();
                            $('#btndownload').prop('disabled', null);
                            $('#btnview').prop('disabled', null);
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Information Message', function (r) {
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
                    $('#wait').hide();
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

        function fnPendingStudent() {
            //  $('#wait').show();
            //            if ($('#txtbatchcode')[0].value.toUpperCase() == "YYY" || $('#txtbatchcode')[0].value.toUpperCase() == "") {
            //                $('#wait').hide();
            //                jAlert('Please enter batch', 'Message', function(r) {
            //                    $('#txtbatchcode').focus();
            //                });
            //                return;
            //            }

            var batchid = "";
            if ($('#ddlbatch option:selected').text().toUpperCase() == "SELECT") {
                batchid = 0;
            }
            else {
                batchid = $('#ddlbatch option:selected').text();
            }

            $.ajax({
                type: "POST",
                data: "{BatchId:'" + batchid + "',Studentcode:'" + $('#txtstudent')[0].value + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',StudentCheck:'" + $('input[name=chkStu]:checked').val() + "',Class_Name:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "IDCARD_NewSmart.aspx/GetPendingIDCardDate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            $('#IdCard').show();
                            $('#wait').hide();
                            deleteRow('IdCard');
                            addTableRow('#IdCard', msg);
                            $('#wait').hide();
                            $('#tddwonload').show();
                            $('#btndownload').prop('disabled', null);
                            $('#btnview').prop('disabled', null);
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Information Message', function (r) {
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
                    $('#wait').hide();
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

        function fnDuplicateStudent() {
            //   $('#wait').show();
            if ($('#txtbatchcode')[0].value.toUpperCase() == "YYY") {
                $('#wait').hide();
                jAlert('Please enter Section code', 'Message', function (r) {
                    $('#txtbatchcode').focus();
                });
                return;
            }

            var batchid = "";
            if ($('#txtbatchcode')[0].value.toUpperCase() == "YYY") {
                batchid = 0;
            }
            else {
                batchid = $('#hiddenbatchid')[0].value;
            }

            $.ajax({
                type: "POST",
                data: "{BatchId:'" + batchid + "',Studentcode:'" + $('#txtstudent')[0].value + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',StudentCheck:'" + $('input[name=chkStu]:checked').val() + "'}",
                url: "IDCARD_NewSmart.aspx/GetDuplicateIDCardDate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            $('#IdCard').show();
                            deleteRow('IdCard');
                            addTableRow('#IdCard', msg);
                            $('#wait').hide();
                            $('#tddwonload').show();
                            $('#btndownload').prop('disabled', null);
                            $('#btnview').prop('disabled', null);
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Information Message', function (r) {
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
                    $('#wait').hide();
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

        function fnStudentWise() {
            debugger;
            if ($('#txtstudent')[0].value == "") {
                jAlert('Please enter Student code', 'Message', function (r) {
                    $('#txtstudent').focus();
                });
                return;
            }
            debugger;
            var cnt = $('input[class=checkbox1]:checked').length;
            for (var i = 0; i < cnt; i++) {
                var m = $('input[class=checkbox1]:checked');
            }
            debugger;
            $.ajax({
                type: "POST",
                data: "{studentID:'" + $('#txtstudent')[0].value + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + "}",
                url: "IDCARD_NewSmart.aspx/GetIDCardStudentWise",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            if (msg.d[0].Status == "2") {
                                jAlert('Print is not done for first time.', 'Information Message', function (r) {
                                });
                            }
                            else {
                                $('#IdCard').show();
                                $('#wait').hide();
                                addTableRow('#IdCard', msg);
                                $('#tddwonload').show();
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);
                            }
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Information Message', function (r) {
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
                    $('#wait').hide();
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
                                tds += "<td align='center'>";
                                tds += "<input type='hidden' id='hidden_" + count + "' value='" + msg.d[z].StudentCode + "'>"
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td align='left' >";
                                tds += "<input type='hidden' id='hiddenbatch' class='hiddenbatch' name=" + msg.d[z].Semster + "/>";
                                tds += msg.d[z].Semster;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5px height:5px;' align='center'>";
                                if (msg.d[z].ID == "1") {
                                    tds += "<img style='width:5px height:5px;' src='../images/IDCard3.png' />";
                                }
                                else {
                                    tds += "<img style='width:5px height:5px;' src='../images/IDCard4.png' />";
                                }

                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td align='left' >";
                                if (msg.d[z].Date != "") {
                                    tds += msg.d[z].Date;
                                }
                                else {
                                    tds += "-";
                                }
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;' align='left' >";
                                if (msg.d[z].MaxMarks != "") {
                                    tds += msg.d[z].MaxMarks;
                                }
                                else {
                                    tds += "-";
                                }

                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td align='center'>";
                                if (msg.d[z].Status == "1" && msg.d[z].ID == 1)
                                    tds += "<input type='checkbox' onclick='fncheckboxchange(this);'  class='checkbox1' name=" + msg.d[z].StudentCode + " id='chk_f_" + count + "' value='' checked/> ";
                                else
                                    tds += "<input type='checkbox' onclick='fncheckboxchange(this);' class='checkbox1' name=" + msg.d[z].StudentCode + " id='chk_f_" + count + "' value='' /> ";
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td align='center'>";
                                if (msg.d[z].Status == "1" && msg.d[z].status1 == "1" && msg.d[z].ID == 1)
                                    tds += "<input type='checkbox' onclick='fncheckboxchange(this);' class='checkbox2' name=" + msg.d[z].StudentCode + " id='chk_d_" + count + "' value='' checked/> ";
                                else
                                    tds += "<input type='checkbox' onclick='fncheckboxchange(this);' class='checkbox2' name=" + msg.d[z].StudentCode + " id='chk_d_" + count + "' value='' /> ";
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
            $('#IdCard input:checkbox').each(function (index) {
                var textbox = $(this)[0];
                fnkeydown(textbox);
            });
        }

        function fnkeydown(control) {

            var cnt_chk = $("input:checkbox[class=checkbox2]:checked").length;
            var cnt_unchk = $("input:checkbox[class=checkbox2]:not(':checked')").length;
            var cnt_total = $("input:checkbox[class=checkbox2]").length;

            $('#lblprinted')[0].innerHTML = cnt_chk;
            $('#lblnotprinted')[0].innerHTML = cnt_unchk;
            $('#lbltotalprinted')[0].innerHTML = cnt_total;

        }

        function fncheckboxchange(control) {

        }
        function OnRadioClick(ratio) {
            ClearForm();
            //fnClearSession();
            if (ratio.value == "1") {
                debugger;
                $('#rbtnew').prop('checked', true);
                $('#rbtduplicate').prop('checked', false);
                $('#btnview').css('display', 'inline');
                $('#btndownload').css('display', 'inline');
                $('#btnprint').css('display', 'inline');
                $('#btndownloadpending').css('display', 'none');
                $('#btnduplicatedownload').css('display', 'none');
                $('#trbatch').show(); $('#trstudentcode').show(); $('#trdateofadmission').show(); $('#trPrintedIDCard').show();
                $('#trNotPrintedIDCard').show(); $('#trTotalIDCard').show();
                $('#trstudent').show();
                $('#tdstudent').show();
                $('#trclass').show();
                $('#trdivision').show();
                $('#tdstudent').show();
                $('#txtstudent')[0].value = "YYY";
                $('#ddlbatch').focus();
            }
            else if (ratio.value == "2") {
                $('#rbtpending').prop('checked', true);
                $('#rbtnew').prop('checked', false);
                $('#btnview').css('display', 'inline');
                $('#btndownload').css('display', 'inline');
                //                $('#btndownload').css('display', 'none');
                $('#btndownload1').css('display', 'none');
                $('#btnprint').css('display', 'inline');
                $('#btndownloadpending').css('display', 'inline');
                $('#btnduplicatedownload').css('display', 'none');
                $('#trbatch').show(); $('#trstudentcode').show(); $('#trdateofadmission').show(); $('#trPrintedIDCard').show();
                $('#trNotPrintedIDCard').show(); $('#trTotalIDCard').show();
                $('#trstudent').show();
                $('#tdstudent').show();
                $('#trclass').show();
                $('#trdivision').show();
                $('#tdstudent').show();
                $('#txtstudent')[0].value = "YYY";
                $('#txtbatchcode').focus();
            }
            else {
                $('#rbtduplicate').prop('checked', true);
                $('#rbtnew').prop('checked', false);
                $('#btnview').css('display', 'none');
                $('#btndownload').css('display', 'none');
                $('#btndownload1').css('display', 'none');
                $('#btnprint').css('display', 'none');
                $('#btndownloadpending').css('display', 'none');
                $('#btnduplicatedownload').css('display', 'inline');
                $('#trbatch').hide(); $('#trstudentcode').show(); $('#trdateofadmission').hide(); $('#trPrintedIDCard').hide();
                $('#trNotPrintedIDCard').hide(); $('#trTotalIDCard').hide();
                $('#trstudent').hide(); $('#trclass').hide();
                $('#trdivision').hide();
                $('#tdstudent').hide();
                $('#txtstudent')[0].value = "";
                $('#txtstudent').focus();
            }
            $('#chkold').prop('checked', false);
            $('#chknew').prop('checked', false);
            $('#chkboth').prop('checked', true);
        }

        function CheckboxClick(ratio) {
            if (ratio.value == "1") {
                $('#chkold').prop('checked', true);
                $('#chknew').prop('checked', false);
                $('#chkboth').prop('checked', false);
            }
            else if (ratio.value == "2") {
                $('#chkold').prop('checked', false);
                $('#chknew').prop('checked', true);
                $('#chkboth').prop('checked', false);
            }
            else {
                $('#chkold').prop('checked', false);
                $('#chknew').prop('checked', false);
                $('#chkboth').prop('checked', true);
            }
        }

        function ClearForm() {
            fnClearSession();
            deleteRow('IdCard');
            $('#ddlbatch').find('option:not(:first)').remove();
            fngetbatchcode(1);
            $('#ddlclass').find('option:not(:first)').remove();
            $('#ddldivision').find('option:not(:first)').remove();
            //$('#ddlbatch ')[0].value = "YYY";
            $('#tdbatchfor')[0].innerHTML = "";
            $('#tdclassdivision')[0].innerHTML = "";
            $('#txtstudent')[0].value = "YYY";
            $('#txtname')[0].innerHTML = "";
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#chkold').prop('checked', false);
            $('#chknew').prop('checked', false);
            $('#chkboth').prop('checked', false);
            $('#lblprinted')[0].innerHTML = "";
            $('#lblnotprinted')[0].innerHTML = "";
            $('#lbltotalprinted')[0].innerHTML = "";
            $('#chkboth').attr('checked', 'checked');
            $('#txtbatchcode').focus();
        }

        function fnClearSession() {
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/ClearSession",
                contentType: "application/json;charset=utf-8",
                dataType: "",
                success: function () {
                },
                error: function () {
                    alert('Error while downloading file.');

                }
            });

        }

        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowcount = table.rows.length;

                for (var i = 1; i < rowcount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowcount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }

        function ShowmodaldialogueBox() {
            debugger;
            //            $('#wait').show();
            var batch = "";

            if ($("#ddlbatch option:selected").val().toLowerCase() == "select" || $("#ddlbatch option:selected").val().toLowerCase().toLowerCase() == "yyy")
                batch = "1";
            else
                batch = "2";

            $.ajax({
                type: "POST",
                data: "{batch:'" + batch + "'}",
                url: "IDCARD_NewSmart.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    //                    window.open('../reports/ReportViewer.aspx?FileName=EnrollmentFeeReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    window.open('../reports/ReportViewer.aspx?FileName=ID_Card_Report.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                    mas = 2;
                    getExcelFile(0);
                    $('#btnview').attr('disabled', 'disabled');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function fndownload() {
            debugger;
            //   $('#wait').show();
            var f_stud = "";
            var d_stud = "";
            var b_batch = "";

            var table = document.getElementById('IdCard');
            var rowCount = table.rows.length;

            var cnt = $("input:checkbox[class=checkbox1]:not(':checked')").length;
            var cnt1 = $("input:checkbox[class=checkbox2]:checked").length;
            var cnt2 = $("input[class=hiddenbatch]").length;

            for (var i = 0; i < cnt; i++) {
                if (f_stud == "")
                    f_stud = $("input:checkbox[class=checkbox1]:not(':checked')")[i].name;
                else
                    f_stud = f_stud + "/" + $("input:checkbox[class=checkbox1]:not(':checked')")[i].name;
            }

            for (var i = 0; i < cnt1; i++) {
                if (d_stud == "")
                //   d_stud = $("input[class=checkbox2]:checked")[i].name;
                    d_stud = $("input[class=checkbox2]")[i].name;
                else
                //d_stud = d_stud + "/" + $("input[class=checkbox2]:checked")[i].name;
                    d_stud = d_stud + "/" + $("input[class=checkbox2]")[i].name;
            }

            for (var i = 0; i < cnt2; i++) {
                if (b_batch == "")
                    b_batch = $("input[class=hiddenbatch]")[i].name;
                else
                    b_batch = b_batch + "/" + $("input[class=hiddenbatch]")[i].name;
            }

            debugger;
            var dataLsit = [
            $('#ddlbatch option:selected').text(),
            $('#ddlbatch option:selected').text(),
            $('#txtstudent')[0].value,
            f_stud,
            d_stud,
            $("input[name=radiobutton]:checked")[0].value,
            $('input[name=chkStu]:checked').val(),
            $('#ddlclass option:selected').text(),
            $('#ddldivision option:selected').text(),
            $('input[name=type]:checked').val()
            ];
            debugger;
            var jsonList = JSON.stringify({ ilist: dataLsit });
            debugger;
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/getIDCard",
                data: jsonList,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null) {
                        $('#wait').hide();
                        mas = 2;
                        getExcelFile(1);
                        fnInsert();
                        $('#btndownload1').attr('disabled', false);
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Please Select Student', 'Warning Message', function (r) {

                        });
                        return;
                    }
                },
                error: function () {
                    debugger;
                    $('#wait').hide();
                    alert('Error occured load.')
                }
            });
        }
        var mas = 0;
        function fnIDCard(Id) {
            debugger;
            var f_stud = "";
            var d_stud = "";
            var b_batch = "";

            var table = document.getElementById('IdCard');
            var rowCount = table.rows.length;

            var cnt = $("input:checkbox[class=checkbox1]:checked").length;

            for (var i = 0; i < cnt; i++) {
                if (f_stud == "")
                    f_stud = $("input:checkbox[class=checkbox1]:checked")[i].name;
                else
                    f_stud = f_stud + "/" + $("input:checkbox[class=checkbox1]:checked")[i].name;
            }

            var dataLsit = [
            $('#ddlbatch option:selected').text(),
            $('#ddlbatch option:selected').text(),
            $('#txtstudent')[0].value,
            f_stud,
            d_stud,
            $("input[name=radiobutton]:checked")[0].value,
            $('input[name=chkStu]:checked').val(),
            $('#ddlclass option:selected').text(),
            $('#ddldivision option:selected').text()
            ]

            var jsonList = JSON.stringify({ ilist: dataLsit })
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/printIDCard",
                data: jsonList,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        debugger;
                        $('#wait').hide();
                        mas = 1;
                        getExcelFile(0);
                        debugger;

                        fnInsert();
                        // //    window.open("IDCardNew_Crystal.aspx", "_blank");
                        //  window.open('../reports/ReportViewer.aspx?FileName=ID Card.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                    }
                },
                error: function () {
                    $('#wait').hide();
                    alert('Error occured load.')
                }
            });
        }

        function fnIDCard1() {
            debugger;
            var f_stud = "";
            var d_stud = "";
            var b_batch = "";

            var table = document.getElementById('IdCard');
            var rowCount = table.rows.length;

            var cnt = $("input:checkbox[class=checkbox1]:checked").length;

            for (var i = 0; i < cnt; i++) {
                if (f_stud == "")
                    f_stud = $("input:checkbox[class=checkbox1]:checked")[i].name;
                else
                    f_stud = f_stud + "/" + $("input:checkbox[class=checkbox1]:checked")[i].name;
            }
            debugger;
            var dataLsit = [
            $('#ddlbatch option:selected').text(), //0
            $('#ddlbatch option:selected').text(),
            $('#txtstudent')[0].value, //2
            f_stud,
            d_stud, //4
            $("input[name=radiobutton]:checked")[0].value,
            $('input[name=chkStu]:checked').val(), //6
            $('#ddlclass option:selecetd').text(),
            $('ddldivision option:selecetd').text()//8
            ];
            debugger;
            var jsonList = JSON.stringify({ ilist: dataLsit })
            debugger;
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/printIDCard",
                data: jsonList,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        $('#wait').hide();
                        fnInsert();
                        Download();
                    }
                },
                error: function () {
                    $('#wait').hide();
                    alert('Error occured load.')
                }
            });
        }

        function fndownloadPending() {
            var f_stud = "";
            var d_stud = "";
            var b_batch = "";

            var table = document.getElementById('IdCard');
            var rowCount = table.rows.length;

            var cnt = $("input:checkbox[class=checkbox1]:checked").length;

            for (var i = 0; i < cnt; i++) {
                if (f_stud == "")
                    f_stud = $("input:checkbox[class=checkbox1]:checked")[i].name;
                else
                    f_stud = f_stud + "/" + $("input:checkbox[class=checkbox1]:checked")[i].name;
            }

            var dataLsit = [
            $('#txtbatchcode')[0].value,
            $('#hiddenbatchid')[0].value,
            $('#txtstudent')[0].value,
            f_stud,
            d_stud,
            $("input[name=radiobutton]:checked")[0].value,
            $('input[name=chkStu]:checked').val()
            ]

            var jsonList = JSON.stringify({ ilist: dataLsit })
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/printPendingIDCard",
                data: jsonList,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        $('#wait').hide();
                        fnInsert();
                        //   window.open("IDCardNew_Crystal.aspx", "_blank");
                    }
                },
                error: function () {
                    $('#wait').hide();
                    alert('Error occured load.')
                }
            });
        }

        function fndownloadDuplicate() {
            var f_stud = "";
            var d_stud = "";
            var b_batch = "";

            var table = document.getElementById('IdCard');
            var rowCount = table.rows.length;

            var cnt = $("input:checkbox[class=checkbox1]:checked").length;

            for (var i = 0; i < cnt; i++) {
                if (f_stud == "")
                    f_stud = $("input:checkbox[class=checkbox1]:checked")[i].name;
                else
                    f_stud = f_stud + "/" + $("input:checkbox[class=checkbox1]:checked")[i].name;
            }

            var dataLsit = [
            $('#txtbatchcode')[0].value,
            $('#hiddenbatchid')[0].value,
            $('#txtstudent')[0].value,
            f_stud,
            d_stud,
            $("input[name=radiobutton]:checked")[0].value,
            $('input[name=chkStu]:checked').val()
            ]

            var jsonList = JSON.stringify({ ilist: dataLsit })
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/printDuplicateIDCard",
                data: jsonList,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        $('#wait').hide();
                        fnInsert();
                        // window.open("IDCardNew_Crystal.aspx", "_blank");
                    }
                },
                error: function () {
                    $('#wait').hide();
                    alert('Error occured load.')
                }
            });
        }

        //        function fndownloadDuplicateNew() {
        //            $.ajax({
        //                type: "POST",
        //                url: "IDCARD_New.aspx/printDuplicateIDCardNew",
        //                data: "{}",
        //                contentType: "application/json; charset=utf-8",
        //                dataType: "json",
        //                success: function(msg) {
        //                    if (msg.d != null) {
        //                        $('#wait').hide();
        //                        //fnInsert();
        //                        window.open("IDCardNew_Crystal.aspx", "_blank");
        //                    }
        //                },
        //                error: function() {
        //                    $('#wait').hide();
        //                    alert('Error occured load.')
        //                }
        //            });
        //        }

        function fndownloadDuplicateNew() {
            $.ajax({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/printDuplicateIDCardNew1",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != null) {
                        $('#wait').hide();
                        //fnInsert();
                        //window.open("IDCardNew_Crystal.aspx", "_blank");
                        getExcelFile(0);
                    }
                },
                error: function () {
                    $('#wait').hide();
                    alert('Error occured load.')
                }
            });
        }

        function Download() {
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax
            ({
                type: "POST",
                url: "IDCARD_NewSmart.aspx/CreateParentsIDCard",
                data: "{}",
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

        function getExcelFile(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }

        function getIFrameWindow() {
            debugger;
            var wnd;
            if (mas == 2) {
                var ifr = document.getElementById("fileFrame");
                if (!ifr) {
                    createFrame();
                }
                wnd = window.frames["fileFrame"];
            }
            else {
                var ifr = document.getElementById("fileFrame1");
                if (!ifr) {
                    createFrame();
                }
                wnd = window.frames["fileFrame1"];
            }
            return wnd;
        }
        function createFrame() {
            var frame = document.createElement("iframe");
            if (mas == 2) {
                frame.name = "fileFrame";
                frame.id = "fileFrame";
            }
            else {
                frame.name = "fileFrame1";
                frame.id = "fileFrame1";
            }

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            debugger;
            debugger;
            var frameWindow;
            if ($('input[name=radiobutton]:checked').val() == "3") {
                debugger;
                frameWindow = window.frames["fileFrame1"];
                var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=ID_Card_Report.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            }
            else {
                debugger;
                frameWindow = window.frames["fileFrame1"];
                var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=IDCard.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            }
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
      <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Documents >> Student ID Card </span>
         <div class="header" style="background-color:#F3D6E4;color:red;padding-left:35%">
           
           <input type="radio" value="21" name="type" id="rbtcardnew"  class="inputRadio"
           onclick="window.open('IDCARD_New.aspx','_self');" />&nbsp;&nbsp;ID CARD&nbsp;&nbsp;
           <input type="radio" value="22" name="type" id="rbtcardnewsmart" class="inputRadio" checked="checked"
           onclick="window.open('IDCARD_NewSmart.aspx','_self');" />&nbsp;&nbsp;SMART ID CARD
              
          
            </div>
    <div class="header" style="background-color:#060613;color:FloralWhite;">
     <table style="font-size: 16px;">
            <tr>
                <td id="p1" >
                    <a href="IDCARD_New.aspx">
                        <input type="radio" value="9" id="rbtstudent" checked="checked" class="inputRadio" name="menu" 
                        onclick="window.open('IDCARD_New.aspx','_self');" />&nbsp;&nbsp;STUDENT
                    </a>&nbsp;&nbsp;
                </td>
                <td id="p2" >
                    <a href="ParentsIDCard.aspx">
                        <input type="radio"  value="10" id="rbtparents" class="inputRadio"
                            name="menu" onclick="window.open('ParentsIDCard.aspx','_self');" />&nbsp;&nbsp;PARENTS
                    </a>
                </td>
            </tr>
        </table>
        </div>
    <div>
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle"  style="background-color: #D6E5F5; color: #050D14;">
                    <input type="radio" value="1" id="rbtnew" checked="checked" onclick="OnRadioClick(this);"
                        name="radiobutton" />&nbsp;&nbsp;BATCHWISE(ALL STUDENTS)
                    <input type="radio" value="2" id="rbtpending" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;ONLY
                    PENDING ID CARD
                    <input type="radio" value="3" id="rbtduplicate" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;DUPLICATE
                    ID CARD
                </td>
            </tr>
            <tr id="trbatch">
                <td class="Label" align="right" style="width: 20%;">
                    Section
                </td>
                <td>
                    <select id="ddlbatch" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="tdbatchfor" align="left" style="width: 10%;">
                </td>
                <td class="Label" id="tdclassdivision" align="left" style="width: 10%;">
                </td>
                <td style="width: 20%;">
                </td>
            </tr>
            <tr id="trclass">
                <td class="Label" align="right">
                    Standard
                </td>
                <td>
                    <select id="ddlclass" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr id="trdivision">
                <td class="Label" align="right">
                    Division
                </td>
                <td>
                    <select id="ddldivision" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr id="trstudentcode">
                <td class="Label" align="right" style="width: 20%;">
                    For Student
                </td>
                <td>
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText form-control input-sm"
                        value="YYY" />
                </td>
                <td class="Label" id="txtname" align="left" colspan="2">
                </td>
                <td style="width: 25%;" id="tdstudent">
                    YYY FOR ALL STUDENTS
                </td>
            </tr>
            <tr id="trdateofadmission">
                <td class="Label" align="right" style="width: 40%;">
                    Date Of Admissions:
                </td>
                <td>
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText form-control input-sm" />
                </td>
                <td>
                    To
                </td>
                <td colspan="2">
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 150px;"
                        class="inputText form-control input-sm" />
                </td>
            </tr>
            <tr id="trPrintedIDCard">
                <td class="Label" align="right" style="width: 40%; height: 20px;">
                    No. of Printed ID Cards:
                </td>
                <td id="lblprinted">
                </td>
                <td colspan="3">
                </td>
            </tr>
            <tr id="trNotPrintedIDCard">
                <td class="Label" align="right" style="width: 40%; height: 20px;">
                    No. of Not Printed ID Cards:
                </td>
                <td id="lblnotprinted">
                </td>
                <td colspan="4">
                </td>
            </tr>
            <tr id="trTotalIDCard">
                <td class="Label" align="right" style="width: 40%; height: 20px;">
                    Total No. of ID Cards:
                </td>
                <td id="lbltotalprinted">
                </td>
                <td colspan="4">
                </td>
            </tr>
            <tr id="trstudent">
                <td class="Label" align="right" style="width: 40%; height: 20px;">
                    Students Existing(old)<span style="padding-left: 10px;"><input type="checkbox" id="chkold"
                        value="1" onclick="CheckboxClick(this)" name="chkStu" /></span>
                </td>
                <td>
                    New Students<span style="padding-left: 10px;"><input type="checkbox" id="chknew"
                        value="2" onclick="CheckboxClick(this)" name="chkStu" /></span>
                </td>
                <td>
                    Both<span style="padding-left: 10px;"><input type="checkbox" id="chkboth" value="3"
                        onclick="CheckboxClick(this)" name="chkStu" checked /></span>
                </td>
                <td colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnInsert();" />
                    <input class="button" id="btnview" value="Display File" type="button" onclick="ShowmodaldialogueBox();" />
                    <!--<input class="button" id="btndownloadpending" value="Download & Print" type="button" onclick="fndownloadPending();" style="display:none;"/>-->
                    <input class="button" id="btnduplicatedownload" value="Download" type="button" onclick="fndownloadDuplicateNew();"
                        style="display: none;" />
                    <input class="button" id="btndownload" value="Print For Check" type="button" onclick="fndownload();" />
                   <%-- <input class="button" id="btndownload1" value="Download(HTML)" type="button" onclick="fnIDCard1();"
                        disabled="disabled" />--%>
                    <input class="button" id="btnprint" value="Print For ID Card" type="button" onclick="fnIDCard(1);" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr id="tddwonload">
                <td align="center" colspan="4">
                    <asp:ImageButton ID="Button1" runat="server" OnClick="Button1_Click" Height="63px"
                        ImageUrl="~/images/save.jpg" Width="64px" Style="display: none;" />
                </td>
            </tr>
        </table>
        <table id="IdCard" class="data-table" style="width: 100%;">
            <tr align="center">
                <td style="color:#2A11CB ;">
                    Sr No
                </td>
                <td style="color:#2A11CB ;">
                    Date of Adm.
                </td>
                <td style="color:#2A11CB ;">
                    Section
                </td>
                <td style="color:#2A11CB ;">
                    Roll No.
                </td>
                <td style="color:#2A11CB ;">
                    Student Name
                </td>
                <td style="color:#2A11CB ;">
                    Student Code
                </td>
                <td style="color:#2A11CB ;">
                    Receipt No
                </td>
                <td style="color:#2A11CB ;">
                    Photo
                </td>
                <td style="color:#2A11CB ;">
                    Date of Birth
                </td>
                <td style="color:#2A11CB ;width: 10%;">
                    Tel No.
                </td>
                <td style="color:#2A11CB ;">
                    Print to correct
                </td>
                <td style="color:#2A11CB ;">
                    Print for ID Card
                </td>
            </tr>
        </table>
    </div>
    </div>
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: White;" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>
    <%--<CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" />--%>
</asp:Content>

