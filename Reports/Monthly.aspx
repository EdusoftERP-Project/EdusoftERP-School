<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Monthly.aspx.cs" Inherits="Reports_Monthly" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            debugger;
            //getyear();
            //            
            $('#wait').hide();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#preprimary').hide();
            $('#primary').hide();
            $('#getjrcollege').hide();
            $('#total').hide();
            $('#tdcash').empty();
            $('#tdcheque').empty();
            $('#tdtotal').empty();
            $('#secondary').hide();
            $('#kindergarden').hide();
            $("#txtstartdate")[0].value = fngetDate();

//            var d = new Date();
//            var n = d.getFullYear();
//            $("#txtyear")[0].value = n;

            $("#txtenddate")[0].value = ""; // fngetDate();
            fngetbatchcode("3");
          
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
            $("#txtstartdate").blur(function () {
                if ($("#txtstartdate")[0].value == "") {
                    jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                        $("#txtstartdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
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
                        $(FieldName).focus();
                    });
                }
            }
        }


        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "Monthly.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            $("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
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
        function ClearForm() {
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            deleteRow('autocompleteTable');
            deleteRow('Table2');
            $('#btnaddmobile').hide();
            $('#btnaddemail').hide();
            deleteRow('Table3');
            $('#Table2').hide();
            $('#Table3').hide();
            $('#tabletotal').hide();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }

        function ShowmodaldialogueBox() {
            $('#wait').show();
            var data = "";
            var url = "";
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                data = "{}";
                url = "Monthly.aspx/ViewFile1";
                $('#wait').hide();
            }
            else {
                data = "{}";
                url = "Monthly.aspx/ViewFile";
            }
            window.open('../reports/ReportViewer.aspx?FileName=Monthly_RRReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            $('#wait').hide();
        }



        function fndownload() {
            debugger;
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                window.location = 'Downloadfile.aspx?Heading= Monthly &Name=MonthlyCollection &BatchId=' + $('#ddlbatch option:selected').text() + ' &ClassID=' + $('#ddlclass option:selected').val() + '  &Division=' + $('#ddldivision option:selected').text() + '&month=' + $('#trmonth option:selected').val() + '&year=' + $('#ddlyear option:selected').text() + ' ';
            }
            else {

                window.location = 'Downloadfile.aspx?Heading= Monthly &Name=MonthlyCollection &BatchId=' + $('#ddlbatch option:selected').text() + ' &ClassID=' + $('#ddlclass option:selected').val() + '  &Division=' + $('#ddldivision option:selected').text() + '&month=' + $('#trmonth option:selected').val() + '&year=' + $('#ddlyear option:selected').text() + ' ';             

             }
           
        }




//        function fndownload() {
//          if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
//                window.location = 'Monthly.aspx?Heading= Monthly &Name=Monthly &BatchId=' + $('#ddlbatch option:selected').text() + ''; // For ALL Batches
//            }
//            else
//                window.location = 'Monthly.aspx?Heading=Monthly &Name=Monthly';
//        }

