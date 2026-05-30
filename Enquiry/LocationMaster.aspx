<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="LocationMaster.aspx.cs"
    Inherits="Master_LocationMaster" %>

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
            text-align: center;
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
            min-width: 250px;
        }

        .form-group-half label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
            font-family: Book Antiqua;
        }
    </style>

    <script type="text/javascript">
        $(function () {
            loadGrid();
            clearForm();
            //CheckAccess(parseInt('<%= Request.QueryString["PageId"] %>'));
        });

        function clearForm() {
            $('#hiddenID').val('');
            $('#txtLocationName').val('');
            $('#chkStatus').prop('checked', true);
            $('#btnsubmit').val('Submit');
        }

        function saveLocation() {
            var id = $('#hiddenID').val();
            var locationName = $('#txtLocationName').val().trim();
            var sts = $('#chkStatus').is(':checked') ? "1" : "0";
            var mode = id === '' ? '1' : '2';

            if (locationName == '') {
                jAlert('Please enter location name.', 'Alert!', function () {
                    $('#txtLocationName').focus();
                });
                return;
            }

            $('#btnsubmit').prop('disabled', true);

            $.ajax({
                type: "POST",
                url: "LocationMaster.aspx/SaveLocationDetails",
                data: JSON.stringify({
                    locationName: locationName,
                    sts: sts,
                    mode: mode,
                    id: id
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#btnsubmit').prop('disabled', false);

                    if (msg.d == "100") {
                        jAlert('Data inserted successfully.', 'Alert!', function () {
                            clearForm();
                            loadGrid();
                        });
                    }
                    else if (msg.d == "50") {
                        jAlert('Data updated successfully.', 'Alert!', function () {
                            clearForm();
                            loadGrid();
                        });
                    }
                    else if (msg.d == "333") {
                        jAlert('Location already exists.', 'Alert!');
                    }
                    else {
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
                url: "LocationMaster.aspx/GetExistingLocationDetails",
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
                "<th style='text-align: center;'>Sr No</th>" +
                "<th>Location Name</th>" +
                "<th style='text-align: center;'>Status</th>" +
                "<th style='text-align: center;'>Edit</th>" +
                "<th style='text-align: center;'>Delete</th>" +
                "</tr></thead><tbody>";

            if (data && data.length > 0) {
                for (var i = 0; i < data.length; i++) {
                    html += "<tr>" +
                        "<td align='center'>" + (i + 1) + "</td>" +
                        "<td>" + data[i].Location_Name + "</td>" +
                        "<td align='center'>" + data[i].STS_Text + "</td>" +
                        "<td align='center'><a href='#' class='action-link' onclick='editLocation(" + data[i].Location_ID + ");return false;'>Edit</a></td>" +
                        "<td align='center'><a href='#' class='action-link' onclick='deleteLocation(" + data[i].Location_ID + ");return false;'>Delete</a></td>" +
                        "</tr>";
                }
            } else {
                html += "<tr><td colspan='5' align='center'>No records found</td></tr>";
            }

            html += "</tbody>";
            $('#tblLocationGrid').html(html);
        }

        function editLocation(id) {
            $.ajax({
                type: "POST",
                url: "LocationMaster.aspx/GetExistingLocationDetails",
                data: JSON.stringify({ ID: id }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d && msg.d.length > 0) {
                        var item = msg.d[0];

                        $('#hiddenID').val(item.Location_ID);
                        $('#txtLocationName').val(item.Location_Name);
                        $('#chkStatus').prop('checked', item.STS == "1");
                        $('#btnsubmit').val('Update');

                        $('html, body').animate({ scrollTop: 0 }, 300);
                    }
                },
                error: function () {
                    jAlert('Edit data load failed.', 'Error Message');
                }
            });
        }

        function deleteLocation(id) {
            jConfirm('Do you want to delete this record?', 'Confirm', function (r) {
                if (!r) return;

                $.ajax({
                    type: "POST",
                    url: "LocationMaster.aspx/DeleteLocationDetails",
                    data: JSON.stringify({ ID: id }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "1") {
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

        function showdownload() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "LocationMaster.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=LocationReport.html', null,
                        'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                }
            });
        }
    </script>

    <input type="hidden" id="hiddenID" />

    <div class="card-box">
        <div class="section-header">Location Master</div>

        <table class="data-table" style="font-family:Book Antiqua; width:30%">
            <tr>
                <td colspan="4">
                    <div class="row-flex">
                        <div class="form-group-half">
                            <label for="txtLocationName">Location Name</label>
                            <input type="text" id="txtLocationName" class="form-control input-sm" maxlength="150" />
                        </div>

                        <div class="form-group-half" style="display:none;">
                            <label for="chkStatus">Status</label>
                            <div style="padding-top:6px;">
                                <input type="checkbox" id="chkStatus" checked="checked" />
                                <span>Active</span>
                            </div>
                        </div>
                    </div>
                </td>
            </tr>

            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="saveLocation();" />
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

        <table id="tblLocationGrid" class="table table-bordered table-striped" style="width:100%; font-family:Book Antiqua;"></table>
    </div>

</asp:Content>