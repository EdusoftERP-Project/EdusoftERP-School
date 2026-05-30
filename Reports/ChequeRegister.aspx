<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ChequeRegister.aspx.cs" Inherits="Reports_ChequeRegister"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--  <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>--%>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            //            onclickMenu(32);
            $('#wait').hide();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#ddlbatch').val("0");
            fngetbatchcode("4");
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTableCancel');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            //            $('#txtbatchno').bind('keyup', function(e) {
            //                if ($('#txtbatchno')[0].value.length > 1) {
            //                    if ($('#txtbatchno')[0].value != "") {
            //                        fngetBatchCodeOnKeyPress($('#txtbatchno')[0].value);
            //                    }
            //                }
            //            });

            //fngetStudentCode($('#txtstudent'));
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            $('#txtbatchno').bind('keydown', function (e) {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbatchno')[0].value == "") {
                        jAlert('Please enter value', 'Information Message', function (r) {
                            $('#txtbatchno').focus();
                        });
                        return;
                    }
                    else {
                        if ($('#txtbatchno')[0].value.length < 5) {
                            fngetdataOnBatchCodeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });

            $('#txtstudent').bind('keydown', function (e) {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value != "YYY") {
                        if ($('#txtstudent')[0].value.length < 4) {
                            fngetdataOnStudentCodeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });

            $("#txtstartdate").blur(function () {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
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

            $("#txtstartdate").focus();
        });

        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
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
        function ClearForm() {
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
            $('#ddlbatch').val("0");
            // $('#txtnewonly')[0].value = "N";
            deleteRow('autocompleteTable');
            // $('#autocompleteTable').dataTable().fnClearTable();
            deleteRow('autocompleteTable');
            //$('#tabletotal').hide();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                data: "{radio:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                url: "ChequeRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    if ($('input[name=Chknewupdate]:checked').val() == "1"){
                        window.open('../reports/ReportViewer.aspx?FileName=ChequeClearRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                   $('#wait').hide();}
                    else if ($('input[name=Chknewupdate]:checked').val() == "2"){
                        window.open('../reports/ReportViewer.aspx?FileName=ChequeBounceRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                  $('#wait').hide();}
                    else if ($('input[name=Chknewupdate]:checked').val() == "3"){
                        window.open('../reports/ReportViewer.aspx?FileName=AllChequeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                 $('#wait').hide();
                 }
                   else if ($('input[name=Chknewupdate]:checked').val() == "4")
                       { window.open('../reports/ReportViewer.aspx?FileName=NotEnteredChequeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                    }
                },
                error: function () {
                    // alert(msg.d);
                    debugger;
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

        function fngetdata() {
            $('#wait').show();
            debugger;
            deleteRow('autocompleteTable');
            //$('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',code: '" + $('input[name=Chknewupdate]:checked').val() + "'}",
                url: "ChequeRegister.aspx/GetChequeDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);

                                //enable download button
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#wait').hide();

                            }
                            else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record not found', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();                               
                                });
                            }
                        }
                    }                   
                },
                error: function (msg) {
                    debugger;
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            debugger;
            deleteRow('autocompleteTable');
            //            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "'}",
                url: "ChequeRegister.aspx/GetChequeDetailsOnBatchEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);


                                //                            $('#tabletotal').show();
                                //                            $('#tdGrandtotal')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalFee;
                                //                            $('#GrandPaid')[0].innerHTML=msg.d[msg.d.length-1].GrandTotalPaidFee;

                                //enable download button
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    //                                $('#tabletotal').hide();
                                    $('#txtstartdate').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    debugger;
                    alert(msg.d);
                    //                    $('#tabletotal').hide();
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //on batchcode enter
        function fngetdataOnStudentCodeEnter() {
            deleteRow('autocompleteTable');
            //            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "'}",
                url: "ChequeRegister.aspx/GetChequeDetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {

                            if (msg.d.length > 0) {

                                addTableRow('#autocompleteTable', msg);
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
                                tds += "<td style='width:5%;display:none;'align='left'>";
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                           
                            case 5:
                                tds += "<td style='width:5%;'align='right' >";
                                //if(msg.d[z].Exam==1)
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                //if(msg.d[z].Exam==2)
                                tds += msg.d[z].cheque;
                                tds += "</td>";
                                break;
                           
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "</td>";
                                break;
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ChequeDate;
                                tds += "</td>";
                                break;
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
                        case 3:
                            tds += "<td colspan='6' align='center'>TOTAL";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;' align='right' >";
                            tds += msg.d[msg.d.length - 1].GrandTotalFee + ".00";
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td colspan='5' style='width:5%;'align='center' >";
                            tds += "</td>";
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

            }
        }
        function OnRadioClick(ratio) {
            $('#txtstudent')[0].value = "YYY";
            $('#ddlbatch').val("0");
            if (ratio.value == 1) {
                $('#txtstartdate').focus();
                $('#txtstudent')[0].value = "YYY";
                $('#ddlbatch').val("0");
                $('#btnsubmit').attr('disabled', null);
                $('#btnview').attr('disabled', 'disabled');
                deleteRow('autocompleteTable');
            }
            else if (ratio.value == 2) {
                $('#txtstartdate').focus();
                $('#txtstudent')[0].value = "YYY";
                $('#ddlbatch').val("0");
                $('#btnsubmit').attr('disabled', null);
                $('#btnview').attr('disabled', 'disabled');
                deleteRow('autocompleteTable');
            }
        }
        function getdetails() {
            debugger;
            $('#wait').show();
            if ($('input[name=Chknewupdate]:checked').val() == "1") {
                window.location = 'ChequeRegister.aspx?Heading=Cheque Clear Register Till&Name=Cheque Clear Register';
                $('#wait').hide();
            }            
            else if ($('input[name=Chknewupdate]:checked').val() == "2") {
                window.location = 'ChequeRegister.aspx?Heading=Cheque Bounce Register Till&Name=Cheque Bounce Register';
                $('#wait').hide();
            }
            else if ($('input[name=Chknewupdate]:checked').val() == "3") {
                window.location = 'ChequeRegister.aspx?Heading=Cheque Register Till&Name=AllChequeRegister';
                $('#wait').hide();
            }
            else if ($('input[name=Chknewupdate]:checked').val() == "4") {
                window.location = 'ChequeRegister.aspx?Heading=Cheque Not Entered Register Till&Name=NotEnteredChequeRegister';
                $('#wait').hide();
            }
        }

        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }

        function addmobile(tableID, isCheck) {
            try {
                debugger;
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
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "ChequeRegister.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();

                            //window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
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
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "ChequeRegister.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'Information MESSAGE', function (r) {
                                });
                            }
                            else
                                fnGetMailPage();
                            //window.open("../EMAIL/Send_MAIL.aspx");

                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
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
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a><a id="myfancymail" style="display: none;" href="../SMS/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
 <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Cheque Details Register </span>--%>
    <div class="header" style=" color: FloralWhite;">
    <input type="radio" value="3" id="rbtall" checked="checked" class="inputRadio"
    name="Chknewupdate" onclick="OnRadioClick(this)";/>&nbsp;&nbsp;ALL&nbsp;&nbsp;
        <input type="radio" value="1" id="rbtclear"  class="inputRadio"
            name="Chknewupdate" onclick="OnRadioClick(this);" />&nbsp;&nbsp;CLEAR&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtbounce" class="inputRadio" name="Chknewupdate"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;BOUNCE&nbsp;&nbsp;
            <input type="radio" value="4" name="Chknewupdate"class="inputRadio"onclick="OnRadioClick(this);" />&nbsp;&nbsp;NOT ENTERED
    </div>
    <div class="form" style="">
        <table class="data-table" width="100% " style="font-size: small; margin: 0px auto;"
            id="table1">
            <tr style="display:none;">
                <td style="width: 30%" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 200px;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 150px" />
                </td>
                <td style="width: 200px;" align="right">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style='width: 150px' />
                </td>
            </tr>
            <tr>
                <td style="width: 50%" align="right">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 50%;">
                    <select id="ddlbatch" class="form-control input-sm" style="width: 150px; font-size: small;"
                        name="D1">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td style="width: 200px; display:none;" align="right">
                    Student&nbsp;&nbsp;
                </td>
                <td style="display:none;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width: 150px" />
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 2px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="getdetails();"
                        disabled="disabled" />
                    <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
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
                <td style="width: 5%;display:none;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td align="center" style="width: 5%;font-weight:bold; color:#2A11CB;">
                   Sr No
                </td>
                 <td align="center" style="width: 5%;font-weight:bold; color:#2A11CB;">
                    Date
                </td>
               
                <td align="left" style="width: 20%;font-weight:bold; color:#2A11CB;">
                   Student Name
                </td>
                  <td align="left" style="width: 5%;font-weight:bold; color:#2A11CB;">
                    Standard
                </td>
                <td align="center" style="width: 6%;font-weight:bold; color:#2A11CB;">
                    Roll No
                </td>
               
                <td align="center" style="width: 5%;font-weight:bold; color:#2A11CB;">
                    Amount
                </td>
                <td align="center" style="width: 5%;font-weight:bold; color:#2A11CB;">
                    Cheque
                </td>
               
                <td align="center" style="width: 10%;font-weight:bold; color:#2A11CB;">
                    Bank
                </td>
                <td align="center" style="width: 10%;font-weight:bold; color:#2A11CB;">
                    Branch
                </td>
                <td align="center" style="width: 5%;font-weight:bold; color:#2A11CB;">
                    Contact
                </td>
                  <td align="center" style="width: 10%;font-weight:bold; color:#2A11CB;">
                    Deposite Date
                </td>
                <%--<td style="width: 5%;">
                    Remarks
                </td>--%>
            </tr>
        </table>
    </div>

       <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