//        }
//        function ShowmodaldialogueBox() {
// 
//            var data = "";
//            var url = "";
//            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
//                data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}";
//                url = "Monthly.aspx/ViewFile1";
//            }
//            else {
//                data = "{}";
//                url = "Monthly.aspx/ViewFile";
//            }
//            $.ajax({
//                type: "POST",
//                url: url,
//                data:data,
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function () {
//                    window.open('../reports/ReportViewer.aspx?FileName=DatewisedailycollectionRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
//                },
//                error: function () {
//                    // alert(msg.d);
//                    $('#btndownload').attr('disabled', 'disabled');
//                    $('#btnview').attr('disabled', 'disabled');
//                }
//            });
        //        }

        function getyear() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Monthly.aspx/getyear",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                  
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlyear').children('option').remove();
                        $("#ddlyear").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            //$("#ddlclassteacher").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            $("#ddlyear").append("<option>" + msg.d[i].BatchCode + "</option>");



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


        function fngetdata() {
            $('#wait').show();
            debugger;
        
            deleteRow('autocompleteTable');
  
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "',month:'" + $('#trmonth option:selected').val() + "',year:'" + $('#ddlyear option:selected').text() + "'}",
                url: "Monthly.aspx/GetMonthly",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                                    preprimary(1);
                                    primary(2);
                                    secondary(3);
                                   // kindergarden(4);
                                     getjrcollege(5);
                                     final();
                                    //$('#tabletotal').hide();
                                    $('#btnview').prop('disabled', null);
                                    $('#btndownload').prop('disabled', null);
                                    $('#wait').hide();
                                }
                                else {

                                    addTableRow('#autocompleteTable', msg);
                                    $('#tabletotal').hide();
                                    $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
                                    $('#preprimary').hide();
                                    $('#primary').hide();
                                    $('#secondary').hide();
                                    $('#kindergarden').hide();
                                    $('#getjrcollege').hide();
                                    
                                    $('#total').hide();
                                    // fngetdataofRefund();
                                    //enable download button
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                    $('#wait').hide();
                                }


                            } else {

                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there..', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                    
                                });
                            }
                        }
                        else {

                            $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML = "";

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                            jAlert('Record is not there..', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                                
                            });
                        }
                    }
                },

                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();

                }
            });

        }
        function fngetdataofRefund() {
            debugger;
            deleteRow('Table2');
            $('#Table2').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "Monthly.aspx/GetRefundAmountDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#Table2').show();
                                addTableRow('#Table2', msg);
                                $('#Table3').hide();
                                $('#tdrefundamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
                            }
                            else {
                                $('#Table2').hide();
                                $('#Table3').hide();
                                $('#tdrefundamount')[0].innerHTML = "";
                            }
                        }
                        else {
                            $('#Table2').hide();
                            $('#Table3').hide();
                            $('#tdrefundamount')[0].innerHTML = "";
                        }
                    }
                    else {
                        $('#Table2').hide();
                        $('#Table3').hide();
                        $('#tdrefundamount')[0].innerHTML = "";
                    }
                },
                error: function () {
                    alert('Error occured while getting refund details');
                    $('#Table2').hide();
                    $('#Table3').hide();
                    $('#tdrefundamount')[0].innerHTML = "";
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].AdmissionFee;
                                tds += "</td>";

                                break;
                            case 3:
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].TermFee1;
                                tds += "</td>";
                                break;
                            case 4:
                                debugger;
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].monthfee;
                                tds += "</td>";
                                break;


                            case 5:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].UniformFee; // +".00";
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].bookfees; // +".00";
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].calenderfee; // +".00";
                                tds += "</td>";
                                break;

//                            case 8:
//                                tds += "<td style='width:5px;' align='right' >";
//                                 // +".00";
//                                tds += "</td>";
//                                break;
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" 
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI) + ".00</b>";
                            tds += "</td>";
                            break; 
                        case 3:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandMonth) + ".00</b>"; 
                            tds += "</td>";
                            break;


                        case 4:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandUniform) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandBook) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer) + ".00</b>";
                            tds += "</td>";
                            break;

