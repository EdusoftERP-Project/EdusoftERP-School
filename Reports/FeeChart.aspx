<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="FeeChart.aspx.cs" Inherits="Reports_FeeChart"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
        debugger;
            //            onclickMenu(32);
             $('#preprimary').hide();
            $('#primary').hide();
             $('#total').hide();
            $('#secondary').hide();
            $('#kindergarden').hide();
            $('#tdcash').empty();
            $('#tdcheque').empty();
            $('#tdtotal').empty();
            $('#td1').empty();
            $('#td2').empty();
            var array;
            array = new Array("A", "B", "C", "D");
            $('#ddlbatch').val("0");
            fngetbatchcode("1");
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
           
            $('#ddlbatch').bind('change', function () {
                deleteRow('autocompleteTable');
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            autocomplete($('#txtdivision'), array);
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("YYY", "0");
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });
            ClearForm();
        });
        function fngetStudentCode(control) {
        debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:10,surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#tdstudent')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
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
        function validateDate(FromDate, FieldName) {
        debugger;

            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function ClearForm() {
        debugger;

            $('#txtstudent')[0].value = "YYY";
            $('#tdstudent')[0].innerHTML = "";
            $('#ddlbatch').val("0");
            $('#btnaddmobile').hide();
            $('#btnaddemail').hide();
            deleteRow('autocompleteTable');
            
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#ddldivision').get(0).options.length = 0
            $('#ddldivision').get(0).options[0] = new Option("Select", "0");
        }
        function ShowmodaldialogueBox() {
            
            debugger;
            var data = "";
            var url = "";
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                data = "{student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',pament:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url = "FeeChart.aspx/ViewFile1";
            }
            else {
                data = "{pament:'" + $('input[name="Chknewupdate"]:checked').val() + "'}";
                url = "FeeChart.aspx/ViewFile";
            }

            $('#wait').show();
            $.ajax({
                type: "POST",
                url: url,
                data:data,
               // url: "FeeChart.aspx/ViewFile1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=FeechartRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }


        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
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


        function fngetdata() {          
            debugger;
        //    $('#btnsubmit').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', null);
            $('#btndownload').attr('disabled', null);
            if ($('#ddlbatch option:selected').val() == "0" || $('#ddlbatch option:selected').val().toUpperCase() == "SELECT")
            {
                jAlert('Please Select Section ', 'Information Message', function (r)
                {
                    $('#ddlbatch').focus();
                 });
                 return;
            }
            $('#wait').show();
            deleteRow('autocompleteTable');
            deleteRow('kindergarden');
            deleteRow('secondary');
            deleteRow('primary');
            deleteRow('preprimary');
            
            $.ajax
            ({
                type: "POST",
                data: "{student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',pament:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "FeeChart.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select" && $('#txtstudent')[0].value=="YYY") {
                                    preprimary(1);
                                    primary(2);
                                    secondary(3);
                                    kindergarden(4);
                                    final();
//                                    $('#btnsubmit').attr('disabled', 'disabled');
                                    $('#tabletotal').hide();  // 
                                    $('#wait').hide();
                                    $('#btndownload').attr('disabled', null);
                                    $('#btnview').attr('disabled', null);
                                    $('#btnview').attr('disabled', null);
                                    $('#wait').hide();
                                }
                                else {

                                    addTableRow('#autocompleteTable', msg);
                                    $('#wait').hide();
                                    $('#tabletotal').hide();
                                    //$('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
                                    $('#preprimary').hide();
                                    $('#primary').hide();
                                    $('#secondary').hide();
                                    $('#kindergarden').hide();
                                    $('#total').hide();
                                    $('#wait').hide();
                                    $('#btndownload').attr('disabled', null);
                                    $('#btnview').attr('disabled', null);
                                    //jAlert('Record is not there.', 'Information Message', function (r) {
                                        $('#txtstartdate').focus();
                                        $('#wait').hide();
                                   // });
                                }
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                    document.body.style.cursor = "default";
                                    $('#wait').hide();
                                });
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#ddlbatch').focus();
                                document.body.style.cursor = "default";
                                $('#wait').hide();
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
        function final() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "FeeChart.aspx/GetFeeReceipt",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        //Assignvalue(msg.d[0]);

                        $('#tdcash')[0].innerHTML = (msg.d[msg.d.length - 1].GrandTotal);
                        $('#tdcheque')[0].innerHTML = (msg.d[msg.d.length - 1].GrandPaid);
                        $('#tdtotal')[0].innerHTML = (msg.d[msg.d.length - 1].LibraryFee);
                        $('#td1')[0].innerHTML = (msg.d[msg.d.length - 1].GrandDiscount);
                        $('#td2')[0].innerHTML = (msg.d[msg.d.length - 1].GrandBalance);
                        $('#wait').hide();

                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#ddlbatch').focus();
                            document.body.style.cursor = "default";
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    deleteRow('pre-primary');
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

           // for (var z = 0; z < msg.d.length; z++)
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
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

                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].RollNumber;
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].RollNumber
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 4:
                                if (msg.d[z].BranchName == "True") {
                                    tds += "<td style='width:20%; color:red;' align='left' >";
                                    if (z == 0) {
                                        tds += msg.d[z].Name + ' (Cancelled)';
                                    }
                                    else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                        tds += msg.d[z].Name + ' (Cancelled)';
                                    }
                                    else
                                        tds += "-";
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:20%;'align='left' >";
                                    if (z == 0) {
                                        tds += msg.d[z].Name;
                                    }
                                    else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                        tds += msg.d[z].Name;
                                    }
                                    else
                                        tds += "-";
                                    tds += "</td>";
                                }
                                break;


                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
                                if (z == 0) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='right' >";
                                tds += parseFloat(msg.d[z].PaidFee) + ".00";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].LateFee + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "RTE";
                                else if (parseInt(msg.d[z].RollNumber1) == "2")
                                    tds += parseFloat(msg.d[z].DiscountFee) + "%";
                                else
                                    tds += parseFloat(msg.d[z].DiscountFee) + ".00";
                                tds += "</td>";
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].ConcessionNo;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:7%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "0.00";
                                else
                                    tds += parseFloat(msg.d[z].balanceamount) + ".00";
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
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].DanceFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].MisFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].audiovisualfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].calenderfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td colspan='2' style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].monthfee) + ".00</b>";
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
         debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length-1;
                jQtable.each(function () {
                    debugger;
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
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].Name
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].Name
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].RollNumber;
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].RollNumber
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
                                if (z == 0) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='right' >";
                                tds += parseFloat(msg.d[z].PaidFee) + ".00";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].LateFee + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "RTE";
                                else if (parseInt(msg.d[z].RollNumber1) == "2")
                                    tds += parseFloat(msg.d[z].DiscountFee) + "%";
                                else
                                    tds += parseFloat(msg.d[z].DiscountFee) + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:7%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "0.00";
                                else
                                    tds += parseFloat(msg.d[z].balanceamount) + ".00";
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
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].DanceFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].MisFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].audiovisualfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].calenderfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].monthfee) + ".00</b>";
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
        function addTableRowpreprimary(jQtable, msg) {

debugger;
//            $('#btnaddmobile').css('display', 'inline');
//            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length-1;
                jQtable.each(function () {
                    debugger;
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
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].Name
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].Name
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].RollNumber;
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].RollNumber
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
                                if (z == 0) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='right' >";
                                tds += parseFloat(msg.d[z].PaidFee) + ".00";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].LateFee + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "RTE";
                                else if (parseInt(msg.d[z].RollNumber1) == "2")
                                    tds += parseFloat(msg.d[z].DiscountFee) + "%";
                                else
                                    tds += parseFloat(msg.d[z].DiscountFee) + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:7%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "0.00";
                                else
                                    tds += parseFloat(msg.d[z].balanceamount) + ".00";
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
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].DanceFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].MisFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].audiovisualfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].calenderfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].monthfee) + ".00</b>";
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
         
        function addTableRowsecondary(jQtable, msg) {
        debugger;
//            $('#btnaddmobile').css('display', 'inline');
//            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length-1;
                jQtable.each(function () {
                    debugger;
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
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].Name
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].Name
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].RollNumber;
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].RollNumber
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
                                if (z == 0) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='right' >";
                                tds += parseFloat(msg.d[z].PaidFee) + ".00";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].LateFee + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "RTE";
                                else if (parseInt(msg.d[z].RollNumber1) == "2")
                                    tds += parseFloat(msg.d[z].DiscountFee) + "%";
                                else
                                    tds += parseFloat(msg.d[z].DiscountFee) + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:7%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "0.00";
                                else
                                    tds += parseFloat(msg.d[z].balanceamount) + ".00";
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
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].DanceFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].MisFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].audiovisualfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].calenderfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].monthfee) + ".00</b>";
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
        function addTableRowkindergarden(jQtable, msg) { 
        debugger;

//            $('#btnaddmobile').css('display', 'inline');
//            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length-1;
                jQtable.each(function () {
                    debugger;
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
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].Name
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].Name
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z == 0) {
                                    tds += msg.d[z].RollNumber;
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].RollNumber
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
                                if (z == 0) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else if (msg.d[z].Name != msg.d[z - 1].Name) {
                                    tds += msg.d[z].TotalFee + ".00";
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='right' >";
                                tds += parseFloat(msg.d[z].PaidFee) + ".00";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='right'>";
                                tds += msg.d[z].LateFee + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "RTE";
                                else if (parseInt(msg.d[z].RollNumber1) == "2")
                                    tds += parseFloat(msg.d[z].DiscountFee) + "%";
                                else
                                    tds += parseFloat(msg.d[z].DiscountFee) + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:7%;' align='right' >";
                                if (parseInt(msg.d[z].num) == "1")
                                    tds += "0.00";
                                else
                                    tds += parseFloat(msg.d[z].balanceamount) + ".00";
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
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].DanceFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].MisFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].audiovisualfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].calenderfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].monthfee) + ".00</b>";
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

         function primary(chk) {
             debugger;
             $('#wait').show();
            $.ajax({
                type: "POST",
                url: "FeeChart.aspx/getprimary",
                //data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',pament:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "null" && msg.d != null) {
                        $('#primary').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowpreprimary('#primary', msg);
                        $('#wait').hide();
                        //deleteRow('primary');
                    }
                    else {
                        $('#primary').hide();
                        deleteRow('primary');
                        $('#wait').hide();
                    }
                },
                error: function (msg) {
                    deleteRow('primary');
                    $('#wait').hide();
                 }
            });
        }
         
         function secondary(chk) {
             $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "FeeChart.aspx/getsecondary",
               // data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',pament:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "null" && msg.d != null) {
                        $('#secondary').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowsecondary('#secondary', msg);
                        $('#wait').hide();
                        //deleteRow('secondary');
                    }
                    else {
                        $('#secondary').hide();
                        deleteRow('secondary');
                        $('#wait').hide();
                    }
                },
                error: function (msg) {
                    deleteRow('secondary');
                    $('#wait').hide();
                }
            });
        }


         function preprimary(chk) {
             debugger;
             $('#wait').show();
            $.ajax({
                type: "POST",
                //url: "Dailycollection.aspx/getpreprimary",
                data: "{student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',pament:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "FeeChart.aspx/getpreprimary",
                //data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "null" && msg.d != null)
                    {
                        if (msg.d.length > 0)
                        {
                            $('#preprimary').show();
                            $('#autocompleteTable').hide();
                            $('#total').show();
                            addTableRowpreprimary('#preprimary', msg);
                            $('#wait').hide();
                            // deleteRow('preprimary');
                        }                                                                  
                    else {
                        deleteRow('preprimary');
                        $('#preprimary').hide();
                        $('#wait').hide();
                    }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#ddlbatch').focus();
                            document.body.style.cursor = "default";
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    deleteRow('preprimary');
                    $('#wait').hide();
                }
            });
        }
         
        
        function kindergarden(chk) {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "FeeChart.aspx/getkinder",
               // data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',pament:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "null" && msg.d != null) {
                        $('#kindergarden').show();
                        $('#autocompleteTable').hide();
                        $('#total').show();
                        addTableRowkindergarden('#kindergarden', msg);
                        $('#wait').hide();
                        //deleteRow('kindergarden');
                    }
                    else {
                        $('#kindergarden').hide();
                        deleteRow('kindergarden');
                        $('#wait').hide();
                    }
                },
                error: function (msg) {
                    deleteRow('kindergarden');
                    $('#wait').hide();
                }
            });
        } 


        function deleteRow(tableID) {
        debugger;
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
       
       function fngetexcel() {
            debugger;
         
                window.location = 'FeeChart.aspx?Heading=SummaryReport&Name=Summary Report';
            
        }     
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Reports >> Summary Report</span>--%>
<%--    <div class="header" style="padding-left: 38%; background-color: #060613">
    </div>--%>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <%--<tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="display:none;" />
                </td>
                <td class="Label" align="right" style="width: 20%;display:none;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="display:none;"/>
                </td>
            </tr>--%>
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
               
                <td class="Label" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
           
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 15%;">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option>YYY</option>
                    </select>
                </td>
          
                <td class="Label" align="right" style="width: 15%;">
                    For Student&nbsp;&nbsp;
                </td>
                <td style="width: 35%;">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width: 140px" />
                </td>
               
            </tr>
             <tr>
                <td colspan="4" align="center" style="height: 10px;">
                <input type="radio" value="1" id="rdall" checked="checked" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />
                &nbsp;&nbsp;ALL&nbsp;&nbsp;
                 <input type="radio" value="2" id="rdpaid" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />
&nbsp;&nbsp;Un-Paid&nbsp;&nbsp;
                <input type="radio" value="3" id="rdunpaid" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;Paid
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" disabled="disabled"
                        onclick="fngetexcel();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
       
                <table id="autocompleteTable" class="data-table" align="center" style="width: 100%;">
                    <tr>
                <td style="width: 5%;color:#2A11CB ;  text-align: left;">
                    <b>Sr No</b>
                </td>
                <td style="width: 8%; color:#2A11CB ; text-align: left;">
                    <b>Student Code</b>
                </td>
                 <td style="width: 5px; color:#2A11CB ; text-align: left;">
                    <b>Standard/Div</b>
                </td>
                 <td style="width: 10px;color:#2A11CB ;  text-align: left;">
                    <b>Roll No</b>
                </td>
                <td style="width: 20%; color:#2A11CB ; text-align: left;">
                    <b>Student Name</b>
                </td>
               
               
                
                <td style="width: 10px; color:#2A11CB ; text-align: right;">
                    <b>Total Amount</b>
                </td>
                <td style="width: 8px;color:#2A11CB ;  text-align: right;">
                    <b>Paid Fee</b>
                </td>
                <td style="width: 10px; color:#2A11CB ; text-align: right;">
                    <b>Late Fee</b>
                </td>
                 
                <td style="width: 10px;color:#2A11CB ; text-align: right;"">
                    <b>Concession Fee</b>
                </td>
                         <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Concession Reasons</b>
                </td>
                <td style="width: 10px;color:#2A11CB ;  text-align: right;"">
                   <b> Balance Fee</b>
                </td>
            </tr>
                </table>
            </tr>
        </table>
    </div>
    <div>
      
        <table id="preprimary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>PRE-PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; color:#2A11CB ; text-align: center;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; color:#2A11CB ; text-align: center;">
                    <b> Student Name</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;  text-align: center;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Roll No</b>
                </td>
                <td style="width: 8%; color:#2A11CB ; text-align: center;">
                    <b>Student Code</b>
                </td>
                <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Total Amount</b>
                </td>
                <td style="width: 8px; color:#2A11CB ; text-align: center;">
                    <b>Paid Fee</b>
                </td>
                <td style="width: 10px;color:#2A11CB ;  text-align: center;">
                    <b>Late Fee</b>
                </td>
                 
                <td style="width: 10px;color:#2A11CB ; text-align: center;"">
                    <b>Concession</b>
                </td>
                 <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Concession Reasons</b>
                </td>
                <td style="width: 10px;color:#2A11CB ; text-align: center;"">
                   <b> Balance</b>
                </td>
            </tr>
        </table>
        <br />
        <table id="primary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; color:#2A11CB ; text-align: center;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; color:#2A11CB ; text-align: center;">
                    <b> Student Name</b>
                </td>
                <td style="width: 5px; color:#2A11CB ; text-align: center;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Roll No</b>
                </td>
                <td style="width: 8%;color:#2A11CB ;  text-align: center;">
                    <b>Student Code</b>
                </td>
                <td style="width: 10px;color:#2A11CB ;  text-align: center;">
                    <b>Total Amount</b>
                </td>
                <td style="width: 8px;color:#2A11CB ;  text-align: center;">
                    <b>Paid Fee</b>
                </td>
                <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Late Fee</b>
                </td>
                 
                <td style="width: 10px;color:#2A11CB ;  text-align: center;">
                    <b>Concession</b>
                </td>
                 <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Concession Reasons</b>
                </td>
                <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Balance</b>
                </td>
            </tr>
        </table>
                <br />
        <table id="secondary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>SECONDARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%;color:#2A11CB ; text-align: center;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%;color:#2A11CB ; text-align: center;">
                    <b>Student Name</b>
                </td>
                <td style="width: 5px;color:#2A11CB ; text-align: center;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px;color:#2A11CB ; text-align: center;">
                    <b>Roll No</b>
                </td>
                <td style="width: 8%; color:#2A11CB ;text-align: center;">
                    <b>Student Code</b>
                </td>
                <td style="width: 10px;color:#2A11CB ; text-align: center;">
                    <b>Total Fee</b>
                </td>
                <td style="width: 8px;color:#2A11CB ; text-align: center;">
                    <b>Paid Fee</b>
                </td>
                <td style="width: 10px;color:#2A11CB ; text-align: center;">
                    <b> Late  Fee</b>
                </td>
                 
                <td style="width: 10px; color:#2A11CB ;text-align: center;">
                    <b>Concession</b>
                </td>
                 <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Concession Reasons</b>
                </td>
                <td style="width: 10px; color:#2A11CB ;text-align: center;">
                    <b>Balance</b>
                </td>
            </tr>
        </table>
        <br />
        <table id="kindergarden" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>JR. COLLEGE</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%;color:#2A11CB ;  text-align: center;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; color:#2A11CB ; text-align: center;">
                    <b> Student Name</b>
                </td>
                <td style="width: 5px; color:#2A11CB ; text-align: center;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px;color:#2A11CB ;  text-align: center;">
                    <b>Roll No</b>
                </td>
                <td style="width: 8%;color:#2A11CB ;  text-align: center;">
                    <b>Studdent Code</b>
                </td>
                <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Total Amount</b>
                </td>
                <td style="width: 8px; color:#2A11CB ; text-align: center;">
                    <b>Paid Fee</b>
                </td>
                <td style="width: 10px;color:#2A11CB ;  text-align: center;">
                    <b>Late Fee</b>
                </td>
                
                <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Concession</b>
                </td>
                 <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>Concession Reasons</b>
                </td>
                <td style="width: 10px;color:#2A11CB ;  text-align: center;">
                    <b>Balance</b>
                </td>
            </tr>
        </table>
        <br />
           <table id="total" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong><span style="color:Red; font-weight:bold;"> TOTAL</span></strong>
                </td>
            </tr>
      <tr>
      <td colspan="1" align="right" style='font-weight:bold;'>TOTAL AMOUNT</td><td colspan="1" id="tdcash" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>PAID FEE</td><td colspan="1" id="tdcheque" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>LATE FEE</td><td colspan="1" id="tdtotal" align="left" style='font-weight:bold;'></td>
        <td colspan="1" align="right" style='font-weight:bold;'>Concession</td><td colspan="1" id="td1" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>BALANCE</td><td colspan="1" id="td2" align="left" style='font-weight:bold;'></td>
      </tr>
        </table>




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
   <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
