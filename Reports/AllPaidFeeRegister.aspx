<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AllPaidFeeRegister.aspx.cs" Inherits="Reports_AllPaidFeeRegister"  %>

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
        .style1
        {
            width: 100%;
        }
    </style>
    <script type="text/javascript" lang="en-us">

        $(document).ready(function () {
            $('#ddlbatch').focus();
            $('#autocompleteTableMonth').hide();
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
            $('#txtapplicant').bind('keyup', function (e) {
                if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                    fngetStudentCode($('#txtapplicant')[0].value);
                }
            });
        });
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                //                url: "../MasterPage/Default.aspx/GetStudentCode",
                //                data: "{isCondition:1}",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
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
        function fngetdata() {
            deleteRow('autocompleteTableMonth');
            deleteRow('autocompleteTableTuition');
            deleteRow('autocompleteTableComputer');
            deleteRow('autocompleteTableBus');
            deleteRow('autocompleteTableDance');
            deleteRow('autocompleteTableTerm');
            deleteRow('autocompleteTableExam');
            var datas = "";
            if ($('input[name="Chknewupdate"]:checked').val() == "9" || $('input[name="Chknewupdate"]:checked').val() == "3" || $('input[name="Chknewupdate"]:checked').val() == "13" || $('input[name="Chknewupdate"]:checked').val() == "4" || $('input[name="Chknewupdate"]:checked').val() == "10" || $('input[name="Chknewupdate"]:checked').val() == "11")
                datas = "AllPaidFeeRegister.aspx/GetFeeDetails";
            else
                datas = "AllPaidFeeRegister.aspx/GetAdmissionReceipt";
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "' , student:'" + $('#txtapplicant')[0].value + "', radio:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: datas,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('input[name="Chknewupdate"]:checked').val() == 9)//Month                                
                                {
                                    $('#autocompleteTableTuition').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableTerm').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autocompleteTableMonth').show();
                                    addTableRowMonth('#autocompleteTableMonth', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 13)//Exam 
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autocompleteTableExam').show();
                                    $('#autocompleteTableTerm').hide();
                                    addTableRowExam('#autocompleteTableExam', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 3)//computer
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autocompleteTableComputer').show();
                                    $('#autocompleteTableTerm').hide();
                                    addTableRowComputer('#autocompleteTableComputer', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 11)//Bus
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#autocompleteTableTerm').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autocompleteTableBus').show();
                                    addTableRowBus('#autocompleteTableBus', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 10)//Dance
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableTerm').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autocompleteTableDance').show();
                                    addTableRowDance('#autocompleteTableDance', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 4)//Term
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autocompleteTableTerm').show();
                                    addTableRowTerm('#autocompleteTableTerm', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 5)//Uniform
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#autoBookTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autoUnifromTable').show();
                                    addTableRowUniform('#autoUnifromTable', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 6)//Book
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autoBookTable').show();
                                    addTableRowBook('#autoBookTable', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 7)//Additional
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#AutoAdditionalTable').show();
                                    addTableRowAdditional('#AutoAdditionalTable', msg);
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == 14)//Other
                                {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autocompleteTableComputer').hide();
                                    $('#autocompleteTableBus').hide();
                                    $('#autocompleteTableDance').hide();
                                    $('#autocompleteTableExam').hide();
                                    $('#autocompleteTableTuition').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').show();
                                    addTableRowOther('#AutoOtherTable', msg);
                                }
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#btnsubmit').attr('disabled', 'disabled');
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#btnaddmobile').css('display', 'inline');
                                $('#btnaddemail').css('display', 'inline');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#ddlbatch').focus();
                                });
                            }
                        }
                        else if ($('input[name="Chknewupdate"]:checked').val() == 3) {

                            jAlert('Computer fee not assign', 'Information Message', function (r) {
                            });
                            return;
                        }
                        else if ($('input[name="Chknewupdate"]:checked').val() == 13) {

                            jAlert('Exam fee not assign', 'Information Message', function (r) {
                            });
                            return;
                        }
                        else if ($('input[name="Chknewupdate"]:checked').val() == 10) {

                            jAlert('&nbsp;&nbsp;&nbsp;&nbsp;Dance master not created or /nStudent not registered for dance.', 'Information Message', function (r) {
                            });
                            return;
                        }
                        else if ($('input[name="Chknewupdate"]:checked').val() == 11) {

                            jAlert('&nbsp;&nbsp;&nbsp;&nbsp;Bus master not created or /nStudent not registered for Bus.', 'Information Message', function (r) {
                            });
                            return;
                        }
                    }
                },
                error: function (msg) {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function addTableRowMonth(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var month = 0, alltuitionfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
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
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            //						case 3:  
                            //						   tds += "<td style='width:10%;'align='left' >";  
                            //							tds += msg.d[z].BatchCode;  
                            //							tds += "</td>";  
                            //							break;  
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //						 case 5:  
                            //							tds += "<td style='width:5%;'align='left' >";  
                            //							tds += msg.d[z].GRNumber;  
                            //							tds += "</td>";  
                            //							break;  
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='right' >";
                                month += parseFloat(msg.d[z].monthfee);
                                tds += parseInt(msg.d[z].monthfee) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
                    //total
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
                        case 6:
                            tds += "<td colspan='6' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td align='right'>";
                            tds += "<b>" + parseInt(month) + ".00</b>";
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
        function addTableRowComputer(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var ComputerFee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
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
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            //						case 3:  
                            //						   tds += "<td style='width:10%;'align='left' >";  
                            //							tds += msg.d[z].BatchCode;  
                            //							tds += "</td>";  
                            //							break;  
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //						 case 5:  
                            //							tds += "<td style='width:5%;'align='left' >";  
                            //							tds += msg.d[z].GRNumber;  
                            //							tds += "</td>";  
                            //							break;  
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].DriverName;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='right' >";
                                ComputerFee += parseFloat(msg.d[z].ComputerFee);
                                tds += parseInt(msg.d[z].ComputerFee) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
                    //total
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
                        case 6:
                            tds += "<td colspan='6' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td align='right'>";
                            tds += "<b>" + parseInt(ComputerFee) + ".00</b>";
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
        function addTableRowExam(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var ComputerFee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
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
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            //						case 3:  
                            //						   tds += "<td style='width:10%;'align='left' >";  
                            //							tds += msg.d[z].BatchCode;  
                            //							tds += "</td>";  
                            //							break;  
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //						 case 5:  
                            //							tds += "<td style='width:5%;'align='left' >";  
                            //							tds += msg.d[z].GRNumber;  
                            //							tds += "</td>";  
                            //							break;  
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='right' >";
                                ComputerFee += parseFloat(msg.d[z].ExamFee);
                                tds += parseInt(msg.d[z].ExamFee) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
                    //total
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
                        case 6:
                            tds += "<td colspan='6' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td align='right'>";
                            tds += "<b>" + parseInt(ComputerFee) + ".00</b>";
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
        function addTableRowBus(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var TotalBusfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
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
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            //						case 3:  
                            //						   tds += "<td style='width:10%;'align='left' >";  
                            //							tds += msg.d[z].BatchCode;  
                            //							tds += "</td>";  
                            //							break;  
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //						 case 5:  
                            //							tds += "<td style='width:5%;'align='left' >";  
                            //							tds += msg.d[z].GRNumber;  
                            //							tds += "</td>";  
                            //							break;  
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].HelperName;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='right' >";
                                TotalBusfee += parseFloat(msg.d[z].Busfee);
                                tds += parseInt(msg.d[z].Busfee) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
                    //total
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
                        case 6:
                            tds += "<td colspan='6' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td align='right'>";
                            tds += "<b>" + parseInt(TotalBusfee) + "</b>";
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
        function addTableRowDance(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var DanceFee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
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
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            //						case 3:  
                            //						   tds += "<td style='width:10%;'align='left' >";  
                            //							tds += msg.d[z].BatchCode;  
                            //							tds += "</td>";  
                            //							break;  
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //						 case 5:  
                            //							tds += "<td style='width:5%;'align='left' >";  
                            //							tds += msg.d[z].GRNumber;  
                            //							tds += "</td>";  
                            //							break;  
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='right' >";
                                DanceFee += parseFloat(msg.d[z].DanceFee);
                                tds += parseInt(msg.d[z].DanceFee) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
                    //total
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
                        case 6:
                            tds += "<td colspan='6' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td align='right'>";
                            tds += "<b>" + parseInt(DanceFee) + ".00</b>";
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
        function addTableRowTerm(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var TermFee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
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
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            //						case 3:  
                            //						   tds += "<td style='width:10%;'align='left' >";  
                            //							tds += msg.d[z].BatchCode;  
                            //							tds += "</td>";  
                            //							break;  
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //						 case 5:  
                            //							tds += "<td style='width:5%;'align='left' >";  
                            //							tds += msg.d[z].GRNumber;  
                            //							tds += "</td>";  
                            //							break;  
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].GrandBook + ".00";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='right' >";
                                TermFee += parseFloat(msg.d[z].GrandComputer);
                                tds += parseInt(msg.d[z].GrandComputer) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
                    //total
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
                        case 6:
                            tds += "<td colspan='6' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td align='right'>";
                            tds += "<b>" + parseInt(TermFee) + ".00</b>";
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
        function addTableRowBook(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var allbookfee = 0, allbookset = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 10;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 9; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:4%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:4%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:13%;'align='left' >";
                                tds += msg.d[z].BookType;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:9%;'align='center' >";
                                allbookset += parseFloat(msg.d[z].NoofBookset);
                                tds += msg.d[z].NoofBookset;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:12%;'align='right' >";
                                allbookfee += parseFloat(msg.d[z].BookFee);
                                tds += parseInt(msg.d[z].BookFee) + ".00";
                                tds += "</td>";
                                break;

                            //                           case 9:  
                            //                                tds += "<td style='width:5%;'align='center' >";  
                            //                                tds += msg.d[z].UserName;  
                            //                                tds += "</td>";  
                            //                                break;                                                         
                        }
                    }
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
                        case 4:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%; font-weight:bold' align='center' >";
                            tds += parseInt(allbookset);
                            tds += "</td>";
                            break;
                        //						case 6:  
                        //							tds += "<td style='width:5%;'align='center' >";  
                        //							tds += "</td>";  
                        //							break;                      
                        case 7:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + parseInt(allbookfee) + ".00</b>";
                            tds += "</td>";
                            break;


                        //						case 8:  
                        //							tds += "<td style='width:5%;'align='center' >";  
                        //							tds += "</td>";  
                        //							break;                                  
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
        function addTableRowUniform(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var alluniformfee = 0, alluniformset = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 10; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].UniformTypeStr;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].size;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >"; //alluniformset
                                alluniformset += parseFloat(msg.d[z].NoofUniformSet);
                                tds += msg.d[z].NoofUniformSet;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='right' >";
                                alluniformfee += parseFloat(msg.d[z].UniformFee);
                                tds += parseInt(msg.d[z].UniformFee) + ".00";
                                tds += "</td>";
                                break;
                            //						   case 9:  
                            //								tds += "<td style='width:5%;'align='center' >";  
                            //								tds += msg.d[z].UserName;  
                            //								tds += "</td>";  
                            //								break;   

                        }
                    }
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
                        case 6:
                            tds += "<td colspan='8' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%; font-weight:bold'align='center' >";
                            tds += parseInt(alluniformset);
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += parseInt(alluniformfee) + ".00";
                            tds += "</td>";
                            break;
                        //						case 8:  
                        //							tds += "<td style='width:5%;'align='center' >";  
                        //							tds += "</td>";  
                        //							break;   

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
        function addTableRowAdditional(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var alladditionalfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 8; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].AdditionalFeeTypeStr;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='right' >";
                                alladditionalfee += parseFloat(msg.d[z].AdditionalFee);
                                tds += (msg.d[z].AdditionalFee) + ".00";
                                tds += "</td>";
                                break;
                            //						   case 8:  
                            //								tds += "<td style='width:5%;'align='center' >";  
                            //								tds += msg.d[z].UserName;  
                            //								tds += "</td>";  
                            //								break;   
                        }
                    }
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
                        case 5:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += parseInt(alladditionalfee) + ".00";
                            tds += "</td>";
                            break;
                        //						case 7:  
                        //							tds += "<td style='width:5%;'align='center' >";  
                        //							tds += "</td>";  
                        //							break;   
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
        function addTableRowOther(jQtable, msg) {
            $('#btnaddemail').show();
            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var allotherfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 8; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].AdditionalFeeTypeStr;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='right' >";
                                allotherfee += parseFloat(msg.d[z].AdditionalFee);
                                tds += (msg.d[z].AdditionalFee) + ".00";
                                tds += "</td>";
                                break;

                            //						    case 8:  
                            //								tds += "<td style='width:5%;'align='center' >";  
                            //								tds += msg.d[z].UserName;  
                            //								tds += "</td>";  
                            //								break;   
                        }
                    }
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
                        case 5:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + parseInt(allotherfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        //						case 7:  
                        //							tds += "<td style='width:5%;'align='center' >";  
                        //							tds += "</td>";  
                        //							break;   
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
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                data: "{feetype:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "AllPaidFeeRegister.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    if ($('input[name="Chknewupdate"]:checked').val() == "3")
                        window.open('../reports/ReportViewer.aspx?FileName=ComputerPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "9")
                        window.open('../reports/ReportViewer.aspx?FileName=TuitionPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "10")
                        window.open('../reports/ReportViewer.aspx?FileName=DancePaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "11")
                        window.open('../reports/ReportViewer.aspx?FileName=BusPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "4")
                        window.open('../reports/ReportViewer.aspx?FileName=TermPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                    else if ($('input[name="Chknewupdate"]:checked').val() == "6")
                        window.open('../reports/ReportViewer.aspx?FileName=BookPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "5")
                        window.open('../reports/ReportViewer.aspx?FileName=UniformPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "7")
                        window.open('../reports/ReportViewer.aspx?FileName=AdditionalPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "14")
                        window.open('../reports/ReportViewer.aspx?FileName=OtherPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "13")
                        window.open('../reports/ReportViewer.aspx?FileName=ExamPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                    //				window.open('../reports/ReportViewer.aspx?FileName=AllFeePaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
        function OnRadioClick(ratio) {
            $('#ddlbatch').focus();
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#btnaddemail').hide();
            fngetbatchcode("3");
            $('#btnaddmobile').hide();
            $('#btnsubmit').attr('disabled', null);
            if (ratio.value == "9") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#rbtexam').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtdance').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                fngetbatchcode("3");
                $('#rbtterm').attr('checked', null);
                $('#rbtother').attr('checked', null);
                deleteRow('autocompleteTableMonth');
                $('#rbtuniform').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtmonth').attr('checked', 'checked');
            }
            if (ratio.value == "4") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#rbtexam').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtdance').attr('checked', null);
                $('#rbtother').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                fngetbatchcode("3");
                $('#rbtbook').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', 'checked');
            }
            if (ratio.value == "2") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#autocompleteTableMonth').hide();
                $('#rbtexam').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                fngetbatchcode("3");
                $('#rbtcomputer').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                $('#rbtdance').attr('checked', null);
                $('#rbtother').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtterm').attr('checked', null);
            }
            if (ratio.value == "3") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#autocompleteTableMonth').hide();
                $('#rbtexam').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                fngetbatchcode("3");
                $('#rbtother').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtdance').attr('checked', null);
                $('#rbtcomputer').attr('checked', 'checked');
            }
            if (ratio.value == "11") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                fngetbatchcode("3");
                $('#ddldivision').val("0");
                $('#autocompleteTableMonth').hide();
                $('#rbtexam').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtdance').attr('checked', null);
                $('#rbtother').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtbus').attr('checked', 'checked');
            }
            if (ratio.value == "10") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                fngetbatchcode("3");
                $('#autocompleteTableMonth').hide();
                $('#rbtexam').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                $('#rbtother').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtdance').attr('checked', 'checked');
            }
            if (ratio.value == "6") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                fngetbatchcode("3");
                $('#autocompleteTableMonth').hide();
                $('#rbtexam').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                $('#rbtother').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtbook').attr('checked', 'checked');
            }
            if (ratio.value == "5") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                fngetbatchcode("3");
                $('#ddldivision').val("0");
                $('#autocompleteTableMonth').hide();
                $('#rbtexam').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtother').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtuniform').attr('checked', 'checked');
            }
            if (ratio.value == "7") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                fngetbatchcode("3");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#autocompleteTableMonth').hide();
                $('#rbtexam').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                $('#rbtother').attr('checked', null);
                $('#rbtadditional').attr('checked', 'checked');
            }
            if (ratio.value == "14") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                fngetbatchcode("3");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#autocompleteTableMonth').hide();
                $('#rbtexam').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtother').attr('checked', 'checked');
            }
            if (ratio.value == "13") {
                $('#ddlbatch').focus();
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                fngetbatchcode("3");
                $('#ddldivision').val("0");
                $('#autocompleteTableExam').hide();
                $('#rbtother').attr('checked', null);
                $('#rbtmonth').attr('checked', null);
                $('#rbtterm').attr('checked', null);
                $('#rbtcomputer').attr('checked', null);
                $('#rbtbus').attr('checked', null);
                $('#rbtbook').attr('checked', null);
                $('#rbtuniform').attr('checked', null);
                $('#rbtadditional').attr('checked', null);
                $('#rbtexam').attr('checked', 'checked');
            }
            deleteRow('autocompleteTableTuition');
            deleteRow('autocompleteTableComputer');
            deleteRow('autocompleteTableBus');
            deleteRow('autocompleteTableDance');
            deleteRow('autocompleteTableTerm');
            deleteRow('autoBookTable');
            deleteRow('autoUnifromTable');
            deleteRow('AutoAdditionalTable');
            deleteRow('AutoOtherTable');
            deleteRow('autocompleteTableExam');
            $('#autocompleteTableExam').hide();
            $('#autoBookTable').hide();
            $('#autoUnifromTable').hide();
            $('#AutoAdditionalTable').hide();
            $('#autocompleteTableMonth').hide();
            $('#AutoOtherTable').hide();
            $('#autocompleteTableTuition').hide();
            $('#autocompleteTableComputer').hide();
            $('#autocompleteTableBus').hide();
            $('#autocompleteTableDance').hide();
            $('#autocompleteTableTerm').hide();
            $('#ddlbatch').focus();
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
        }
        function fnclear() {
            $('#ddlbatch').focus();
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#btnaddemail').hide();
            $('#btnaddmobile').hide();
            $('#txtapplicant')[0].value = "YYY";
            deleteRow('autocompleteTableMonth');
            deleteRow('autocompleteTableExam');
            deleteRow('autocompleteTableTuition');
            deleteRow('autocompleteTableComputer');
            deleteRow('autocompleteTableTerm');
            deleteRow('autocompleteTableBus');
            deleteRow('autocompleteTableDance');
            deleteRow('autoBookTable');
            deleteRow('autoUnifromTable');
            deleteRow('AutoAdditionalTable');
            deleteRow('AutoOtherTable');
            $('#btnaddemail').hide();
            $('#btnaddmobile').hide();
            $('#btnsubmit').prop('disabled', null);
            $('#rbtmonth').prop('checked', 'checked');
        }
        function getdeatils() {
            if ($('input[name="Chknewupdate"]:checked').val() == "3")
                window.location = 'Downloadfile.aspx?Heading=Computer Paid Fee Register&Name=Computer Paid Fee Register';
            else if ($('input[name="Chknewupdate"]:checked').val() == "9")
                window.location = 'Downloadfile.aspx?Heading=Tuition Paid Fee Register&Name=Tuition Paid Fee Register';
            else if ($('input[name="Chknewupdate"]:checked').val() == "10")
                window.location = 'Downloadfile.aspx?Heading=Dance Paid Fee Register&Name=Dance Paid Fee Register';
            else if ($('input[name="Chknewupdate"]:checked').val() == "11")
                window.location = 'Downloadfile.aspx?Heading=Bus Paid Fee Register&Name=Bus Paid Fee Register';
            else if ($('input[name="Chknewupdate"]:checked').val() == "4")
                window.location = 'Downloadfile.aspx?Heading=Term Paid Fee Register&Name=Term Paid Fee Register';

            else if ($('input[name="Chknewupdate"]:checked').val() == "6")
                window.location = 'Downloadfile.aspx?Heading=Book Paid Fee Register&Name=Book Paid Fee Register';
            else if ($('input[name="Chknewupdate"]:checked').val() == "5")
                window.location = 'Downloadfile.aspx?Heading=Uniform Paid Fee Register&Name=Uniform Paid Fee Register';
            else if ($('input[name="Chknewupdate"]:checked').val() == "7")
                window.location = 'Downloadfile.aspx?Heading=Additional Paid Fee Register&Name=Additional Paid Fee Register';
            else if ($('input[name="Chknewupdate"]:checked').val() == "14")
                window.location = 'Downloadfile.aspx?Heading=Other Paid Fee Register&Name=Other Paid Fee Register';
            else if ($('input[name="Chknewupdate"]:checked').val() == "13")
                window.location = 'Downloadfile.aspx?Heading=Exam Paid Fee Register&Name=Exam Paid Fee Register';
        }
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Paid Fee Register </span>
    <%--<div class="header">--%>
    <%--<a href="DailyCollectionRegister1.aspx" > <input type="radio" value="" id="Radio1"  class="inputRadio"
            name="menu" onclick="window.open('DailyCollectionRegister1.aspx','_self');" />&nbsp;&nbsp;ALL&nbsp;&nbsp;</a>
    <a href="AllPaidFeeRegister.aspx" > <input type="radio" value="" id="Radio2" checked="checked" class="inputRadio"
            name="menu" onclick="window.open('AllPaidFeeRegister.aspx','_self');" />&nbsp;&nbsp;INDIVIDUAL&nbsp;&nbsp;</a>--%>
    <%--</div>--%>
    <div class="header" style="padding-left: 5%; background-color: #060613; height: 30px;
        color: #E8FAFA;">
        <table style="font-size: 16px;" class="style1">
            <tr>
                <td>
                    <input type="radio" value="9" id="rbtmonth" checked="checked" class="inputRadio"
                        onclick="OnRadioClick(this);" name="Chknewupdate"  />&nbsp;&nbsp;TUITION&nbsp;&nbsp;
                </td>
                <td>
                    <input type="radio" value="3" id="rbtcomputer" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;COMPUTER&nbsp;&nbsp;
                </td>
                <td>
                    <input type="radio" value="4" id="rbtterm" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;TERM&nbsp;&nbsp;
                </td>
                <td>
                    <input type="radio" value="7" id="rbtadditional" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;ADDITIONAL&nbsp;&nbsp;
                </td>
                <td>
                    <input type="radio" value="14" id="rbtother" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;OTHER&nbsp;&nbsp;
                </td>
                <td>
                    <input type="radio" value="13" id="rbtexam" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;EXAM
                </td>
                <td>
                    <input type="radio" value="6" id="rbtbook" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;BOOK&nbsp;&nbsp;
                </td>
                <td>
                    <input type="radio" value="5" id="rbtuniform" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;UNIFORM&nbsp;&nbsp;
                </td>
                <td>
                    <input type="radio" value="11" id="rbtbus" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />
                &nbsp;&nbsp;BUS&nbsp;&nbsp;
                <td>
                    <input type="radio" value="10" id="rbtdance" class="inputRadio" onclick="OnRadioClick(this);"
                        name="Chknewupdate" />&nbsp;&nbsp;DANCE&nbsp;&nbsp;
                </td>
            </tr>
        </table>
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%" id="table1">
            <tr>
                <td align="right" class="Label" style="width: 359px">
                    Section
                </td>
                <td>
                    <select id="ddlbatch" style="width: 140px;" name="D1">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 359px">
                    Standard
                </td>
                <td>
                    <select id="ddlclass" style="width: 140px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 359px">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 359px; height: 31px;">
                    Student Code
                </td>
                <td style="width: 66px; height: 31px;">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="inputText" style="width: 140px" />
                </td>
                <td id="txtname" align="left" colspan="2" style="height: 31px">
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="getdeatils();"
                        disabled="disabled" />
                    <input type="button" value="Clear" class="button btn-danger" id="btnclear" onclick="fnclear()" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTableMonth" class="data-table" align="center" style="width: 80%;">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;">
                    <b>Code</b>
                </td>
                <td style="width: 20%;">
                    <b>Name</b>
                </td>
                <%--<td style="width: 10%;">
                    BATCH
                </td>--%>
                <td style="width: 10%;">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;">
                    <b>RN</b>
                </td>
                <%--<td style="width: 5%;">
                    GR
                </td>--%>
                <td style="width: 10%;">
                    <b>MONTH</b>
                </td>
                <td style="width: 15%;" align="right">
                    <b>Total Fee Paid</b>
                </td>
                <%--<td style="width: 10%;">
                    UserName
                </td>--%>
            </tr>
        </table>
        <div style="overflow: auto">
            <table id="autocompleteTableTuition" class="data-table" align="center" style="width: 80%;
                display: none">
                <tr>
                    <td style="width: 5%;">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Code</b>
                    </td>
                    <td style="width: 25%;">
                        <b>Name</b>
                    </td>
                    <%--<td style="width: 10%;">
                    BATCH
                </td>--%>
                    <td style="width: 10%;">
                        <b>Standard</b>
                    </td>
                    <td style="width: 5%;">
                        <b>RN</b>
                    </td>
                    <%--<td style="width: 5%;">
                    GR
                </td>--%>
                    <td style="width: 10%;">
                        <b>Tuition</b>
                    </td>
                    <td style="width: 15%;" align="right">
                        <b>Total Fee Paid</b>
                    </td>
                    <%--<td style="width: 45px;">
                    UserName
                </td>--%>
                </tr>
            </table>
        </div>
        <div style="overflow: auto">
            <table id="autocompleteTableComputer" class="data-table" align="center" style="width: 80%;
                display: none">
                <tr>
                    <td style="width: 5%;">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Code</b>
                    </td>
                    <td style="width: 25%;">
                        <b>Name</b>
                    </td>
                    <%--<td style="width: 10%;">
                    BATCH
                </td>--%>
                    <td style="width: 10%;">
                        <b>Standard</b>
                    </td>
                    <td style="width: 5%;">
                        <b>RN</b>
                    </td>
                    <%--<td style="width: 5%;">
                    GR
                </td>--%>
                    <td style="width: 10%;">
                        <b>Computer</b>
                    </td>
                    <td style="width: 15%;" align="right">
                        <b>Total Fee Paid</b>
                    </td>
                    <%-- <td style="width: 45px;">
                    UserName
                </td>--%>
                </tr>
            </table>
        </div>
        <table id="autocompleteTableBus" class="data-table" align="center" style="width: 80%;
            display: none">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;">
                    <b>Code</b>
                </td>
                <td style="width: 25%;">
                    <b>Name</b>
                </td>
                <%--<td style="width: 10%;">
                    BATCH
                </td>--%>
                <td style="width: 10%;">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;">
                    <b>RN</b>
                </td>
                <%-- <td style="width: 5%;">
                    GR
                </td>--%>
                <td style="width: 10%;">
                    <b>Bus</b>
                </td>
                <td style="width: 15%;" align="right">
                    <b>Total Fee Paid</b>
                </td>
                <%--<td style="width: 45px;">
                    UserName
                </td> --%>
            </tr>
        </table>
        <table id="autocompleteTableDance" class="data-table" align="center" style="width: 80%;
            display: none">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;">
                    <b>Code</b>
                </td>
                <td style="width: 25%;">
                    <b>Name</b>
                </td>
                <%--<td style="width: 10%;">
                    BATCH
                </td>--%>
                <td style="width: 10%;">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;">
                    <b>RN</b>
                </td>
                <%--<td style="width: 5%;">
                    GR
                </td>--%>
                <td style="width: 10%;">
                    <b>Dance</b>
                </td>
                <td style="width: 15%;" align="right">
                    <b>Total Fee Paid</b>
                </td>
                <%--<td style="width: 45px;">
                    UserName
                </td> --%>
            </tr>
        </table>
        <table id="autocompleteTableTerm" class="data-table" align="center" style="width: 80%;
            display: none">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5%;">
                    <b>Code</b>
                </td>
                <td style="width: 25%;">
                    <b>Name</b>
                </td>
                <%--<td style="width: 10%;">
                    BATCH
                </td>--%>
                <td style="width: 10%;">
                    <b>Standard</b>
                </td>
                <td style="width: 5%;">
                    <b>RN</b>
                </td>
                <%--<td style="width: 5%;">
                    GR
                </td>--%>
                <td style="width: 10%;">
                    <b>Term-II</b>
                </td>
                <td style="width: 15%;" align="right">
                    <b>Total Fee Paid</b>
                </td>
                <%--<td style="width: 45px;">
                    UserName
                </td> --%>
            </tr>
        </table>

        <table id="autoBookTable" class="data-table" align="center" style="width: 80%; display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 15px;" align="center">
                    <b>Book Type</b>
                </td>
                <td style="width: 5px;" align="center">
                    <b>No. of
                        <br />
                        Book Set</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <%--<td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>
        <table id="autoUnifromTable" class="data-table" align="center" style="width: 80%;
            display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 10px;">
                    <b>Uniform type</b>
                </td>
                <td style="width: 5px;">
                    <b>Size</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <%--<td style="width: 5px;">
                    Username
                </td>--%>
                <td style="width: 5px;">
                    <b>No. of<br />
                        Uniform<br />
                        Set</b>
                </td>
            </tr>
        </table>
        <table id="AutoAdditionalTable" class="data-table" align="center" style="width: 80%;
            display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 5px;">
                    <b>Additional Type</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <%-- <td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>
        <table id="AutoOtherTable" class="data-table" align="center" style="width: 80%; display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 5px;">
                    <b>Other Type</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <%--<td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>

        <table id="autocompleteTableExam" class="data-table" align="center" style="width: 80%;
            display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <%--<td style="width: 5px;">
                    Date
                </td>--%>
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <td style="width: 5px;">
                    <b>Exam</b>
                </td>
                <%--<td style="width: 5px;">
                    Username
                </td>--%>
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
</asp:Content>