//                        case 7:
//                            tds += "<td style='width:5%;'align='Right' >";
//                            tds += "<b>" + (msg.d[msg.d.length - 1].alltotal) + ".00</b>";
//                            tds += "</td>";
//                            break;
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
                            tds += "<td style='font-weight:bold;' colspan='7' align='center'>GRAND TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].alltotal) + ".00</b>";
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

        function addTableRowpreprimary(jQtable, msg) {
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].AdmissionFee;
                                tds += "</td>";

                                break;
                            case 3:
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].TermFee1;
                                tds += "</td>";
                                break;
                            case 4:
                                debugger;
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].monthfee;
                                tds += "</td>";
                                break;


                            case 5:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].UniformFee; // +".00";
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].bookfees; // +".00";
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].calenderfee; // +".00";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandMonth) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandUniform) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandBook) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer) + ".00</b>";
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
                            tds += "<td style='font-weight:bold;' colspan='7' align='center'>GRAND TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].alltotal) + ".00</b>";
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

        function addTableRowjrcollege(jQtable, msg) {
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].AdmissionFee;
                                tds += "</td>";

                                break;
                            case 3:
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].TermFee1;
                                tds += "</td>";
                                break;
                            case 4:
                                debugger;
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].monthfee;
                                tds += "</td>";
                                break;


                            case 5:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].UniformFee; // +".00";
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].bookfees; // +".00";
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].calenderfee; // +".00";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandMonth) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandUniform) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandBook) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer) + ".00</b>";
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
                            tds += "<td style='font-weight:bold;' colspan='7' align='center'>GRAND TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].alltotal) + ".00</b>";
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
        function addTableRowprimary(jQtable, msg) {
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].AdmissionFee;
                                tds += "</td>";

                                break;
                            case 3:
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].TermFee1;
                                tds += "</td>";
                                break;
                            case 4:
                                debugger;
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].monthfee;
                                tds += "</td>";
                                break;


                            case 5:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].UniformFee; // +".00";
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].bookfees; // +".00";
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].calenderfee; // +".00";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandMonth) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandUniform) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandBook) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer) + ".00</b>";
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
                            tds += "<td style='font-weight:bold;' colspan='7' align='center'>GRAND TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].alltotal) + ".00</b>";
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

