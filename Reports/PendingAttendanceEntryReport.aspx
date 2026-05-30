<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PendingAttendanceEntryReport.aspx.cs" Inherits="Reports_PendingAttendanceEntryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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
    <script type="text/javascript">
        $(document).ready(function () {
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtstartdate").blur(function () {
                if ($("#txtstartdate")[0].value == "") {
                    //                jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                    //                    $("#txtstartdate").focus();
                    //                });
                }
                else {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
            });

            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            fngetbatchcode("1");
            var Controlarr = new Array("", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);

            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtapplicant').bind('keyup', function (e) {
                if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                    fngetStudentCode($('#txtapplicant')[0].value);
                }
            });
            $('#ddldivision').bind("change", function () {
                if ($(this).val() != "0") {
                    //getlastupdateddate($('#ddlbatch option:selected').text());
                    //fngetteacher($('#ddldivision option:selected').text(), $('#ddlclass option:selected').text());


                }
            });
            $('#ddlbatch').focus();
            //            var elementName = $('.pageHead').val();
            //            $('#pageHead').text(elementName).attr("href", "../MENUS/ReportMenu.aspx");
            //            $('#subHead').text('Fee Pending Register');

             $('#wait').hide();
            $('#txtdate')[0].innerHTML = fngetTodaysDate();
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

            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value != "YYY") {
                        if ($('#txtstudent')[0].value.length < 5) {
                            fngetdataOnStudentCodeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });

            $("#ddlyear").focus();
        });


        function fngetBatchCodeOnKeyPress(control) {
            debugger;
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "PendingAttendanceEntryReport.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $(control)[0].value = LTrim(RTrim(loc_array[0]));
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
            
//            $('#txtbatchcode')[0].value = "YYY";
            deleteRow('autocompleteTable');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
        }
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "PendingAttendanceEntryReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=PendingAttendanceRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
            $('#wait').show();
//            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
               // data: "{}",
                data: "{BatchCode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected')[0].text + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "PendingAttendanceEntryReport.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {

                                addTableRow('#autocompleteTable', msg);
                                $('#wait').hide();
                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlyear').focus();
                                });
                            }
                        }

                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function fngetdataOnBatchCodeEnter() {
            debugger;
            var split_batchcode = $('#txtbatchcode')[0].value.split('|');
            var split_batch_value = split_batchcode[0];
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + split_batch_value + "'}",
                url: "PendingAttendanceEntryReport.aspx/GetFeeReceiptOnBatchcodeEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                deleteRow('autocompleteTable');
                                addTableRow('#autocompleteTable', msg);
                                //enable download button
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
//                                    $('#ddlyear').focus();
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                // tds += createcheckBox(count, "_" + count);
                                tds += "</td>";

                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                //                            if($("#txtbatchcode")[0].value.length <=3)
                                //                            {
                                //                                tds += "<td style='width:5%;' align='left'>";
                                //                                tds += msg.d[z].BatchCode;
                                //                                tds += "</td>";
                                //                            }
                                //                                break;
                                tds += "<td style='width:5%;'align='center' >";
                                if (z == 0)
                                    tds += msg.d[z].BatchCode;
                                else
                                    if (msg.d[z].BatchCode != msg.d[z - 1].BatchCode)
                                        tds += msg.d[z].BatchCode;
                                    else
                                        tds += "-";
                                tds += "</td>";
                                break;

                            case 2:

                                tds += "<td style='width:20%;'align='center' >";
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

                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].SelfMobile;
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].SelfMobile + "' enableviewstate='true' />"
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Date + '<span style="color:red;"> To </span>' + msg.d[z].StuAddress;
                                tds += "</td>";
                                break;

                            //                            case 4: 
                            //                              tds += "<td style='width:5%;'align='center' >"; 
                            //                              tds += msg.d[z].Date; '<span>TO </span>' 
                            //                               tds += "</td>"; 
                            //                               break; 

                            //                           case 5: 
                            //                               tds += "<td style='width:5%;'align='center' >"; 
                            //                               tds += msg.d[z].Date; 
                            //                               tds += "</td>"; 
                            //                               break; 


                            //                           case 5: 
                            //                               tds += "<td style='width:5%;'align='center' >"; 
                            //                               if (z == 0) 
                            //                                   tds += msg.d[z].BatchCode; 
                            //                               else 
                            //                                   if (msg.d[z].BatchCode != msg.d[z - 1].BatchCode) 
                            //                                       tds += msg.d[z].BatchCode; 
                            //                                   else 
                            //                                       tds += "-"; 
                            //                               tds += "</td>"; 
                            //                               break;  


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

          

