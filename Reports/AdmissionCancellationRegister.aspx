<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AdmissionCancellationRegister.aspx.cs" Inherits="Reports_AdmissionCancellationRegister"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>
--%>

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript">
        $(document).ready(function() {

            $('#wait').hide();
            fngetbatchcode("4");
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            var batches = ["Pre-Primary", "Primary", "Secondary"];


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


            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            //fngetBatchCode($('#txtbatchno'));

            $('#ddlbatch').bind('keyup', function (e) {
                if ($('#ddlbatch')[0].value != "") {
                    if ($('#ddlbatch')[0].value.length >= 1) {
                        fngetBatchCodeOnKeyPress($('#ddlbatch'));
                    }
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
//            $('#ddlbatch').val("0");
//            fngetbatchcode("3");
//            $('#ddlbatch').bind('change', function () {
//                deleteRow('autocompleteTableCancel');
//                if ($(this).val() != "0") {
//                    fngetStandard($('#ddlbatch option:selected').text());
//                }
//            });
            //fngetStudentCode($('#txtstudent'));

            $('#txtstudent').bind('keyup', function(e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

//            $('#txtbatchno').bind('keydown', function(e) {
//                //var key = (e.keyCode ? e.keyCode : e.charCode);
//                var key = e.which;
//                if (key == 13) {
//                    e.preventDefault();
//                    if ($('#txtbatchno')[0].value == "") {
//                        jAlert('Please enter value', 'Information Message', function(r) {
//                            $('#txtbatchno').focus();
//                        });
//                        return;
//                    }
//                    else {
//                        if ($('#txtbatchno')[0].value.length >1) {
//                            fngetdataOnBatchCodeEnter();
//                            $('#btnsubmit').focus();
//                        }
//                    }
//                }
//            });

            $('#txtstudent').bind('keydown', function(e) {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value != "YYY") {
                        if ($('#txtstudent')[0].value.length >1) {
                            fngetdataOnStudentCodeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });

            $("#txtstartdate").blur(function() {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
            $("#txtenddate").blur(function() {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function(r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            $("#txtstartdate").focus();
        });
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }



        function fngetbatchcodefsdf(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "AdmissionCancellationRegister.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option   " + (msg.d[i].BatchCode1) + ">" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            $("#ddlbatchcode").append('<option value="0">Select</option>');
                            $("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            // $("#ddlbatch").append('<option value="0">Select</option>');
                            $("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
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

        function fngetStandard(BatchCode) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStandard",
                data: "{BatchCode:'" + BatchCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass').children('option').remove();
                        $("#ddlclass").append('<option value="0">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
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
                //                url: "../MasterPage/Default.aspx/GetStudentCode",
                //                data: "{isCondition:1}",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
                            return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }
//        function fngetBatchCode(control) {
//            $.ajax({
//                type: "POST",
//                url: "../MasterPage/Default.aspx/GetBatchCode",
//                data: "{}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function(msg) {
//                    $(control).autocomplete({ source: msg.d });
//                },
//                error: function(msg) {
//                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
//                        control.focus();
//                    });
//                    return;
//                }
//            });
//        }

        function ClearForm() {
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
            $('#ddlbatch')[0].value = "YYY";
            //$('#txtnewonly')[0].value = "N";
            deleteRow('autocompleteTable');
            // $('#autocompleteTable').dataTable().fnClearTable();
            //$('#tabletotal').hide();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "AdmissionCancellationRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function() {
                    window.open('../reports/ReportViewer.aspx?FileName=AdmissionCancellationRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function() {
                    // alert(msg.d);
                    $('#wait').hide();
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                   
                }
            });
        }

        function fngetdata() {
            debugger;
            $('#wait').show();
            deleteRow('autocompleteTable');
            //$('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected')[0].value + "',Classname:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "AdmissionCancellationRegister.aspx/GetAdmissionReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            //$('#autocompleteTable').dataTable().fnClearTable();
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                //enable download button
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#wait').hide();
                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there.', 'Information Message', function(r) {
                                    $('#txtstartdate').focus();
                                   
                                });
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    //                    $('#tabletotal').hide();
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

function fngetBatchCodeOnKeyPress(control) {
            if (control != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" +  $('#ddlbatch')[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) {
                        $('#ddlbatch').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function(event, ui) {
                                var loc_array = $('#ddlbatch')[0].value.split('|');
                                $('#ddlbatch')[0].value = loc_array[0];
                                fngetStandard($('#ddlbatch')[0].value);
                                return false;
                            }
                        });
                    },
                    error: function(msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }

        //on batchcode enter
//        function fngetdataOnBatchCodeEnter() {
//            deleteRow('autocompleteTable');
//            //            $('#tabletotal').hide();
//            $.ajax({
//                type: "POST",
//                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',Classname:'" + $('#ddlclass')[0].value + "'}",
//                url: "AdmissionCancellationRegister.aspx/GetAdmissionReceiptOnBatchEnter",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function(msg) {
//                    if (msg != "null" && msg != null) {
//                        if (msg.d != "null" && msg.d != null) {
//                            if (msg.d.length > 0) {
//                                addTableRow('#autocompleteTable', msg);


//                                //                            $('#tabletotal').show();
//                                //                            $('#tdGrandtotal')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalFee;
//                                //                            $('#GrandPaid')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalPaidFee;

//                                //enable download button
//                                $('#btndownload').attr('disabled', null);
//                                $('#btnview').attr('disabled', null);

//                            } else {

//                                $('#btndownload').attr('disabled', 'disabled');
//                                $('#btnview').attr('disabled', 'disabled');
//                                jAlert('Record is not there.', 'Information Message', function(r) {
//                                    //                                $('#tabletotal').hide();
//                                    $('#txtstartdate').focus();
//                                });
//                            }
//                        }
//                    }
//                },
//                error: function(msg) {
//                    alert(msg.d);
//                    //                    $('#tabletotal').hide();
//                    $('#btndownload').attr('disabled', 'disabled');
//                    $('#btnview').attr('disabled', 'disabled');
//                }
//            });
//        }
        //on batchcode enter
//        function fngetdataOnStudentCodeEnter() {
//            deleteRow('autocompleteTable');
//            //            $('#tabletotal').hide();
//            $.ajax({
//                type: "POST",
//                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchno')[0].value + "',Classname:'" + $('#ddlclass')[0].value + "'}",
//                url: "AdmissionCancellationRegister.aspx/GetAdmissionReceiptOnStudentEnter",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function(msg) {
//                    if (msg != "null" && msg != null) {
//                        if (msg.d != "null" && msg.d != null) {

//                            if (msg.d.length > 0) {

//                                addTableRow('#autocompleteTable', msg);

//                                // $('#tabletotal').show();
//                                //                            $('#tdGrandtotal')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalFee;
//                                //                            $('#GrandPaid')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalPaidFee;
//                                //                            msg.d[msg.d.length-1].GrandTotalBalanceFee;

//                                //enable download button
//                                $('#btndownload').attr('disabled', null);
//                                $('#btnview').attr('disabled', null);

//                            } else {

//                                $('#btndownload').attr('disabled', 'disabled');
//                                $('#btnview').attr('disabled', 'disabled');
//                                jAlert('Record is not there.', 'Information Message', function(r) {
//                                    //                                $('#tabletotal').hide();
//                                    $('#txtstartdate').focus();
//                                });
//                            }
//                        }
//                    }
//                },
//                error: function(msg) {
//                    alert(msg.d);
//                    //                    $('#tabletotal').hide();
//                    $('#btndownload').attr('disabled', 'disabled');
//                    $('#btnview').attr('disabled', 'disabled');
//                }
//            });
//        }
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
//                                tds += "<td style='width:5%;'align='center'>";
//                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
//                                // tds += createcheckBox(count, "_" + count);
//                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Time;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ClassFor;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";

                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";

                                //tds += msg.d[z].Name + " <span style='color:red'>(CANCELLED)</span>";
                                tds += msg.d[z].Name + " <span style='color:red;font: bold 12px/1px Georgia,serif;'>(AC)</span>";
                                tds += "</td>";
                                break;
                            //                            case 5: 
                            //                                tds += "<td style='width:5%;' >"; 
                            //                                tds += msg.d[z].GRNumber; 
                            //                                tds += "</td>"; 
                            //                                break; 
                            /*case 6:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += msg.d[z].PaidFee + ".00";
                            tds += "</td>";
                            break;
                            case 7:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += msg.d[z].AdditionalFee + ".00";
                            tds += "</td>";
                            break;*/ 
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:23%;'align='center' >";
                                tds += msg.d[z].ParentName;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:9%;'align='center' >";
                                tds += msg.d[z].StuAddress;
                                tds += "</td>";
                                break;
                        }
                    }
                    tds += '</tr>';
                    //total
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }

            // TOTAL DETAIL ROW
            jQtable.each(function () {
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
//                        case 3:

//                            tds += "<td colspan='6' align='center'>TOTAL";
//                            tds += "</td>";
//                            break;
//                        case 4:
//                            tds += "<td style='width:5%;' align='center' >";
//                            tds += msg.d[msg.d.length - 1].GrandTotalPaidFee + ".00";
//                            tds += "</td>";
//                            break;
//                        case 5:
//                            tds += "<td style='width:5%;'align='center' >";
//                            tds += msg.d[msg.d.length - 1].GrandTotalBalanceFee + ".00";
//                            tds += "</td>";
//                            break;
//                        case 6:
//                            tds += "<td style='width:5%;'align='center' >";
//                            tds += "</td>";
//                            break;
                        //                        case 7: 
                        //                            tds += "<td style='width:5%;'align='center' >"; 
                        //                            tds += "</td>"; 
                        //                            break; 
                        //                        case 8: 
                        //                            tds += "<td style='width:5%;'align='center' >"; 
                        //                            tds += "</td>"; 
                        //                            break; 
                    }
                }
                tds += '</tr>';
                //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });

            //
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
                    jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "AdmissionRegister.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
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
                    jAlert('NO VALID EMAIL FOUND !!', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "AdmissionRegister.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'Information MESSAGE', function (r) {
                                });
                            }
                            else
                            {
                            // window.open("../EMAIL/Send_MAIL.aspx");
                            }
                               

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
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Reports >> Admission Cancellation Report </span>--%>
<%--    <div class="LeftColumn">
    </div>--%>
<%--    <a href="#" class="goto-to-bottom">Goto to Bottom</a>--%>
    <div class="RightColumn">
        <table class="data-table" width="90%" id="table1">
          <%--  <tr>
                <td align="center" class="pageheader" colspan="4" valign="middle" style="height: 10px;">
                </td>
            </tr>--%>
            <tr style="display:none;">
                <td class="Label" style="width: 180px;" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td>
                <select id="ddlbatch"  name="D1" >
                        <option value="0">Select</option>
                    </select>


                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" style="width: 133px; display:none;"/>
                </td>
                <td align="left" colspan="2" style="color:red; font: bold 12px/1px Georgia,serif;">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>
                    SELECT &nbsp;&nbsp;<span style="color:green;">"YYY"</span>&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;SECTION
                    <%-- </td>
                        </tr>
                    </table>--%>                                    
                </td>
            </tr>
              <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlclass">
                    <option>YYY</option>
                    </select>
                </td>
               <td class="Label" align="left">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 130px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>

           
            <tr>
                <td class="Label" align="right" style="display:none;" >
                    For Student&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" / style="display:none;">
                </td>
                <td align="left" colspan="2" style="color:red; display:none;" >
                    <%-- <table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;STUDENT
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <%-- <tr>
                <td class="Label" align="right">
                    Only New&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtnewonly" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 10px;" value="N" maxlength="1" />
                </td>
            </tr>--%>
            <tr>
         
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="window.location='Downloadfile1.aspx?Heading=Admission Cancellation Register'"
                        disabled="disabled" />
                    <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" /><%--onclick="ClearForm()--%>
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <%--<td style="width: 5%;">
                    <input id="chkselectall" type="checkbox" />
                </td>--%>
                 <td style="width: 4%;color:#2A11CB ; font-weight:bold;">
                    Sr No
                </td>
                 <td style="width: 5%;color:#2A11CB ;    text-align: center; font-weight:bold;">
                    Date
                </td>
                <td style="width: 5%;color:#2A11CB ;    text-align: center; font-weight:bold;">
                    Time
                </td>
                <td style="width: 10%;color:#2A11CB ; font-weight:bold;" align="center">
                    Section
                </td>

                <td style="width: 8%;color:#2A11CB ; font-weight:bold;" align="center">
                    Standard/Division
                </td>
                <td style="width: 8%;color:#2A11CB ; font-weight:bold;" align="center">
                    Roll No
                </td>
                  <td style="width: 25%;color:#2A11CB ; font-weight:bold;"  align="center">
                    Student Name
                </td>
 
                <!--<td style="width: 9%;color:#2A11CB ; font-weight:bold;" align="center">
                    Receipt Amount
                </td>
                <td style="width: 9%;color:#2A11CB ; font-weight:bold;" align="center">
                    Refunded Amount
                </td>-->
                <td style="width: 8%;color:#2A11CB ; font-weight:bold;" align="center">
                    Receipt No
                </td>
                <td style="width: 10%;color:#2A11CB ; font-weight:bold;" align="center">
                    Reason For Cancellation
                </td>
                <td style="width: 9%;color:#2A11CB ; font-weight:bold;" align="center">
                   Refund By
                </td>
               
            </tr>
        </table>
        <%--<table style="display: none; width: 100%;" id="tabletotal" align="center">
            <tr  align="center">
                
                <td style="width: 10%;" colspan="3">
                    Total Fee Amount
                </td>
                <td id="tdGrandtotal" style="width: 10%;">
                </td>
                <td style="width: 10%;" colspan="3">
                Total Receipt Amount
                </td>
                <td id="GrandPaid" style="width: 5%;" colspan="3">
                </td>
                
              
            </tr>
        </table>--%>
    </div>
    <%--<div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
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
    </div>--%>
     <div style="float: left; margin-top: -5px; display:none; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>&nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
      <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>

</asp:Content>