//            jQtable.each(function () {
//                var $table = $(this);
//                var n = $('tr:last td', this).length + 1;
//                var tds;
//                if (((count) % 2) === 0)
//                    tds = "<tr class='odd'>";
//                else
//                    tds = "<tr class='even'>";
//                for (var i = 0; i < n; i++) {
//                    switch (i) {
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
//                            break;
//                        case 2:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee);
//                            tds += "</td>";
//                            break;
//                    }
//                }
//                tds += '</tr>';
//                if ($('tbody', this).length > 0) {
//                    $('tbody', this).append(tds);
//                }
//                else {
//                    $(this).append(tds);
//                }
//            });
//        }

        function addTableRowsecondary(jQtable, msg) {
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].AdmissionFee;
                                tds += "</td>";

                                break;
                            case 3:
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].TermFee1;
                                tds += "</td>";
                                break;
                            case 4:
                                debugger;
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].monthfee;
                                tds += "</td>";
                                break;


                            case 5:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].UniformFee; // +".00";
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].bookfees; // +".00";
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].calenderfee; // +".00";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandMonth) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandUniform) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandBook) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer) + ".00</b>";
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
                            tds += "<td style='font-weight:bold;' colspan='7' align='center'>GRAND TOTAL&emsp;&nbsp;"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].alltotal) + ".00</b>";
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
//            jQtable.each(function () {
//                var $table = $(this);
//                var n = $('tr:last td', this).length + 1;
//                var tds;
//                if (((count) % 2) === 0)
//                    tds = "<tr class='odd'>";
//                else
//                    tds = "<tr class='even'>";
//                for (var i = 0; i < n; i++) {
//                    switch (i) {
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
//                            break;
//                        case 2:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee);
//                            tds += "</td>";
//                            break;
//                    }
//                }
//                tds += '</tr>';
//                if ($('tbody', this).length > 0) {
//                    $('tbody', this).append(tds);
//                }
//                else {
//                    $(this).append(tds);
//                }
//            });
//        }


        function preprimary(chk) {
            debugger;
           // deleteRow('preprimary');
            $.ajax({
                type: "POST",
                url: "Monthly.aspx/getpreprimary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',month:'" + $('#trmonth option:selected').val() + "',year:'" + $('#ddlyear option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#preprimary').show();
                        $('#autocompleteTable').hide();
                       // $('#preprimary').show();
                        $('#total').show();
                        addTableRowpreprimary('#preprimary', msg);

                        // deleteRow('preprimary');
                    }
                    else {
                         deleteRow('preprimary');
                        $('#preprimary').hide();
                    }
                },
                error: function (msg) {
                    deleteRow('preprimary');
                }
            });
        }



        function final() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Monthly.aspx/GetMonthly1",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "',month:'" + $('#trmonth option:selected').val() + "' ,year:'" + $('#ddlyear option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        //Assignvalue(msg.d[0]);

                        $('#tdcash')[0].innerHTML = (msg.d[msg.d.length - 1].TotalFee);
                        $('#tdcheque')[0].innerHTML = (msg.d[msg.d.length - 1].TotalFee);
                        $('#tdtotal')[0].innerHTML = (msg.d[msg.d.length - 1].TotalFee);

                    }
                    else {
                       // $('#tdtotal')[0].innerHTML = (msg.d[msg.d.length - 1].TotalFee);
                    }
                },
                error: function (msg) {
                    //deleteRow('preprimary');
                }
            });
        }
   
        function primary(chk) {
            $.ajax({
                type: "POST",
                url: "Monthly.aspx/getprimary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',month:'" + $('#trmonth option:selected').val() + "',year:'" + $('#ddlyear option:selected').text() + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#primary').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowprimary('#primary', msg);
                        //deleteRow('primary');
                    }
                    else {
                        $('#primary').hide();
                        deleteRow('primary');
                    }
                },
                error: function (msg) {
                    deleteRow('primary');
                 }
            });
        }
        function getjrcollege(chk) {
            debugger;
            $.ajax({
                type: "POST",
                url: "Monthly.aspx/getjrcollege",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',month:'" + $('#trmonth option:selected').val() + "',year:'" + $('#ddlyear option:selected').text() + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#getjrcollege').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowjrcollege('#getjrcollege', msg);
                        //deleteRow('primary');
                    }
                    else {
                        $('#getjrcollege').hide();
                        deleteRow('getjrcollege');
                    }
                },
                error: function (msg) {
                    deleteRow('getjrcollege');
                }
            });
        }
        function secondary(chk) {
            debugger;
            $.ajax({
                type: "POST",
                url: "Monthly.aspx/getsecondary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',month:'" + $('#trmonth option:selected').val() + "',year:'" + $('#ddlyear option:selected').text() + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#secondary').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowsecondary('#secondary', msg);
                        //deleteRow('secondary');
                    }
                    else {
                        $('#secondary').hide();
                        deleteRow('secondary');
                    }
                },
                error: function (msg) {
                    deleteRow('secondary');
                }
            });
        }
        function kindergarden(chk) {
            debugger;
            $.ajax({
                type: "POST",
                url: "Monthly.aspx/getkinder",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#kindergarden').show();
                        $('#autocompleteTable').hide();
                        $('#total').show();
                        addTableRowkindergarden('#kindergarden', msg);
                        //deleteRow('kindergarden');
                    }
                    else {
                        $('#kindergarden').hide();
                        deleteRow('kindergarden');
                    }
                },
                error: function (msg) {
                    deleteRow('kindergarden');
                }
            });
        }


        function addTableRowkindergarden(jQtable, msg) {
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
//                            case 0:
//                                tds += "<td style='width:5px;'align='center'>";
//                                tds += z + 1;
//                                tds += "</td>";
//                                break;

//                            case 1:
//                                tds += "<td style='width:60px;' align='left' >";
//                                tds += msg.d[z].Name;
//                                tds += "</td>";
//                                break;
//                            case 2:
//                                tds += "<td style='width:5px;' align='left' >";
//                                tds += msg.d[z].RollNumber;
//                                tds += "</td>";
//                                break;
//                            case 3:
//                                tds += "<td style='width:10px;'align='left' >";
//                                tds += msg.d[z].strClass;
//                                tds += "</td>";
//                                break;
//                            case 4:
//                                tds += "<td style='width:9px;'align='left' >";
//                                tds += msg.d[z].ReceiptNo;
//                                tds += "</td>";
//                                break;
//                            case 5:
//                                tds += "<td style='width:10px;'align='left' >";
//                                if (msg.d[z].Remarks == "Admission")
//                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
//                                else
//                                    tds += msg.d[z].Remarks;
//                                tds += "</td>";
//                                break;
//                            case 6:
//                                tds += "<td style='width:8px;'align='left' >";
//                                tds += msg.d[z].Date;
//                                tds += "</td>";
//                                break;
//                            case 7:
//                                tds += "<td style='width:8px;'align='left' >";
//                                tds += msg.d[z].Source;
//                                tds += "</td>";
//                                break;
////                            case 8:
////                                tds += "<td style='width:8px;'align='left' >";
////                                tds += msg.d[z].Mother_Office_Address;
////                                tds += "</td>";
////                                break;
//                            case 8:
//                                tds += "<td style='width:8px;' align='right' >";
//                                tds += msg.d[z].Address; // +".00";
//                                tds += "</td>";
//                                break;
//                            case 9:
//                                tds += "<td style='width:5px;' align='right' >";
//                                tds += msg.d[z].PaidFee + ".00";
//                                tds += "</td>";
//                                break;

                           case 0:
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
//                            case 2:
//                                tds += "<td style='width:5px;' align='left' >";
//                                tds += msg.d[z].ReceiptNo;
//                                tds += "</td>";
//                                break;
//                            case 3:
//                                tds += "<td style='width:10px;'align='left' >";
//                                tds += msg.d[z].Name;
//                                tds += "</td>";
//                                break;
//                            case 4:
//                                tds += "<td style='width:9px;'align='left' >";
//                                tds += msg.d[z].strClass;
//                                tds += "</td>";
//                                break;
//                            case 5:
//                                tds += "<td style='width:9px;'align='left' >";
//                                tds += msg.d[z].GRNumber;
//                                tds += "</td>";
//                                break;
//                            case 6:
//                                tds += "<td style='width:9px;'align='left' >";
//                                tds += msg.d[z].Source;
//                                tds += "</td>";
//                                break;
                            case 2:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].AdmissionFee;
                                tds += "</td>";

                                break;
                            case 3:
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].TermFee1;
                                tds += "</td>";
                                break;
                            case 4:
                                debugger;
                                tds += "<td style='width:8px;'align='right' >";
                                tds += msg.d[z].monthfee;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].calenderfee; // +".00";
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].GrandIDCard; // +".00";
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].OtherFee; // +".00";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" 
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].ExamFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].TermFee) + ".00</b>";
                            tds += "</td>";
                            break; 
                        case 3:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].TutionFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].UniformFee) + ".00</b>";
                            tds += "</td>";
                            break;
                         case 5:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].bookfees) + ".00</b>";
                            tds += "</td>";
                            break;
                         case 6:
                            tds += "<td style='width:5%;'align='Right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandOther) + ".00</b>";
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
           
