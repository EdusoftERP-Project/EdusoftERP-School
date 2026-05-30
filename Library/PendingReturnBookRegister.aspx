<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PendingReturnBookRegister.aspx.cs" Inherits="Reports_PendingReturnBookRegister"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- <script type="text/javascript" src="../Javascript/jquery.dataTables.min.js"></script>
    --%>
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
 <%--   <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>


   <%--=======================================================================JAvascript============================================================================--%>
       <script type="text/javascript">

        $(document).ready(function () {
   
            $('#batch').hide();
            $('#staff').hide();
            $('#stdname').hide();
            $('#batch').show();
            $('#staff').hide();
            $('#stdname').show();

            GetPostList();




            $('#Radio1').attr('checked', 'checked');
            $('#Radio2').prop('checked', null);
            if ($('input[name=Chknewupdate1]:checked').val() == "3") {
                $('#autocompleteTable').show();
                $('#autocompleteTable1').hide();
                $("#staffdep").hide();
            }
            else {
                $('#autocompleteTable1').show();
                $('#autocompleteTable').hide();
                $("#staffdep").show();
            }
            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });

            jQuery('.back-to-top').click(function (event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });


            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function (event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });


            $('#chkselectall').bind('change', function (e) {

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

            //fngetBatchCode($('#txtbatchcode'));

            $('#txtbatchcode').bind('keydown', function (e) {
                if ($('#txtbatchcode')[0].value != "") {
                    if ($('#txtbatchcode')[0].value.length >= 1) {
                        fngetBatchCodeOnKeyPress($('#txtbatchcode'));
                    }
                }
            });

         
            $('#txtstudent').bind('keyup', function (e) {
                debugger;
                if ($('input[name=Chknewupdate1]:checked').val() == "3") {
                    fnGetStudentAutoComplete();
                }
                else if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                    StaffAutocomplet();
                }
            });



            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            $('#txtbatchcode').bind('keydown', function (e) {
                //var key = (e.keyCode ? e.keyCode : e.charCode);
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbatchcode')[0].value == "") {
                        jAlert('Please enter value', 'Warning Message', function (r) {
                            $('#txtbatchcode').focus();
                        });
                        return;
                    }
                    else {
                        if ($('#txtbatchcode')[0].value.length < 5) {
                            //fngetdataOnBatchCodeEnter();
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

        function fngetBatchCodeOnKeyPress(control) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $(control)[0].value + "'}",
                url: "PendingReturnBookRegister.aspx/GetBatchcode",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d, selectFirst: true,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            //                            $('#txtbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                            $('#hiddenBatchID')[0].value = LTrim(RTrim(loc_array[2]));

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
                url: "PendingReturnBookRegister.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:10,surname:'" + $(control)[0].value + "',RadioButton:'" + $('input[name=Chknewupdate1]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            if ($('input[name=Chknewupdate1]:checked').val()=="3") {
                            $(control)[0].value = LTrim(RTrim(loc_array[6]));}
                        else { $(control)[0].value = LTrim(RTrim(loc_array[0])); }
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
        function fngetBatchCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchCode",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({ source: msg.d });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }

        function ClearForm() {
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            $('#txtstudent')[0].value = "YYY";
            $('#txtbatchcode')[0].value = "YYY";
            $('#txtnewonly')[0].value = "Y";

            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "PendingReturnBookRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=PendingreturnbookRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function fngetdata() {
            debugger;
            deleteRow('autocompleteTable');
            deleteRow('autocompleteTable1');
            //$('#tabletotal').hide();
            $.ajax({
                type: "POST",
                //data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "',RadioButton:'" + $('input[name=Chknewupdate1]:checked').val() + "'}",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtID')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',onlynew:'" + $('input[name=Chknewupdate]:checked').val() + "',RadioButton:'" + $('input[name=Chknewupdate1]:checked').val() + "',Department:'" + $("#ddlpost option:selected").text() + "'}",
                url: "PendingReturnBookRegister.aspx/Getbookdetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {

                                if ($('input[name=Chknewupdate1]:checked').val() == "3") {
                                    debugger;
                                    $('#autocompleteTable').show();
                                    $('#autocompleteTable1').hide();
                                    deleteRow('autocompleteTable');
                                    addTableRow1('#autocompleteTable', msg);
                                    

                                } else {
                                    $('#autocompleteTable').hide();
                                    $('#autocompleteTable1').show();
                                    
                                    addTableRow('#autocompleteTable1', msg);
                                    
                                }

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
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

        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "'}",
                url: "PendingReturnBookRegister.aspx/GetbookdetailsOnBatchEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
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
                                jAlert('Record not found.', 'Information Message', function (r) {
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
        //on batchcode enter
        function fngetdataOnStudentCodeEnter() {
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#txtbatchcode')[0].value + "',onlynew:'" + $('#txtnewonly')[0].value + "',RadioButton:'" + $('input[name=Chknewupdate1]:checked').val() + "'}",
                url: "PendingReturnBookRegister.aspx/GetbookdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {

                            if (msg.d.length > 0) {

                                if ($('input[name=Chknewupdate1]:checked').val() == "3") {
                                    $('#autocompleteTable').show();
                                    $('#autocompleteTable1').hide();
                                    addTableRow1('#autocompleteTable', msg);
                                } else {
                                    $('#autocompleteTable').hide();
                                    $('#autocompleteTable1').show();
                                    addTableRow('#autocompleteTable1', msg);
                                }

                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //                                $('#tabletotal').hide();
                                    $('#txtstartdate').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    //                    $('#tabletotal').hide();
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        //add /del col in table     addTableRow('#autocompleteTable1', msg);
        function addTableRow1(jQtable, msg) {
//            $('#btnaddmobile').css('display', 'inline');
//            $('#btnaddemail').css('display', 'inline');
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
                                // tds += "<td style='width:5%;'align='center'>";
                                // tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                //  tds += "</td>";
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                           
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].BatchCode;
                                // tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                // tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].BookName;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Datenew;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DueDate;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].CreditPoint;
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

            //
        }

        //       addTableRow('#autocompleteTable1', msg);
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
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    debugger;
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                // tds += "<td style='width:5%;'align='center'>";
                                // tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                //  tds += "</td>";
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z]. StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:8%;'align='center' >";
                                tds += msg.d[z]. Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Departure_AMPM;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z]. BatchCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z]. BookName;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z]. Author;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z]. ReceiptNo;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z]. Date;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z]. DueDate;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].FatherMail;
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
        function OnRadioClick1(ratio) {
            debugger;
            if ($('input[name=Chknewupdate1]:checked').val() == "4") {
                $('#batch').hide();
                $('#staff').show();
                $('#stdname').hide();
                $('#autocompleteTable1').show();
                $('#autocompleteTable').hide();
                $("#staffdep").show();
            }
            else {
                $('#batch').show();
                $('#staff').hide();
                $('#stdname').show();
                $('#autocompleteTable').show();
                $('#autocompleteTable1').hide();
                $("#staffdep").hide();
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
                        url: "PendingReturnBookRegister.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
                                });
                            else
                                window.open("../SMS/Send_SMS.aspx");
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
                        url: "PendingReturnBookRegister.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'Information MESSAGE', function (r) {
                                });
                            }
                            else
                                window.open("../EMAIL/Send_MAIL.aspx");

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

            //Autocomplet
            function StaffAutocomplet() {
                $.ajax({
                    type: "POST",
                    //url: "PendingReturnBookRegister.aspx/StaffAutocomplet",
                    url: "LibraryManagementNew.aspx/GetStaffName",
                    data: "{StaffName:'" + $("#txtstudent")[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#txtstudent").autocomplete
                        ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtstudent')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtID')[0].value = LTrim(RTrim(loc_array[1]));
                            return false;
                        }
                    });
                    },
                    error: function (msg) {
                        jAlert('Error Occured', 'Error MEssage', function () {
                        });
                    }
                });
            }


            function fnGetStudentAutoComplete() {
                $.ajax({
                    type: "POST",
                    url: "LibraryManagementNew.aspx/GetStudentNameAutoComple",
                    data: "{StudentCode:'" + $("#txtstudent")[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#txtstudent").autocomplete
                        ({
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                debugger;

                                var FullName = loc_array[2] + loc_array[1];

                                $('#txtstudent')[0].value = FullName;
                                $('#txtID')[0].value = LTrim(RTrim(loc_array[0]));  
                                return false;
                            }
                        });
                    },
                    error: function (msg) {
                        jAlert('Error Occured', 'Error MEssage', function () {
                        });
                    }
                });
            }
            
            //DDL

            function GetPostList() {
                $.ajax({
                    type: "POST",
                    data: "{}",
                    url: "PendingReturnBookRegister.aspx/GetPostList",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        $("#ddlpost").empty();
                        $("#ddlpost").append("<option value='0'>YYY</option>");
                        $.each(JSON.parse(msg.d), function (index, obj) {
                            $("#ddlpost").append("<option value='" + obj.Department + "'>" + obj.Department + "</option>");
                        });
                    },
                    error: function (msg) {
                        jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                        });
                    }
                });
            }
       



    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="txtID" enableviewstate="true" />
    <input type="hidden" value="Library" class="pageHead" /> 
     <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      Library >> Pending Return Book Register </span> 
    <div>
        <a href="#" class="goto-to-bottom" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-down fa-4x"></i></a>

               <table cellpadding="1" cellspacing="1" style="width:100%;display:none;" id="table3" >
             <tr >
              
            </tr>
         </table>

         <div class="header" style="padding-left: 0px;color:White;">
         <center>
         <table>
         <tr>
                <td colspan="4" valign="middle" >
                 
                    <input type="radio" value="3" id="Radio1" checked="checked" class="inputRadio1" onclick="OnRadioClick1(this);"
                        name="Chknewupdate1" />&nbsp;&nbsp;STUDENT<input type="radio" value="4" id="Radio2"
                            class="inputRadio1" onclick="OnRadioClick1(this);" name="Chknewupdate1" />&nbsp;&nbsp;STAFF
                </td>
            </tr>
         </table>
         </center>
         </div>

        <table class="data-table" width="100%;" id="table1" style=" font-family:Book Antiqua;">
            
            <tr>
                <td align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td class="style1">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td align="right" style="width: 7%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" 
                    style="width: 35%;"/>
                </td>
            </tr>
            <tr id="batch">
                <td class="Label" align="right">
                For Batch&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" />
                </td>
                <td align="left" colspan="2" style="color:Red;">
                    <%--<table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;BATCH
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr id='staffdep'>
            <td class="Label" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                 Staff Department
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <select id='ddlpost' class="form-control input-sm" style='width:200px;'>
                <option>YYY</option>
                </select>
            </td>
                 <td align="left" colspan="2" style="color:Red;">
                    <%-- <table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" id="staff">
                    Staff Name&nbsp;&nbsp;
                </td>
                 <td class="Label" align="right" id="stdname">
                    For Student&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" />
                </td>
                <td align="left" colspan="2" style="color:Red;">
                    <%-- <table>
                        <tr>
                            <td class="notes">--%>
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL
                    <%-- </td>
                        </tr>
                    </table>--%>
                </td>
            </tr>
            <tr>
                <td colspan="5" align="center" >
                <input type="radio" value="1" id="rbtAddition" class="inputRadio" name="Chknewupdate" onclick='fnRedirect();' checked="checked" />Book Issued &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick='fnRedirect();'/>Book Returned &nbsp;&nbsp;&nbsp;
                <input type="radio" value="3" id="Both" class="inputRadio" name="Chknewupdate" onclick='fnRedirect();'/>Both
            </td>

            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="btn btn-primary" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="btn btn-primary" id="btndownload" value="DownLoad File" type="button" onclick="window.location='Downloadfile.aspx?Heading=Pending Book Register'"
                        disabled="disabled" />
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="window.location='../Library/PendingReturnBookRegister.aspx'" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable1" class="data-table" style="width: 100%; font-family:Book Antiqua;">
            <tr style="color:Blue;">
                <td style="width: 5%; display :none;">
                    <input id="Checkbox1" type="checkbox" />
                </td>
                <td style="width: 1%; font-weight: bold; font-size: small;">
                    Sr No
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    Staff ID
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Staff Name
                </td>
                 <td style="width: 6%; font-weight: bold; font-size: small;">
                Department
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Book Code
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    Book Name
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    Author
                </td>
                <td style="width: 2%; font-weight: bold; font-size: small;">
                    Entry No
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Issue Date
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Due Date
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                    Remarks
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
             <tr style="color:Blue;">
                <td style="width: 2%;display:none">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 3%; font-weight: bold; font-size: small;">
                    Sr.No
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                   Student Code  
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Student Name
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                   Batch Code
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Book Code
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Book Title
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Author
                </td>
                <td style="width: 2%; font-weight: bold; font-size: small;">
                    Entry No
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Issue Date
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                    Due Date
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small;">
                 Book Status
                </td>
                  </tr>
        </table>
        <div id="test">
        </div>
    </div>
      <%--  <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">--%>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9; display:none;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="btn btn-github" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td style="padding-left:5%;">
                    <input class="btn btn-github" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
    <a href="#" class="back-to-top" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
            <i class="fa fa-arrow-circle-up fa-4x"></i></a>
</asp:Content>