//            function addmobile(tableID, isCheck) {
//                try {
//                    var table = document.getElementById(tableID);
//                    var rowCount = table.rows.length;
//                    var phn = "";
//                    for (var i = 1; i < rowCount; i++) {
//                        var row = table.rows[i];
//                        if (isCheck == 1) {
//                            var chkbox = row.cells[0].childNodes[0];
//                            if (null != chkbox && true == chkbox.checked) {
//                                var array = chkbox.id.split("_");
//                                var phnid = "#hiddenphn_" + array[1];
//                                var phoneno = $(phnid)[0].value;
//                                if (phn == "")
//                                    phn = phoneno;
//                                else {
//                                    if (phoneno != "0")
//                                        phn = phn + "," + phoneno;
//                                }
//                                //  phn=phn+"|"+
//                                //  table.addmobile(i);
//                                // rowCount--;
//                                // i--;
//                            }
//                        }
//                        //else {
//                        //    table.addmobile(i);
//                        //rowCount--;
//                        //  i--;
//                        // }
//                    }
//                    if (phn == "" || phn == "0") {
//                        jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
//                        });
//                    }
//                    else {
//                        $.ajax({
//                            type: "POST",
//                            url: "PendingAttendanceEntryReport.aspx/addTOSessionMobile",
//                            data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
//                            contentType: "application/json; charset=utf-8",
//                            dataType: "json",
//                            success: function (msg) {
//                                if (msg.d[0] == "100")
//                                    jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
//                                    });
//                                else
//                                    fnGetPage();
//                                //   window.open("../SMS/Send_SMS.aspx");
//                            },
//                            error: function () {
//                                jAlert('Loading Error', 'Error Message', function (r) {
//                                });
//                            }
//                        });
//                        //replace text
//                        // CheckCellValue(tableID);
//                    }