//            jQtable.each(function () {
//                var $table = $(this);
//                var n = $('tr:last td', this).length + 1;
//                var tds;
//                if (((count) % 2) === 0)
//                    tds = "<tr class='odd'>";
//                else
//                    tds = "<tr class='even'>";
//                for (var i = 0; i < n; i++) {
//                    switch (i) {
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
//                            break;
//                        case 2:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee);
//                            tds += "</td>";
//                            break;
//                    }
//                }
//                tds += '</tr>';
//                if ($('tbody', this).length > 0) {
//                    $('tbody', this).append(tds);
//                }
//                else {
//                    $(this).append(tds);
//                }
//            });
      //  }
        function fngetdataexcel() {
            debugger;
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                window.location = 'Monthly.aspx?Heading= Monthly &Name=Monthly &BatchId=' + $('#ddlbatch option:selected').text() + ''; // For ALL Batches
            }
            else
                window.location = 'Monthly.aspx?Heading=Monthly &Name=Monthly';
        }

    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Monthly  </span>
     <div class="header" style="background-color: #060613; color: FloralWhite; padding-left: 5%;">
       <input type="radio" value="2" id="Radio5" class="inputRadio"    onclick="window.open('DailyCollectionSectionWise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        Receipt Wise Daily Collection 
  <input type="radio" value="1" id="rbtnew"  class="inputRadio"  onclick="window.open('Dailycollection.aspx','_self');"name="Chknewupdate" />&nbsp;&nbsp;Daily Collection&nbsp;&nbsp;
  <input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked" onclick="window.open('Monthly.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Monthly Collection

<input type="radio" value="2"
                id="Radio1" class="inputRadio" style=" display:none;"  onclick="window.open('DailyCollectionAudit.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp;
                <%-- Daily Collection Audit --%>
                <input type="radio" value="2"
                id="Radio2" class="inputRadio"  onclick="window.open('Datewisedailycollection.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Date wise Daily Collection 

                  <input type="radio" value="2"
                id="Radio3" class="inputRadio"  onclick="window.open('Dailyuserwise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; User wise Daily Collection 


       
 </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    <%--Start--%> Date
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 20%; display:none;">
                  <%-- End Date--%> &nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px; display:none;" onblur="DoBlur(this);"
                        class="form-control input-sm"  />
                </td>
           </tr>
           <tr id="trmonth" >
                <td class="Label col-sm-1" align="right">
                    Month&nbsp;&nbsp;
                </td>
                <td align="left" class="col-sm-1" >
                    <select id="ddlmonth" style="width: 145px;">
                        <option value="0">Select</option>
                        <option value="1">January</option>
                        <option value="2">February</option>
                        <option value="3">March</option>
                        <option value="4">April</option>
                        <option value="5">May</option>
                        <option value="6">June</option>
                        <option value="7">July</option>
                        <option value="8">August</option>
                        <option value="9">September</option>
                        <option value="10">October</option>
                        <option value="11">November</option>
                        <option value="12">December</option>
                    </select>
                </td>
                   <td class="Label" align="right" style="width: 20%;">
                    Year
                </td>
               <td align="left">
                    <select id="ddlyear" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                        <option value="1">2019</option>
                        <option value="2">2018</option>
                        <option value="4">2017</option>
                        <option value="5">2016</option>
                        <option value="6">2015</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Section
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 30%;">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="fndownload();"
                        disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
      <%--  <p style="padding-left: 85px; font-weight: bold;">
            Fee = Tuition/Computer/Term-II/Exam/Installment</p>--%>
        <table id="autocompleteTable" align="center" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;"> 
                    <b>Sr No</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
               <%-- <td style="width: 5%; text-align: center;">
                    <b>Receiptno</b>
                </td>
                 <td style="width: 10%; text-align: center;">
                    <b>NAME</b>
                </td>
                 <td style="width: 5%; text-align: center;">
                    <b>STD</b>
                </td>
                <td style="width: 5%; text-align: center;">
                    <b>GR NO</b>
                </td>
                <td style="width: 8%;  text-align: center;">
                    <b>Payment</b>
                </td>--%>
                <%-- <td style="width: 5px; text-align: center;">
                    <b>DIVISION</b>
                </td>--%>
             
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Admission fess</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Term fee </b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Tuition fee</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Uniform fees</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Book fees</b>
                </td>
                 <%--  <td style="width: 10px; text-align: center;">
                    <b>Month</b>
                </td>--%>
                 <%--<td style="width: 5px;" align="center">
                    <b>Activity </b>
                </td>--%>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Computer fees</b>
                </td>
              <%--  <td style="width: 10px; text-align: center; color:#2A11CB ;">
                    <b>Total Amount</b>
                </td>--%>
             <%--   <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>BUS</b>
                </td>--%>
                 
                
            </tr>
        </table>
        <table style="display: none; float: right;" id="tabletotal">
            <tr>
                <td style="padding-right: 0.5cm; font-weight: bold; color:#2A11CB ;" class="Label">style="color:#2A11CB ;
                    TOTAL AMOUNT :-
                </td>
                <td style="padding-right: 2cm; font-weight: bold" class="Label" id="tdamount">
                </td>
            </tr>
        </table>
        <table id="Table2" class="data-table" align="center" style="width: 100%; display: none;">
           <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Receiptno</b>
                </td>
                 <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>NAME</b>
                </td>
                 <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>STD</b>
                </td>
              
                 <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>DIVISION</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Admission fess</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Term fee </b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Tuition fee</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Uniform fees</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Book fees</b>
                </td>
                 <%--  <td style="width: 10px; text-align: center;">
                    <b>Month</b>
                </td>--%>
                 <td style="width: 5px;color:#2A11CB ;" align="center">
                    <b>Activity </b>
                </td>
                <td style="width: 10px; text-align: center; color:#2A11CB ;">
                    <b>Total Amount</b>
                </td>
                
                <%--<td style="width: 10px;">
                   <b> Acadmic Year</b>
                </td>--%>
            </tr>
        </table>
        <table style="display: none; float: right;" id="Table3">
            <tr>
                <td style="padding-right: 0.5cm; font-weight: bold; color:#2A11CB ;" class="Label">
                    TOTAL REFUNDED AMOUNT :-
                </td>
                <td style="padding-right: 2cm; font-weight: bold" class="Label" id="tdrefundamount">
                </td>
            </tr>
        </table>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
    <div>
      <table id="kindergarden" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="13" style="background-color: #D6E5F5;">
                    <strong>KINDERGARDEN</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%; text-align: center;">
                    <b>Date</b>
                </td>
               <%-- <td style="width: 5px; text-align: center;">
                    <b>Receiptno</b>
                </td>
                 <td style="width: 5px; text-align: center;">
                    <b>NAME</b>
                </td>
                 <td style="width: 5px; text-align: center;">
                    <b>STD</b>
                </td>
                 <td style="width: 10px; text-align: center;">
                    <b>GR NO</b>
                </td>
                 <td style="width: 10px;">
                    <b>Payment</b>
                </td>--%>
               <%--  <td style="width: 5px; text-align: center;">
                    <b>DIVISION</b>
                </td>--%>
                <td style="width: 10px; text-align: center;">
                    <b>Admission fess</b>
                </td>
                <td style="width: 8%; text-align: center;">
                    <b>Term fee </b>
                </td>
                <td style="width: 10px; text-align: center;">
                    <b>Tuition fee</b>
                </td>
                <td style="width: 8px; text-align: center;">
                    <b>Uniform fees</b>
                </td>
                <td style="width: 10px; text-align: center;">
                    <b>Book fees</b>
                </td>
                 <%--  <td style="width: 10px; text-align: center;">
                    <b>Month</b>
                </td>--%>
                 <td style="width: 5px;" align="center">
                    <b>Activity </b>
                </td>
               <%-- <td style="width: 10px; text-align: center;">
                    <b>Total Amount</b>
                </td>--%>
                 
            </tr>
        </table>
        <br />
        <table id="preprimary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="13" style="background-color: #D6E5F5;">
                    <strong>PRE-PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Admission fess</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Term fee </b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Tuition fee</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Uniform fees</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Book fees</b>
                </td>
                 <%--  <td style="width: 10px; text-align: center;">
                    <b>Month</b>
                </td>--%>
                 <td style="width: 5px; color:#2A11CB ;" align="center">
                    <b>Computer fees</b>
                </td>
                <%--<td style="width: 10px; text-align: center;">
                    <b>Total Amount</b>
                </td>--%>
                 
                
            </tr>
        </table>
        <br />
        <table id="primary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="13" style="background-color: #D6E5F5;">
                    <strong>PRIMARY</strong>
                </td>
            </tr>
          <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
               <%-- <td style="width: 5px; text-align: center;">
                    <b>Receiptno</b>
                </td>
                 <td style="width: 5px; text-align: center;">
                    <b>NAME</b>
                </td>
                 <td style="width: 5px; text-align: center;">
                    <b>STD</b>
                </td>
                 <td style="width: 10px; text-align: center;">
                    <b>GR NO</b>
                </td>
                  <td style="width: 10px;">
                    <b>Payment</b>
                </td>--%>
                <%-- <td style="width: 5px; text-align: center;">
                    <b>DIVISION</b>
                </td>--%>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Admission fess</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Term fee </b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Tuition fee</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Uniform fees</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Book fees</b>
                </td>
                 <%--  <td style="width: 10px; text-align: center;">
                    <b>Month</b>
                </td>--%>
                <%-- <td style="width: 5px;" align="center">
                    <b>Activity </b>
                </td>--%>
                   <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Computer fees</b>
                </td>
               <%-- <td style="width: 10px; text-align: center;">
                    <b>Total Amount</b>
                </td>--%>
                
                
            </tr>
        </table>
                <br />
        <table id="secondary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="13" style="background-color: #D6E5F5;">
                    <strong>SECONDARY</strong>
                </td>
            </tr>
           <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
               <%-- <td style="width: 5px; text-align: center;">
                    <b>Receiptno</b>
                </td>
                 <td style="width: 5px; text-align: center;">
                    <b>NAME</b>
                </td>
                 <td style="width: 5px; text-align: center;">
                    <b>STD</b>
                </td>
                 <td style="width: 10px; text-align: center;">
                    <b>GR NO</b>
                </td>
                 <td style="width: 10px;">
                    <b>Payment</b>
                </td>--%>
               <%--  <td style="width: 5px; text-align: center;">
                    <b>DIVISION</b>
                </td>--%>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Admission fess</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Term fee </b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Tuition fee</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Uniform fees</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Book fees</b>
                </td>
                 <%--  <td style="width: 10px; text-align: center;">
                    <b>Month</b>
                </td>--%>
                 <td style="width: 5px; color:#2A11CB ;" align="center">
                   <b>Computer fees</b>
                </td>
               <%-- <td style="width: 10px; text-align: center;">
                    <b>Total Amount</b>
                </td>--%>
                 
                
            </tr>
        </table>
                <br />
        <table id="getjrcollege" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="13" style="background-color: #D6E5F5;">
                    <strong>Jr.College</strong>
                </td>
            </tr>
          <tr>
                <td style="width: 5%; text-align: center; color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%; text-align: center; color:#2A11CB ;">
                    <b>Date</b>
                </td>

                <td style="width: 10px; text-align: center; color:#2A11CB ;">
                    <b>Admission fess</b>
                </td>
                <td style="width: 8%; text-align: center; color:#2A11CB ;">
                    <b>Term fee </b>
                </td>
                <td style="width: 10px; text-align: center; color:#2A11CB ;">
                    <b>Tuition fee</b>
                </td>
                <td style="width: 8px; text-align: center; color:#2A11CB ;">
                    <b>Uniform fees</b>
                </td>
                <td style="width: 10px; text-align: center; color:#2A11CB ;">
                    <b>Book fees</b>
                </td>

                   <td style="width: 10px; text-align: center;color:#2A11CB ;">
                  <b>Computer fees</b>
                </td>

                
                
            </tr>
        </table>

         <table id="total" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>TOTAL</strong>
                </td>
            </tr>
      <tr>
      <td colspan="5" align="right" style='font-weight:bold;'>TOTAL</td><td colspan="2" id="tdcash" align="left"  style='font-weight:bold;'></td>
   <%--  <td colspan="1" align="right" style='font-weight:bold;'>CHEQUE</td><td colspan="2" id="tdcheque" align="left"  style='font-weight:bold;color:#2A11CB ;'></td>
      <td  align="right" style='font-weight:bold;'>TOTAL</td><td id="tdtotal" align="left" style='font-weight:bold;></td>--%>
      </tr>
        </table>




                
    </div>
       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>