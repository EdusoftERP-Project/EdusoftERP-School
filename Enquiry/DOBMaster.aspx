<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="DOBMaster.aspx.cs"
    Inherits="Master_DOBMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <style type="text/css">
        a { color: #0b5ed7; text-decoration: none; }
        a:hover { color: #084298; text-decoration: underline; }

        .page-title {
            color: maroon;
            font-family: Book Antiqua;
            font-size: medium;
            margin-bottom: 10px;
        }

        .card-box {
            background: #fff;
            border: 1px solid #d9e2ef;
            border-radius: 8px;
            padding: 15px;
            margin-bottom: 15px;
            box-shadow: 0 2px 6px rgba(0,0,0,0.04);
        }

        .section-header {
            background-color: #D6E5F5;
            color: #050D14;
            font-family: Book Antiqua;
            padding: 10px 15px;
            border-radius: 6px;
            margin-bottom: 15px;
            text-align:center;
        }

        .action-link {
            margin: 0 4px;
        }

        .row-flex {
    display: flex;
    gap: 15px;
    flex-wrap: wrap;
}

.form-group-half {
    flex: 1;
    min-width: 20px;
}

.form-group-half label {
    display: block;
    margin-bottom: 5px;
}
    </style>

    <script type="text/javascript">
        $(function () {
            //bindDatepicker('#txtDateFrom');
            //bindDatepicker('#txtDATETO');

            //$("#txtStartDate").val(fngetDate());
            //$("#txtEndDate").val(fngetDate());

            // 1. Initialize datepicker WITHOUT the mask plugin
            debugger;
            $("#txtDateFrom").datepicker({
                dateFormat: "dd/mm/yy",
                changeMonth: true,
                changeYear: true,
                maxDate: null,
                onSelect: function (selectedDate) {
                    $("#txtDateFrom").datepicker("option", "minDate", selectedDate);
                }
            });
            $("#txtDATETO").datepicker({
                dateFormat: "dd/mm/yy",
                changeMonth: true,
                changeYear: true,
                maxDate: null,
                onSelect: function (selectedDate) {
                    $("#txtDATETO").datepicker("option", "minDate", selectedDate);
                }
            });

            // 2. Auto-format typed input — strips slashes, adds them back on the fly
            $("#txtDateFrom, #txtDATETO").on("input", function () {
                var val = $(this).val().replace(/\D/g, ""); // strip all non-digits
                var formatted = "";

                if (val.length >= 1) formatted = val.substring(0, 2);
                if (val.length >= 3) formatted += "/" + val.substring(2, 4);
                if (val.length >= 5) formatted += "/" + val.substring(4, 8);

                $(this).val(formatted);
            });

            // 3. On blur, validate and correct any partial/invalid dates
            $("#txtDateFrom, #txtDATETO").on("blur", function () {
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

            loadSections(function () {
                loadGrid();
            });

            $('#ddlbatch').on('change', function () {
                if ($(this).val() !== "0") {
                    loadStandardsByBatch($('#ddlbatch option:selected').text(), null);
                } else {
                    $('#ddlclass').html('<option value="0">Select</option>');
                }
            });

            clearForm();
            //CheckAccess(parseInt('<%= Request.QueryString["PageId"] %>'));

            
        });

        //function bindDatepicker(selector) {
        //    $(selector).datepicker({
        //        dateFormat: 'dd/mm/yy',
        //        changeMonth: true,
        //        changeYear: true,
        //        yearRange: "1960:2030"
        //    });
        //}

        

        function clearForm() {
            $('#hiddenID').val('');
            $('#ddlbatch').val('0');
            $('#ddlclass').html('<option value="0">Select</option>');
            $('#txtDateFrom').val('');
            $('#txtDATETO').val('');
            $('#btnsubmit').val('Submit');
        }

        function parseDateDDMMYYYY(value) {
            var parts = value.split('/');
            if (parts.length !== 3) return null;

            var d = parseInt(parts[0], 10);
            var m = parseInt(parts[1], 10) - 1;
            var y = parseInt(parts[2], 10);
            var dt = new Date(y, m, d);

            if (dt.getFullYear() !== y || dt.getMonth() !== m || dt.getDate() !== d) return null;
            return dt;
        }

        function saveDOB() {
            var start = $('#txtDateFrom').val().trim();
            var end = $('#txtDATETO').val().trim();
            var batch = $('#ddlbatch').val();
            var standard = $('#ddlclass option:selected').text();
            var id = $('#hiddenID').val();
            var mode = id === '' ? '1' : '2';
            var standardid = $('#ddlclass').val();

            if (batch === "0") {
                jAlert('Please select Section.', 'Alert!', function () { $('#ddlbatch').focus(); });
                return;
            }

            if (standard === "0") {
                jAlert('Please select Standard.', 'Alert!', function () { $('#ddlclass').focus(); });
                return;
            }

            if (!start || !end) {
                jAlert('Please enter both dates.', 'Alert!', function () { $('#txtDateFrom').focus(); });
                return;
            }

            var d1 = parseDateDDMMYYYY(start);
            var d2 = parseDateDDMMYYYY(end);

            if (!d1 || !d2) {
                jAlert('Please enter valid dates.', 'Alert!', function () { $('#txtDateFrom').focus(); });
                return;
            }

            if (d1 >= d2) {
                jAlert('Start date must be less than End date.', 'Alert!');
                return;
            }

            $('#btnsubmit').prop('disabled', true);

            $.ajax({
                type: "POST",
                url: "DOBMaster.aspx/SaveDOBDetails",
                data: JSON.stringify({
                    startDate: start,
                    endDate: end,
                    mode: mode,
                    id: id,
                    standard: standard,
                    batch: batch,
                    standardid: standardid
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#btnsubmit').prop('disabled', false);

                    if (msg.d === "100") {
                        jAlert('Data inserted successfully.', 'Alert!', function () {
                            clearForm();
                            loadGrid();
                        });
                    } else if (msg.d === "50") {
                        jAlert('Data updated successfully.', 'Alert!', function () {
                            clearForm();
                            loadGrid();
                        });
                    } else if (msg.d === "333") {
                        jAlert('Data already exists.', 'Alert!');
                    } else {
                        jAlert('Operation failed.', 'Alert!');
                    }
                },
                error: function () {
                    $('#btnsubmit').prop('disabled', false);
                    jAlert('Error occurred while saving.', 'Error Message');
                }
            });
        }

        function loadGrid() {
            $.ajax({
                type: "POST",
                url: "DOBMaster.aspx/GetExistingBatchDetails",
                data: JSON.stringify({ ID: "0" }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    renderGrid(msg.d);
                },
                error: function () {
                    jAlert('Failed to load data.', 'Error Message');
                }
            });
        }

        function renderGrid(data) {
            var html = "<thead><tr>" +
                "<th>Sr No</th>" +
                "<th>Section</th>" +
                "<th>Class</th>" +
                "<th>From Date</th>" +
                "<th>To Date</th>" +
                "<th>Edit</th>" +
                "<th>Delete</th>" +
                "</tr></thead><tbody>";

            if (data && data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    html += "<tr>" +
                        "<td align='center'>" + (i + 1) + "</td>" +
                        "<td>" + data[i].BatchCode + "</td>" +
                        "<td>" + data[i].BatchFor + "</td>" +
                        "<td align='center'>" + data[i].UniformType + "</td>" +
                        "<td align='center'>" + data[i].AadharNo + "</td>" +
                        "<td align='center'><a href='#' class='action-link' onclick='editDOB(" + data[i].ID + ");return false;'>Edit</a></td>" +
                        "<td align='center'><a href='#' class='action-link' onclick='deleteDOB(" + data[i].ID + ");return false;'>Delete</a></td>" +
                        "</tr>";
                }
            } else {
                html += "<tr><td colspan='7' align='center'>No records found</td></tr>";
            }

            html += "</tbody>";
            $('#tblDOBGrid').html(html);
        }

        function editDOB(id) {
            $.ajax({
                type: "POST",
                url: "DOBMaster.aspx/GetExistingBatchDetails",
                data: JSON.stringify({ ID: id }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d && msg.d.length > 0) {
                        var item = msg.d[0];

                        $('#hiddenID').val(item.ID);
                        $('#txtDateFrom').val(item.UniformType);
                        $('#txtDATETO').val(item.AadharNo);
                        $('#btnsubmit').val('Update');

                        setDropdownByText('#ddlbatch', item.BatchCode);

                        loadStandardsByBatch(item.BatchCode, function () {
                            setDropdownByText('#ddlclass', item.BatchFor);
                        });

                        $('html, body').animate({ scrollTop: 0 }, 300);
                    }
                },
                error: function () {
                    jAlert('Edit data load failed.', 'Error Message');
                }
            });
        }

        function deleteDOB(id) {
            jConfirm('Do you want to delete this record?', 'Confirm', function (r) {
                if (!r) return;

                $.ajax({
                    type: "POST",
                    url: "DOBMaster.aspx/DeleteDOBDetails",
                    data: JSON.stringify({ ID: id }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d === "1") {
                            jAlert('Record deleted successfully.', 'Alert!', function () {
                                clearForm();
                                loadGrid();
                            });
                        } else {
                            jAlert('Delete failed.', 'Error Message');
                        }
                    },
                    error: function () {
                        jAlert('Delete request failed.', 'Error Message');
                    }
                });
            });
        }

        function setDropdownByText(selector, text) {
            var $ddl = $(selector);
            var found = false;

            $ddl.find('option').each(function () {
                if ($(this).text().trim().toUpperCase() === $.trim(text).toUpperCase()) {
                    $ddl.val($(this).val());
                    found = true;
                    return false;
                }
            });

            if (!found) {
                $ddl.val('0');
            }
        }

        function loadSections(callback) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var html = '<option value="0">Select</option>';
                    for (var i = 0; i < msg.d.length; i++) {
                        html += '<option>' + msg.d[i].BatchCode.toUpperCase() + '</option>';
                    }
                    $('#ddlbatch').html(html);
                    if (callback) callback();
                }
            });
        }

        function loadStandardsByBatch(batchCode, callback) {
            $.ajax({
                type: "POST",
                url: "DOBMaster.aspx/GetStandard",
                data: JSON.stringify({ BatchCode: batchCode }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var html = '<option value="0">Select</option>';

                    for (var i = 0; i < msg.d.length; i++) {
                        html += '<option value="' + msg.d[i].Class + '">' +
                            msg.d[i].ClassFor.toUpperCase() + '</option>';
                    }

                    $('#ddlclass').html(html);

                    if (callback) callback();
                },
                error: function (xhr, status, error) {
                    console.log("AJAX ERROR:", xhr.responseText);
                    console.log("Status:", status);
                    console.log("Error:", error);
                }
            });
        }

        function showdownload() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "DOBMaster.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=DOBReport.html', null,
                        'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                }
            });
        }
    </script>

    <input type="hidden" id="hiddenID" />

    <div class="card-box">
    <table class="data-table" style="font-family:Book Antiqua; width:30%">
        <tr>
            <td colspan="4">
                <div class="row-flex">
                    <div class="form-group-half">
                        <label for="ddlbatch">Section</label>
                        <select id="ddlbatch" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </div>

                    <div class="form-group-half">
                        <label for="ddlclass">Standard</label>
                        <select id="ddlclass" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    </div>
                </div>
            </td>
        </tr>

        <tr>
            <td colspan="4">
                <div class="row-flex">
                    <div class="form-group-half">
                        <label for="txtDateFrom">Form</label>
                        <input type="text" id="txtDateFrom" class="form-control input-sm" placeholder="dd/mm/yyyy" />
                    </div>

                    <div class="form-group-half">
                        <label for="txtDATETO">To</label>
                        <input type="text" id="txtDATETO" class="form-control input-sm" placeholder="dd/mm/yyyy" />
                    </div>
                </div>
            </td>
        </tr>

        <tr>
            <td align="center" colspan="4">
                <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="saveDOB();" />
                <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="clearForm();" />
                <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
            </td>
        </tr>
    </table>
</div>

    <div class="card-box">
        <div class="section-header">Existing Records</div>
        <div style="margin-bottom:10px;">
            <input class="button" id="display" value="Display" type="button" onclick="showdownload();" />
        </div>

        <table id="tblDOBGrid" class="table table-bordered table-striped" style="width:100%; font-family:Book Antiqua;"></table>
    </div>

</asp:Content>