//                } catch (e) {
//                    alert(e);
//                }
//            }



            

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
                                    //  phn=phn+"|"+
                                    //  table.addmobile(i);
                                    // rowCount--;
                                    // i--;
                                }
                            }
                        }
                        //else {
                        //    table.addmobile(i);
                        //rowCount--;
                        //  i--;
                        // }
                    }
                    email = LTrim(RTrim(email));
                    //  if (email != "" || email != "0")
                    if (email == "" || email == "0") {
                        jAlert('PLEASE SELECT STUDENT!!', 'ERROR MESSAGE', function (r) {
                        });
                    }
                    else {
                        $.ajax({
                            type: "POST",
                            url: "PendingAttendanceEntryReport.aspx/addTOSession",
                            data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                if (msg.d[0] == "100") {
                                    jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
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
            };
        }
        //bind year
//        function BindAcadmicYear() {
//            $.ajax({
//                type: "POST",
//                //    url: "../MasterPage/Default.aspx/GetAcadmicYear",
//                url: "PendingAttendanceEntryReport.aspx/GetAcadmicYear",
//                data: "{}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    if (msg != "null" && msg != null) {
//                        if (msg.d != "null" && msg.d != null) {
//                            if (msg.d.length > 0) {
//                                $('#ddlyear').get(0).options.length = 0;
//                                //  $('#ddlyear').get(0).options[0] = new Option("Select", "-1");
//                                $.each(msg.d, function (index, item) {
//                                    $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);
//                                });
//                                $('#ddlyear').bind("change", function () {
//                                    $('#txtbatchcode')[0].value = "YYY";
//                                    //$('#autocompleteTable').hide();
//                                    deleteRow('autocompleteTable');
//                                    $('#txtstudent').focus();
//                                })

//                                for (var i = 0; i < msg.d.length; i++) {
//                                    if (msg.d[i].Isselected) {
//                                        $('#ddlyear').val(msg.d[i].ID);
//                                    }
//                                }
//                            }
//                        }
//                    }
//                },
//                error: function (msg) {
//                    alert(msg.d);
//                    document.body.style.cursor = "default";
//                }
//            });
//        }
//        function fnChnageCheckbox() {

//            $('#countries option').prop('selected', true);
        //        }





        function addmobile(tableID, isCheck) {
            debugger;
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
                                if (phoneno != "0" || LTrim(RTrim(phoneno)) != "" || phoneno != null || phoneno != '' || phoneno.length > 9)
                                    phn = phn + "," + phoneno;
                            }
                        }
                    }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "StudentList.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();

                            //window.open("../SMS/Send_SMS.aspx");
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

        function fnGetPage() {
            debugger;
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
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

          


    </script>

     <a data-fancybox-type="iframe" id="A1" class="fancybox" style="display: none;"
        href="../SMS/SMS_EMAIL/Single_MAIL.aspx"></a><a data-fancybox-type="iframe" id="A2"
            class="fancybox" style="display: none;" href="../SMS/SMS_EMAIL/Single_SMS.aspx">
        </a>

    <input type="hidden" value="Reports" class="pageHead" />
   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Report>>Pending Attendance Entry Report </span>
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/SMS_EMAIL/Single_SMS.aspx"></a><a data-fancybox-type="iframe" id="myfancymail"
            class="fancybox" style="display: none;" href="../SMS/SMS_EMAIL/Single_MAIL.aspx">
        </a>
    <a href="#" class="goto-to-bottom" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-down fa-4x"></i></a>
    <div class="RightColumn" id="testparent">
        <table class="data-table" width="90%" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="4" valign="middle" style="height: 10px;">
                </td>
            </tr>
            <tr>

       <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
               
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 145px; text-align: right;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td align="left">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                 <td class="Label" align="right" style="width: 30%;    display: none;">
                    class Teacher&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtteacher"  style="width: 140px;    display: none;"  class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                
                 <td class="Label" align="right" style="width: 30%;    display: none;">
                    Last Attendence Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtpreDate"  style="width: 140px;    display: none;"  class="form-control input-sm" />
                </td>
            </tr>
            
             
           
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="btn btn-github" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="btn btn-github" id="btndownload" value="Excel" type="button" disabled="disabled"
                        onclick="window.location='Downloadfile.aspx?Heading=Pending Fee Register&column=3'" />
                      <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location='../Reports/FeePendingRegister.aspx'" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 2%;"  align="center";>
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td style="width: 3%;color: blue; font-weight: bold; font-size: small;" align="center">
                    SR NO
                </td>
          <td style="width: 6%;color: blue; font-weight: bold; font-size: small;" align="center">
                    BATCH
                </td>
                 <td style="width: 8%;color: blue; font-weight: bold; font-size: small;" align="center">
                    TEACHER NAME
                </td>
                <td style="width: 6%;color: blue; font-weight: bold; font-size: small;" align="center">
                    CONTACT NO.
                </td>
               
           
                <td style="width: 8%;color: blue; font-weight: bold; font-size: small;" align="center">
                    DATES
                </td>
                       </tr>
        </table>
                <div id="test">
        </div>
    </div>
     <div >
            <table style="width: 120%;">
                <tr>
                    <td  align="right" style="width: 40%;">
                        <input class="btn btn-github" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                            onclick="addmobile('autocompleteTable',1);" />
                        <%--onclick="addmobile('autocompleteTable',1);"--%>
                    </td>
                    <td style="padding-left:1%;">
                        <input class="btn btn-danger" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                            type="button" onclick="addemail('autocompleteTable',1);" />
                    </td>
                </tr>
            </table>
        </div>
    
    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>
    <a href="#" class="back-to-top" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-up fa-4x"></i></a>

</asp:Content>

