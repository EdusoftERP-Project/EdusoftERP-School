<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EnquiryStudentList.aspx.cs" Inherits="ENQUIRY_EnquiryStudentList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css" />
<script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js"></script>

<script type="text/javascript" language="javascript">
    var currentPage = 1;
    var pageSize = 12;
    var allRecords = [];

    $(document).ready(function () {

        $("#txtStartDate").val(fngetDate());
        $("#txtEndDate").val(fngetDate());

        // 1. Initialize datepicker WITHOUT the mask plugin
        $("#txtStartDate").datepicker({
            dateFormat: "dd/mm/yy",
            changeMonth: true,
            changeYear: true,
            maxDate: null,
            onSelect: function (selectedDate) {
                $("#txtStartDate").datepicker("option", "minDate", selectedDate);
            }
        });
        $("#txtEndDate").datepicker({
            dateFormat: "dd/mm/yy",
            changeMonth: true,
            changeYear: true,
            maxDate: null,
            onSelect: function (selectedDate) {
                $("#txtEndDate").datepicker("option", "minDate", selectedDate);
            }
        });

        // 2. Auto-format typed input — strips slashes, adds them back on the fly
        $("#txtStartDate, #txtEndDate").on("input", function () {
            var val = $(this).val().replace(/\D/g, ""); // strip all non-digits
            var formatted = "";

            if (val.length >= 1) formatted = val.substring(0, 2);
            if (val.length >= 3) formatted += "/" + val.substring(2, 4);
            if (val.length >= 5) formatted += "/" + val.substring(4, 8);

            $(this).val(formatted);
        });

        // 3. On blur, validate and correct any partial/invalid dates
        $("#txtStartDate, #txtEndDate").on("blur", function () {
            var val = $(this).val();
            if (val === "" || val === "dd/mm/yyyy") return;

            var parts = val.split("/");
            if (parts.length === 3 && parts[2].length === 4) {
                try {
                    // Try parsing — this triggers datepicker's built-in validation
                    $.datepicker.parseDate("dd/mm/yy", val);
                } catch (e) {
                    $(this).val(""); // Clear if invalid date
                }
            }
        });

    });

    function fnGetExistingdetails() {


        $.ajax({
            type: "post",
            url: "EnquiryStudentList.aspx/GetExistingDetails",
            data: "{startdate:'" + $('#txtStartDate')[0].value + "',enddate:'" + $('#txtEndDate')[0].value + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg != "null" && msg != null && msg.d != "null" && msg.d != null) {
                    if (msg.d.length > 0) {
                        allRecords = msg.d;
                        currentPage = 1;
                        renderTablePage(currentPage);
                        $('#autocompleteTable').show();
                        $('#btnview').attr('disabled', null);
                    } else {
                        jAlert('Record not found.', 'Information Message', function (r) { });
                    }
                }
            },
            error: function (msg) {
                alert("Error");
                $('#table2').hide();
                $('#txtdate').focus();
            }
        });
    }

    function deleteRow(tableID) {
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            for (var i = rowCount - 1; i > 0; i--) {
                table.deleteRow(i);
            }
        }
        catch (e) {
            alert(e);
        }
    }

    function renderTablePage(page) {
        deleteRow('autocompleteTable');

        var start = (page - 1) * pageSize;
        var end = Math.min(start + pageSize, allRecords.length);

        for (var i = start; i < end; i++) {
            addTableRow('#autocompleteTable', allRecords[i], i + 1);
        }

        renderPager();
    }

    function addTableRow(jQtable, rowData, srno) {
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        var tds = "";
        var count = srno;

        if ((count % 2) === 0)
            tds = "<tr class='odd'>";
        else
            tds = "<tr class='even'>";

        tds += "<td style='width:5%;' align='left'>" + count + "</td>";
        tds += "<td style='width:7%;' align='left'>" + rowData.EnqDate + "</td>";
        tds += "<td style='width:8%;' align='left'>" + rowData.EnyStuName + "</td>";
        tds += "<td style='width:8%;' align='left'>" + rowData.Stu_Surname + "</td>";
        tds += "<td style='width:5%;' align='left'>" + rowData.Gender + "</td>";
        tds += "<td style='width:5%;' align='left'>" + rowData.Stdand + "</td>";
        tds += "<td style='width:8%;' align='left'>" + rowData.StuDob + "</td>";
        tds += "<td style='width:2%;' align='left'>" + rowData.StuAge + "</td>";
        tds += "<td style='width:8%;' align='left'>" + rowData.ParentName + "</td>";
        tds += "<td style='width:8%;' align='left'>" + rowData.ContactNo + "</td>";
        tds += "<td style='width:8%;' align='left'>" + rowData.StuAddress + "</td>";
        tds += "<td style='width:8%;' align='left'>" + rowData.Reference + "</td>";
        tds += "<td style='width:15%;' align='left'>" + rowData.StuComment + "</td>";
        tds += "<td style='width:5%;' align='left'><span style='font-weight:bold; color:" +(rowData.Confirm == "Admission" ? "green" :rowData.Confirm == "Rejected" ? "red" :"blue") + ";'>" +rowData.Confirm +"</span></td>";
        tds += "</tr>";

        if ($('tbody', table).length > 0) {
            $('tbody', table).append(tds);
        } else {
            $(table).append(tds);
        }
    }

    function renderPager() {
        var totalPages = Math.ceil(allRecords.length / pageSize);
        var pagerHtml = "";

        for (var i = 1; i <= totalPages; i++) {
            var pg = (i < 10 ? "0" + i : i);
            pagerHtml += "<span style='cursor:pointer; margin:0 5px; padding:3px 8px; border:1px solid #999;' " +
                "onclick='goToPage(" + i + ")'>" + "(" + pg + ")" + "</span>";
        }

        $('#pageNoDiv').html(pagerHtml);
    }

    function goToPage(page) {
        currentPage = page;
        renderTablePage(currentPage);
    }

    function OnRadioClick() {
        $('#txtStartDate')[0].value = "";
        $('#txtEndDate')[0].value = "";
        $('#autocompleteTable')[0].value = "";
    }

    function clearrecords() {
        $('#txtStartDate')[0].value = "";
        $('#txtEndDate')[0].value = "";
        allRecords = [];
        $('#pageNoDiv').html('');
        deleteRow('autocompleteTable');
        $('#autocompleteTable').hide();
    }

    function ShowmodaldialogueBox() {
        $.ajax({
            type: "POST",
            url: "EnquiryStudentList.aspx/ViewFile",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function () {
                window.open('../reports/ReportViewer.aspx?FileName=EnquiryStudentList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                $('#btnsubmit').attr('disabled', 'disabled');
                $('#btnview').attr('disabled', 'disabled');
            },
            error: function () {
                $('#btndownload').attr('disabled', 'disabled');
                $('#btnview').attr('disabled', 'disabled');
                $('#btnsubmit').attr('disabled', 'disabled');
            }
        });
    }
</script>

<table style="width: 100%;" class="table table-bordered" id="tableAddition" align="center" border="0">
    <tr>
        <td style="vertical-align: middle; text-align: right; width: 120px;">
            From Date :
        </td>
        <td style="vertical-align: middle; text-align: right; width:15%;">
            <input type="text" class="form-control input-sm" style="width: 120px;" id="txtStartDate" placeholder="DD/MM/YYYY" />
        </td>
        <td style="vertical-align: middle; text-align: right; width:10%;">
            To Date :
        </td>
        <td style="vertical-align: middle; text-align: right; width:50px;">
            <input type="text" class="form-control input-sm" style="width: 120px;" id="txtEndDate" placeholder="DD/MM/YYYY" />
        </td>
    </tr>
    <tr>
        <td colspan="4" align="center">
            <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGetExistingdetails();" />
            <input class="button" id="btnview" value="Display" type="button" disabled="disabled" onclick="ShowmodaldialogueBox();" />
            <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="clearrecords();" />
            <input class="btn btn-info" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
        </td>
    </tr>
</table>

<table style="width: 100%; display:none;" class="table table-bordered" id="autocompleteTable" align="center" border="0">
    <thead>
        <tr>
            <td style="font-weight:bold; color:Blue;">Sr.No</td>
            <td style="font-weight:bold; color:Blue;">Date</td>
            <td style="font-weight:bold; color:Blue;">Student Name</td>
            <td style="font-weight:bold; color:Blue;">Surname</td>
            <td style="font-weight:bold; color:Blue;">Gender</td>
            <td style="font-weight:bold; color:Blue;">For Class</td>
            <td style="font-weight:bold; color:Blue;">Date of Birth</td>
            <td style="font-weight:bold; color:Blue;">Age</td>
            <td style="font-weight:bold; color:Blue;">Parent Name</td>
            <td style="font-weight:bold; color:Blue;">Contact No</td>
            <td style="font-weight:bold; color:Blue;">Aria</td>
            <td style="font-weight:bold; color:Blue;">Reference</td>
            <td style="font-weight:bold; color:Blue;">Feedback</td>
            <td style="font-weight:bold; color:Blue;">Status</td>
        </tr>
    </thead>
    <tbody></tbody>
</table>

<div id="pageNoDiv" style="text-align:center; margin-top:10px;"></div>

</asp:Content>