<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Room_Master.aspx.cs" Inherits="HOSTEL_Room_Master" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
        <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
        <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
        <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />

        <%-- new add --%>
            <style type="text/css">
                /*    body { background-color: #fdf6d2; font-family: 'Segoe UI', sans-serif; }*/
                .main-card {
                    /*background-color: #fdf6d2;*/
                    padding: 20px;
                    border-radius: 8px;
                    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
                    max-width: 1100px;
                    margin: 20px auto;
                    position: relative;
                }

                .teal-header {
                    background-color: #009099;
                    color: white;
                    padding: 10px;
                    text-align: center;
                    font-weight: bold;
                    display: flex;
                    justify-content: center;
                    gap: 20px;
                }

                .form-table {
                    width: 100%;
                    border-collapse: collapse;
                    border: 1px solid #ddd;
                    margin-bottom: 10px;
                }

                .form-table td {
                    padding: 8px;
                    border: 1px solid #ddd;
                }

                .label-cell {
                    background-color: #fdf6d2;
                    width: 180px;
                    text-align: right;
                    font-weight: 500;
                }

                .input-cell {
                    background-color: #fff;
                }

                .form-control {
                    width: 100%;
                    border: 1px solid #ccc;
                    padding: 6px;
                    border-radius: 4px;
                    box-sizing: border-box;
                }

                .grid-table {
                    width: 100%;
                    margin-top: 10px;
                    border-collapse: collapse;
                    background-color: #fff;
                }

                .grid-table th {
                    background-color: #d5f2cd;
                    color: #3e7d32;
                    padding: 8px;
                    border: 1px solid #ddd;
                }

                .grid-table td {
                    padding: 5px;
                    border: 1px solid #ddd;
                    text-align: center;
                }

                .action-buttons {
                    text-align: center;
                    margin-top: 20px;
                    display: flex;
                    justify-content: center;
                    gap: 10px;
                }

                .btn-custom {
                    padding: 10px 25px;
                    border: none;
                    border-radius: 4px;
                    color: white;
                    font-weight: bold;
                    cursor: pointer;
                    text-transform: uppercase;
                }

                .btn-submit {
                    background-color: #337ab7;
                }

                .btn-plus {
                    background-color: #2e6da4;
                    color: white;
                    width: 35px;
                    cursor: pointer;
                    border: none;
                    border-radius: 4px;
                }

                .btn-minus {
                    background-color: #2e6da4;
                    color: white;
                    width: 35px;
                    cursor: pointer;
                    border: none;
                    border-radius: 4px;
                }
            </style>

            <div class="main-card">
                <div class="teal-header">
                    <label><input type="radio" value="1" id="radioAddition" checked="checked" name="Chknewupdate"
                            onclick="radioClick(this)" /> +CREATE</label>
                    <label><input type="radio" value="2" id="radioUpdation" name="Chknewupdate"
                            onclick="radioClick(this)" /> UPDATE</label>
                </div>

                <input type="hidden" id="txtID" />

                <div id="divAddition">
                    <table class="form-table">
                        <tr>
                            <td class="label-cell">Date :</td>
                            <td class="input-cell"><input type="Date" class="form-control" id="txtDate" /></td>
                            <td class="label-cell">Hostel No. :</td>
                            <td class="input-cell"><input type="text" class="form-control" id="txtHostelNo" /></td>
                        </tr>
                        <tr>
                            <td class="label-cell">Hostel Name :</td>
                            <td class="input-cell"><input type="text" class="form-control" id="txthostelname" /></td>
                            <td class="label-cell">Total Student Capacity :</td>
                            <td class="input-cell"><input type="text" class="form-control" id="txtMaxCapacity" /></td>
                        </tr>
                        <tr>
                            <td class="label-cell">Incharger Name :</td>
                            <td class="input-cell"><input type="text" class="form-control" id="txtIncharger" /></td>
                            <td class="label-cell">Incharger Contact :</td>
                            <td class="input-cell"><input type="text" class="form-control" id="txtInchargerContact"
                                    maxlength="10" /></td>
                        </tr>
                        <tr>
                            <td class="label-cell">Caretaker Name :</td>
                            <td class="input-cell"><input type="text" class="form-control" id="txtCaretaker" /></td>
                            <td class="label-cell">Caretaker Contact :</td>
                            <td class="input-cell"><input type="text" class="form-control" id="txtCaretakerContact"
                                    maxlength="10" /></td>
                        </tr>
                        <tr>
                            <td colspan="4" style="background-color: #fdf6d2;">
                                <button type="button" class="btn-plus" onclick="AddRow()">+</button>
                                <button type="button" class="btn-minus" onclick="RemoveRow()">-</button>
                            </td>
                        </tr>

                        <table class="grid-table" id="tblRooms">
                            <thead>
                                <tr>
                                    <th>Serial No.</th>
                                    <th>Room No</th>
                                    <th>Open Time</th>
                                    <th>Close Time</th>
                                    <th>Fee Per Month</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>

                                    <td class="sr-no">01</td>
                                    <td><input type="text" class="form-control txtRoomNo" /></td>
                                    <td>
                                        <div style="display:flex; justify-content:center; gap:2px;">
                                            <input type="text" class="form-control txtOpenTime" placeholder="hh:mm"
                                                style="width:65px; padding:4px; text-align:center;" maxlength="5"
                                                onkeyup="formatTimeInput(this, event)"
                                                onblur="validateTimeInput(this)" />
                                            <select class="form-control txtOpenAMPM" style="width:55px; padding:4px;">
                                                <option>AM</option>
                                                <option>PM</option>
                                            </select>
                                        </div>
                                    </td>
                                    <td>
                                        <div style="display:flex; justify-content:center; gap:2px;">
                                            <input type="text" class="form-control txtCloseTime" placeholder="hh:mm"
                                                style="width:65px; padding:4px; text-align:center;" maxlength="5"
                                                onkeyup="formatTimeInput(this, event)"
                                                onblur="validateTimeInput(this)" />
                                            <select class="form-control txtCloseAMPM" style="width:55px; padding:4px;">
                                                <option>AM</option>
                                                <option selected>PM</option>
                                            </select>
                                        </div>
                                    </td>
                                    <td><input type="text" class="form-control txtFee" /></td>
                                </tr>


                            </tbody>
                        </table>




                    </table>
                </div>

                <div id="divUpdation" style=" Display:none; margin-top:20px;">
                    <table class="grid-table" id="tableUpdation" style="width:100%; border:1px solid #ddd;">
                        <thead>
                            <tr class="grid-header-row">
                                <th>Sr.No</th>
                                <th>Hostel Name</th>
                                <th>Room No.</th>
                                <th>Fees</th>
                                <th>Capacity</th>
                                <th>Action</th>
                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>


                <div class="action-buttons">
                    <button type="button" class="btn-custom btn-submit" id="btnSubmit">Submit</button>
                    <button type="button" class="btn-custom" id="btnUpdate"
                        style="display:none; background-color: #5cb85c;">Update</button>
                    <button type="button" class="btn-custom btn-submit" onclick="location.reload()"
                        style="background-color: #d9534f;">refresh</button>
                </div>
            </div>

            <script type="text/javascript">
                $(document).ready(function () {
                    //$("#txtDate").mask("99/99/9999");
                    DisplayRoomInformation();
                    radioClick($('input[name="Chknewupdate"]:checked')[0]);

                });


                $('#radioUpdation').show();
                $('#radioAddition').show();

                $('input[name=Chknewupdate]').on("change", function () {
                    if ($("#radioAddition").is(":checked")) {
                        $("#divAddition").show();
                        $("#divUpdation").hide();
                        $("#btnSubmit").show();
                        $("#btnUpdate").hide();
                    } else {
                        $("#divAddition").hide();
                        $("#divUpdation").show();
                        $("#btnSubmit").hide();
                        $("#btnUpdate").show();
                        // Jeva Update radio select hoto, teva data load kara
                        DisplayRoomInformation();
                    }
                });



                function RemoveRow() {
                    var rowCount = $("#tblRooms tbody tr").length;

                    if (rowCount > 1) { // keep at least 1 row
                        $("#tblRooms tbody tr:last").remove();

                        // Re-number Serial No
                        $("#tblRooms tbody tr").each(function (index) {
                            var sr = index + 1;
                            if (sr < 10) sr = "0" + sr;
                            $(this).find(".sr-no").text(sr);
                        });
                    } else {
                        alert("At least one row must remain.");
                    }
                }




                function radioClick(radio) {
                    if (radio.value === "1") { // CREATE
                        $("#divAddition").show();
                        $("#divUpdation").hide();
                        $("#btnSubmit").show();
                        $("#btnUpdate").hide();

                        // Optional: clear fields for new entry
                        $("#txtDate, #txtHostelNo, #txthostelname, #txtMaxCapacity, #txtIncharger, #txtInchargerContact, #txtCaretaker, #txtCaretakerContact").val("");
                        $("#tblRooms tbody tr").each(function () {
                            $(this).find("input").val(""); // clear all room row inputs
                        });

                    } else if (radio.value === "2") { // UPDATE
                        $("#divAddition").hide();
                        $("#divUpdation").show();
                        $("#btnSubmit").hide();
                        $("#btnUpdate").show();

                        // Load existing data for update
                        DisplayRoomInformation();
                    }
                }


                function formatTimeInput(input, e) {
                    if (e.keyCode === 8) return; // Allow backspace
                    var val = input.value.replace(/\D/g, ''); // Keep only numbers
                    if (val.length >= 2) {
                        input.value = val.substring(0, 2) + ':' + val.substring(2, 4);
                    } else {
                        input.value = val;
                    }
                }

                function validateTimeInput(input) {
                    var val = input.value;
                    if (val.length > 0) {
                        var valNoColon = val.replace(':', '');
                        var h = parseInt(valNoColon.substring(0, 2), 10);
                        var m = valNoColon.length > 2 ? parseInt(valNoColon.substring(2, 4), 10) : 0;

                        if (isNaN(h)) h = 12;
                        if (isNaN(m)) m = 0;
                        if (h > 12) h = 12;
                        if (h < 1) h = 1;
                        if (m > 59) m = 59;

                        var hs = h < 10 ? "0" + h : h;
                        var ms = m < 10 ? "0" + m : m;
                        input.value = hs + ':' + ms;
                    }
                }

                function convertToAMPM(timeStr) {
                    if (!timeStr) return "";
                    var parts = timeStr.split(':');
                    if (parts.length < 2) return timeStr;
                    var hours = parseInt(parts[0], 10);
                    var minutes = parts[1];
                    var ampm = hours >= 12 ? 'PM' : 'AM';
                    hours = hours % 12;
                    hours = hours ? hours : 12;
                    var sHours = hours < 10 ? '0' + hours : hours;
                    return sHours + ':' + minutes + ' ' + ampm;
                }



                function DisplayRoomInformation() {
                    $.ajax({
                        type: "POST",
                        url: "Room_Master.aspx/DisplayRoomInformation",
                        data: "{}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $("#tableUpdation tbody").empty();

                            var data = JSON.parse(msg.d);
                            if (data.length == 0) return;

                            var rows = "";
                            $.each(data, function (index, obj) {
                                rows += "<tr>";
                                rows += "<td>" + (index + 1) + "</td>";
                                rows += "<td>" + obj.HostelName + "</td>";
                                rows += "<td>" + obj.RoomNo + "</td>";
                                rows += "<td>" + obj.FeePerMonth + "</td>";
                                rows += "<td>" + obj.MaximumStudent + "</td>"; // Show capacity
                                rows += "<td><a href='#' style='color: #337ab7; font-weight: bold; margin-right: 8px;' onclick=\"EditRoomInfo('" + obj.ID + "')\">Edit</a>" +
                                    "<a href='#' style='color: #d9534f; font-weight: bold;' onclick=\"DeleteRoomInfo('" + obj.ID + "')\">Delete</a>" +
                                    "</td>";

                                rows += "</tr>";
                            });

                            $("#tableUpdation tbody").append(rows);
                        },
                        error: function () {
                            jAlert("Data Loading Error", "Error");
                        }
                    });
                }






                function EditRoomInfo(id) {
                    $.ajax({
                        type: "POST",
                        url: "Room_Master.aspx/EditRoomInfo3",
                        data: JSON.stringify({ ID: id }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            var data = JSON.parse(msg.d);
                            if (data.length > 0) {
                                var obj = data[0];

                                // १. Hidden field  ID 
                                $("#txtID").val(obj.ID);

                                // २.  Main Inputs 
                                $("#txtDate").val(obj.Date);
                                $("#txtHostelNo").val(obj.HostelNo);
                                $("#txthostelname").val(obj.HostelName);
                                $("#txtMaxCapacity").val(obj.MaximumStudent);
                                $("#txtIncharger").val(obj.InchargerName);
                                $("#txtInchargerContact").val(obj.InchargerContact);
                                $("#txtCaretaker").val(obj.CaretakerName);
                                $("#txtCaretakerContact").val(obj.CaretakerContact);

                                // ३. Table (Rows) 
                                $("#tblRooms tbody").empty();

                                var openParts = obj.OpenTime ? obj.OpenTime : ["07:00", "AM"];
                                var openTimeVal = openParts[0] || "07:00";
                                var openAMPM = openParts.length > 1 ? openParts[1].toUpperCase() : "AM";
                                var oAmSel = openAMPM === "AM" ? "selected" : "";
                                var oPmSel = openAMPM === "PM" ? "selected" : "";

                                var closeParts = obj.CloseTime ? obj.CloseTime : ["10:00", "PM"];
                                var closeTimeVal = closeParts[0] || "10:00";
                                var closeAMPM = closeParts.length > 1 ? closeParts[1].toUpperCase() : "PM";
                                var cAmSel = closeAMPM === "AM" ? "selected" : "";
                                var cPmSel = closeAMPM === "PM" ? "selected" : "";

                                var row = `<tr>
                    <td class="sr-no">01</td>
                    <td><input type="text" class="form-control txtRoomNo" value="${obj.RoomNo}" /></td>
                    <td>
                        <div style="display:flex; justify-content:center; gap:2px;">
                            <input type="text" class="form-control txtOpenTime" value="${openTimeVal}" placeholder="hh:mm" style="width:65px; padding:4px; text-align:center;" maxlength="5" onkeyup="formatTimeInput(this, event)" onblur="validateTimeInput(this)" />
                            <select class="form-control txtOpenAMPM" style="width:55px; padding:4px;">
                                <option ${oAmSel}>AM</option>
                                <option ${oPmSel}>PM</option>
                            </select>
                        </div>
                    </td>
                    <td>
                        <div style="display:flex; justify-content:center; gap:2px;">
                            <input type="text" class="form-control txtCloseTime" value="${closeTimeVal}" placeholder="hh:mm" style="width:65px; padding:4px; text-align:center;" maxlength="5" onkeyup="formatTimeInput(this, event)" onblur="validateTimeInput(this)" />
                            <select class="form-control txtCloseAMPM" style="width:55px; padding:4px;">
                                <option ${cAmSel}>AM</option>
                                <option ${cPmSel}>PM</option>
                            </select>
                        </div>
                    </td>
                    <td><input type="text" class="form-control txtFee" value="${obj.FeePerMonth}" /></td>
                </tr>`;
                                $("#tblRooms tbody").append(row);

                                // ४. UI : Addition Div  Update 
                                $("#divAddition").show();
                                $("#divUpdation").hide();
                                $("#btnSubmit").hide();    // Submit 
                                $("#btnUpdate").show();    // Update  
                            }
                        }
                    });
                }


                function DeleteRoomInfo(id) {
                    if (confirm("Are you sure you want to delete this room record?")) {
                        $.ajax({
                            type: "POST",
                            url: "Room_Master.aspx/DeleteRoomData",
                            data: JSON.stringify({ ID: id }),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                if (msg.d == "200") {
                                    jAlert("Room Deleted Successfully", "Success");
                                    DisplayRoomInformation(); // 
                                } else {
                                    alert("Server Error: " + msg.d);
                                }
                            },
                            error: function (xhr) {
                                alert("Technical Error: " + xhr.responseText);
                            }
                        });
                    }
                }






                function AddRow() {
                    var rowCount = $("#tblRooms tbody tr").length + 1;
                    var sr = rowCount < 10 ? "0" + rowCount : rowCount;

                    var newRow = '<tr>' +
                        '<td class="sr-no">' + sr + '</td>' +
                        '<td><input type="text" class="form-control txtRoomNo"></td>' +
                        '<td>' +
                            '<div style="display:flex; justify-content:center; gap:2px;">' +
                                '<input type="text" class="form-control txtOpenTime" placeholder="hh:mm" style="width:65px; padding:4px; text-align:center;" maxlength="5" onkeyup="formatTimeInput(this, event)" onblur="validateTimeInput(this)" />' +
                                '<select class="form-control txtOpenAMPM" style="width:55px; padding:4px;">' +
                                    '<option>AM</option>' +
                                    '<option>PM</option>' +
                                '</select>' +
                            '</div>' +
                        '</td>' +
                        '<td>' +
                            '<div style="display:flex; justify-content:center; gap:2px;">' +
                                '<input type="text" class="form-control txtCloseTime" placeholder="hh:mm" style="width:65px; padding:4px; text-align:center;" maxlength="5" onkeyup="formatTimeInput(this, event)" onblur="validateTimeInput(this)" />' +
                                '<select class="form-control txtCloseAMPM" style="width:55px; padding:4px;">' +
                                    '<option>AM</option>' +
                                    '<option selected>PM</option>' +
                                '</select>' +
                            '</div>' +
                        '</td>' +
                        '<td><input type="text" class="form-control txtFee"></td>' +
                    '</tr>';

                    $("#tblRooms tbody").append(newRow);
                }

                function ValidateFee(elem) {
                    var val = $(elem).val();

                    if (isNaN(val)) {
                        alert("Please enter valid fee amount");
                        $(elem).val("");
                    }
                }




                $("#btnSubmit").click(function () {
                    var date = $("#txtDate").val();
                    var hName = $("#txthostelname").val();
                    var hNo = $("#txtHostelNo").val();
                    var maxCapacity = $("#txtMaxCapacity").val();
                    var incharger = $("#txtIncharger").val();
                    var inchargerContact = $("#txtInchargerContact").val();
                    var caretaker = $("#txtCaretaker").val();
                    var caretakerContact = $("#txtCaretakerContact").val();

                    if (date == "") { alert("Please Select Date"); return; }
                    if (hNo == "") { alert("Please Enter Hostel No."); return; }
                    if (hName == "") { alert("Please Enter Hostel Name"); return; }
                    if (maxCapacity == "") { alert("Please Enter Total Student Capacity"); return; }

                    if (incharger == "") { alert("Please Enter Incharger Name"); return; }
                    if (inchargerContact == "" || inchargerContact.length < 10) { alert("Please Enter Valid 10-digit Incharger Contact"); return; }
                    if (caretaker == "") { alert("Please Enter Caretaker Name"); return; }
                    if (caretakerContact == "" || caretakerContact.length < 10) { alert("Please Enter Valid 10-digit Caretaker Contact"); return; }

                    var isValidRows = true;

                    $("#tblRooms tbody tr").each(function () {
                        var row = $(this);
                        var room = row.find(".txtRoomNo").val();
                        var openTime = row.find(".txtOpenTime").val();
                        var openAMPM = row.find(".txtOpenAMPM").val();
                        var closeTime = row.find(".txtCloseTime").val();
                        var closeAMPM = row.find(".txtCloseAMPM").val();
                        var fee = row.find(".txtFee").val();

                        var open = openTime ? (openTime + " " + openAMPM) : "";
                        var close = closeTime ? (closeTime + " " + closeAMPM) : "";

                        if (room == "") { alert("Please Enter Room No."); isValidRows = false; return false; }
                        if (openTime == "") { alert("Please Enter Open Time for Room " + room); isValidRows = false; return false; }
                        if (closeTime == "") { alert("Please Enter Close Time for Room " + room); isValidRows = false; return false; }
                        if (fee == "") { alert("Please Enter Fee for Room " + room); isValidRows = false; return false; }

                        var pData = {
                            RoomNo: room,
                            Date: date,
                            FeePerMonth: fee,
                            HostelNo: hNo,
                            HostelName: hName,
                            Incharger: incharger,
                            InchargerContact: inchargerContact,
                            CaretakerName: caretaker,
                            CaretakerContact: caretakerContact,
                            OpenTime: open,
                            CloseTime: close,
                            MaximumStudent: maxCapacity
                        };

                        $.ajax({
                            type: "POST",
                            url: "Room_Master.aspx/InsertRoomData",
                            data: JSON.stringify(pData),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                if (msg.d == "200") {
                                    jAlert("Room Saved Successfully", "Success");
                                    DisplayRoomInformation();
                                } else if (msg.d == "-2") {
                                    jAlert("Room Already Exists", "Warning");
                                } else {
                                    alert("Server Error: " + msg.d);
                                }
                            },
                            error: function (xhr) {
                                alert("Technical Error: " + xhr.responseText);
                            }
                        });

                    });
                });

                $("#btnUpdate").click(function () {
                    var date = $("#txtDate").val();
                    var hName = $("#txthostelname").val();
                    var hNo = $("#txtHostelNo").val();
                    var maxCapacity = $("#txtMaxCapacity").val();
                    var incharger = $("#txtIncharger").val();
                    var inchargerContact = $("#txtInchargerContact").val();
                    var caretaker = $("#txtCaretaker").val();
                    var caretakerContact = $("#txtCaretakerContact").val();
                    var id = $("#txtID").val();

                    if (date == "") { alert("Please Select Date"); return; }
                    if (hNo == "") { alert("Please Enter Hostel No."); return; }
                    if (hName == "") { alert("Please Enter Hostel Name"); return; }
                    if (maxCapacity == "") { alert("Please Enter Total Student Capacity"); return; }

                    if (incharger == "") { alert("Please Enter Incharger Name"); return; }
                    if (inchargerContact == "" || inchargerContact.length < 10) { alert("Please Enter Valid 10-digit Incharger Contact"); return; }
                    if (caretaker == "") { alert("Please Enter Caretaker Name"); return; }
                    if (caretakerContact == "" || caretakerContact.length < 10) { alert("Please Enter Valid 10-digit Caretaker Contact"); return; }

                    var isValidRows = true;

                    $("#tblRooms tbody tr").each(function () {
                        var row = $(this);
                        var room = row.find(".txtRoomNo").val();
                        var openTime = row.find(".txtOpenTime").val();
                        var openAMPM = row.find(".txtOpenAMPM").val();
                        var closeTime = row.find(".txtCloseTime").val();
                        var closeAMPM = row.find(".txtCloseAMPM").val();
                        var fee = row.find(".txtFee").val();

                        var open = openTime ? (openTime + " " + openAMPM) : "";
                        var close = closeTime ? (closeTime + " " + closeAMPM) : "";

                        if (room == "") { alert("Please Enter Room No."); isValidRows = false; return false; }
                        if (openTime == "") { alert("Please Enter Open Time for Room " + room); isValidRows = false; return false; }
                        if (closeTime == "") { alert("Please Enter Close Time for Room " + room); isValidRows = false; return false; }
                        if (fee == "") { alert("Please Enter Fee for Room " + room); isValidRows = false; return false; }

                        var pData = {
                            ID: id,
                            RoomNo: room,
                            Date: date,
                            FeePerMonth: fee,
                            HostelNo: hNo,
                            HostelName: hName,
                            Incharger: incharger,
                            InchargerContact: inchargerContact,
                            CaretakerName: caretaker,
                            CaretakerContact: caretakerContact,
                            OpenTime: open,
                            CloseTime: close,
                            MaximumStudent: maxCapacity
                        };

                        $.ajax({
                            type: "POST",
                            url: "Room_Master.aspx/UpdateRoomData",
                            data: JSON.stringify(pData),
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                if (msg.d == "200") {
                                    jAlert("Room Updated Successfully", "Success");
                                    DisplayRoomInformation();
                                    $("#radioUpdation").prop("checked", true).trigger("change");
                                    radioClick($("#radioUpdation")[0]);
                                } else {
                                    alert("Server Error: " + msg.d);
                                }
                            },
                            error: function (xhr) {
                                alert("Technical Error: " + xhr.responseText);
                            }
                        });

                    });
                });

            </script>
    </asp:Content>