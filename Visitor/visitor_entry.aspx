<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Visitor_entry.aspx.cs" Inherits="Entry_visitor_entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        body {
            font-family: 'Book Antiqua', Palatino, 'Palatino Linotype', serif;
            background-color: #f4f7f6;
        }

        .visitor-header {
            background-color: #f8f9fa;
            padding: 15px 20px;
            display: flex;
            justify-content: flex-end;
            align-items: center;
            border-bottom: 1px solid #ddd;
            margin-bottom: 20px;
        }

        .btn-add-visitor {
            background-color: #337ab7;
            color: white;
            border: none;
            padding: 8px 20px;
            border-radius: 4px;
            font-weight: bold;
            cursor: pointer;
            text-transform: uppercase;
            font-size: 13px;
        }

        .btn-add-visitor:hover {
            background-color: #286090;
        }

        .visitor-table-container {
            padding: 0 20px;
        }

        .visitor-table {
            width: 94%;
            border-collapse: collapse;
            background-color: white;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }

        .visitor-table th {
            background-color: #2c4a86;
            color: white;
            text-align: left;
            padding: 12px 10px;
            font-size: 12px;
            text-transform: uppercase;
        }

        .visitor-table td {
            padding: 10px;
            border-bottom: 1px solid #eee;
            font-size: 13px;
            color: #333;
        }

        .visitor-table tr:nth-child(even) {
            background-color: #f9f9f9;
        }

        /* Modal Styles */
        .modal-overlay {
            display: none;
            position: fixed;
            z-index: 9999;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
            overflow-y: auto;
        }

        .modal-container {
            background-color: #fff;
            margin: 50px auto;
            width: 620px;
            border-radius: 4px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.3);
            position: relative;
            animation: slideDown 0.3s ease-out;
        }

        @keyframes slideDown {
            from { transform: translateY(-50px); opacity: 0; }
            to { transform: translateY(0); opacity: 1; }
        }

        .modal-header {
            padding: 15px 20px;
            border-bottom: 1px solid #eee;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .modal-title {
            font-size: 18px;
            font-weight: bold;
            color: #333;
            text-transform: uppercase;
        }

        .close-modal {
            font-size: 24px;
            font-weight: bold;
            color: #aaa;
            cursor: pointer;
            line-height: 1;
        }

        .close-modal:hover {
            color: #333;
        }

        .modal-body {
            padding: 20px;
        }

        .form-row {
            display: flex;
            gap: 15px;
            margin-bottom: 15px;
        }

        .form-group {
            margin-bottom: 15px;
            flex: 1;
        }

        .form-group.half {
            max-width: calc(50% - 7.5px);
        }

        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
            color: #333;
            font-size: 14px;
        }

        .form-group input, .form-group select, .form-group textarea {
            width: 100%;
            padding: 8px 10px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
            font-family: inherit;
            font-size: 14px;
        }

        .form-group input:focus, .form-group select:focus {
            border-color: #337ab7;
            outline: none;
            box-shadow: 0 0 5px rgba(51,122,183,0.2);
        }

        .gray-input {
            background-color: #f1f1f1;
            border: 1px solid #ddd !important;
            text-align: center;
            font-weight: bold;
            color: #555;
        }

        .modal-title-icon {
            display: inline-block;
            width: 18px;
            height: 18px;
            background-color: #333;
            color: white;
            font-size: 12px;
            text-align: center;
            line-height: 18px;
            margin-right: 10px;
            border-radius: 2px;
            vertical-align: middle;
        }

        .modal-footer {
            padding: 15px 20px;
            text-align: right;
            border-top: none;
        }

        .btn-submit {
            background-color: #337ab7;
            color: white;
            border: none;
            padding: 8px 25px;
            border-radius: 4px;
            font-weight: bold;
            cursor: pointer;
            font-size: 14px;
        }

        .btn-submit:hover {
            background-color: #286090;
        }

        .action-btn {
            padding: 5px 10px;
            border-radius: 4px;
            font-size: 11px;
            font-weight: bold;
            color: white;
            border: none;
            cursor: pointer;
            margin: 0 2px;
            text-transform: uppercase;
            transition: all 0.2s;
            display: inline-flex;
            align-items: center;
            gap: 4px;
        }

        .btn-edit { background-color: #337ab7; }
        .btn-edit:hover { background-color: #286090; }
        
        .btn-out { background-color: #f0ad4e; }
        .btn-out:hover { background-color: #ec971f; }

        .btn-delete { background-color: #d9534f; }
        .btn-delete:hover { background-color: #c9302c; }

        .modal-body .form-group.third {
            max-width: calc(33.33% - 10px);
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            fnGetExistingdetails("0");
            
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtvisitortime').mask("99:99 am", { placeholder: "__:__ am" });
            $('#txtvisitorouttime').mask("99:99 am", { placeholder: "__:__ am" });

            // Set default date and time
            $('#txtdate').val(fngetDate());
            $('#txtvisitortime').val(fngettime_short());
        });

        function fngettime_short() {
            var d = new Date();
            var h = d.getHours();
            var m = d.getMinutes();
            var ampm = h >= 12 ? 'PM' : 'AM';
            h = h % 12;
            h = h ? h : 12; // the hour '0' should be '12'
            h = h < 10 ? '0' + h : h;
            m = m < 10 ? '0' + m : m;
            return h + ':' + m + ' ' + ampm;
        }

        function openModal(isEdit) {
            if (!isEdit) {
                clearForm();
                $('#txtdate').val(fngetDate());
                $('#txtvisitortime').val(fngettime_short());
                $('#outTimeRow').hide();
                $('#HiddenMode').val("1"); // Insert mode
                $('#btnsubmit').val("Submit");
            } else {
                $('#outTimeRow').show();
            }
            $("#visitorModal").fadeIn();
        }

        function closeModal() {
            $("#visitorModal").fadeOut();
        }

        function clearForm() {
            $('#txtvisitorname').val("");
            $('#txtcontact').val("");
            $('#txtvisitorfrom').val("");
            $('#txtvisitormeet').val("");
            $('#txtregarding').val("");
            $('#txtcardid').val("");
            $('#txtvisitorid').val("0");
            $('#txtvisitorouttime').val("");
            $('#HiddenPhoto').val("");
        }

        function insertdata() {
            if ($('#txtvisitorname').val() == "") {
                jAlert('Please enter name', 'Information Message');
                return;
            }
            if ($('#txtcontact').val() == "") {
                jAlert('Please enter contact number', 'Information Message');
                return;
            }
            if ($('#txtcontact').val().length != 10) {
                jAlert('Please enter valid 10 digit contact number', 'Information Message');
                return;
            }

            var ListDeatils = [
                $('#HiddenMode').val(),  //0 - Mode (1 for Insert, 2 for Update)
                $('#txtdate').val(),    //1
                $('#txtvisitorname').val(),  //2
                $('#txtcontact').val(),  //3
                $('#txtvisitorfrom').val(),  //4
                $('#txtvisitormeet').val(),  //5
                $('#txtregarding').val(),  //6
                $('#txtcardid').val(),   //7
                '',   //8 - Remarks (if any)
                $('#txtvisitortime').val(),   //9
                $('#txtvisitorouttime').val(),   //10 - OutTime
                $('#txtvisitorid').val(),   //11
                $('#HiddenPhoto').val()   //12
            ];

            var jsonText = JSON.stringify({ ilist: ListDeatils });
            
            $.ajax({
                type: "POST",
                url: "visitor_entry.aspx/insertdetails",
                contentType: "application/json; charset=utf-8",
                data: jsonText,
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "" && msg.d != "ERROR") {
                        jAlert(msg.d == "100" ? 'Update Successfully' : 'Records Saved Successfully', 'Information Message', function () {
                            closeModal();
                            fnGetExistingdetails("0");
                        });
                    }
                },
                error: function (msg) {
                    jAlert('An error occurred while saving records.', 'Error Message');
                }
            });
        }

        function fnGetExistingdetails(code) {
            $.ajax({
                type: "POST",
                url: "visitor_entry.aspx/GetExistingDetails",
                data: "{code:'" + code + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (code == "0") {
                            renderTable(msg.d);
                        } else {
                            AssignvalueTextBoxes(msg.d[0]);
                            openModal(true);
                        }
                    }
                }
            });
        }

        function renderTable(data) {
            var tableBody = $("#visitorTable tbody");
            tableBody.empty();
            for (var i = 0; i < data.length; i++) {
                var outTimeContent = data[i].EndTime ? data[i].EndTime : 
                    "<button type='button' class='action-btn btn-out' onclick='fnSetOutTimePrompt(" + data[i].ID + ")'>OUT</button>";

                var row = "<tr>" +
                    "<td>" + (i + 1) + "</td>" +
                    "<td>" + data[i].Date + "</td>" +
                    "<td>" + data[i].StartTime + "</td>" +
                    "<td>" + data[i].Name + "</td>" +
                    "<td>" + data[i].ContactNo + "</td>" +
                    "<td>" + data[i].BranchName + "</td>" +
                    "<td>" + data[i].LocalAddress + "</td>" +
                    "<td>" + data[i].Publication + "</td>" +
                    "<td>" + data[i].ColAddress + "</td>" +
                    "<td>" + outTimeContent + "</td>" +
                    "<td align='center'>" +
                    "<img src='../img/gedt.png' style='cursor:pointer; margin-bottom:5px;' onclick='fnGetExistingdetails(" + data[i].ID + ")' title='Edit' /><br/>" +
                    "<img src='../img/gcls.png' style='cursor:pointer;' onclick='fnDelete(" + data[i].ID + ")' title='Delete' />" +
                    "</td>" +
                    "</tr>";
                tableBody.append(row);
            }
        }

        function fnSetOutTimePrompt(id) {
            var currentTime = fngettime_short();
            jConfirm('Visitor is leaving at ' + currentTime + '? Click Yes to set Out-Time.', 'Visitor Out', function(r) {
                if(r) {
                    // Fetch existing details first to preserve data
                    $.ajax({
                        type: "POST",
                        url: "visitor_entry.aspx/GetExistingDetails",
                        data: "{code:'" + id + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d.length > 0) {
                                var item = msg.d[0];
                                var ListDeatils = [
                                    "2", // Update mode
                                    item.Date,
                                    item.Name,
                                    item.ContactNo,
                                    item.LocalAddress,
                                    item.BranchName,
                                    item.Publication,
                                    item.ColAddress,
                                    item.Remarks || '',
                                    item.StartTime,
                                    currentTime, // New OutTime
                                    item.ID.toString(),
                                    item.Imagepath || ''
                                ];
                                
                                $.ajax({
                                    type: "POST",
                                    url: "visitor_entry.aspx/insertdetails",
                                    contentType: "application/json; charset=utf-8",
                                    data: JSON.stringify({ ilist: ListDeatils }),
                                    dataType: "json",
                                    success: function (msg) {
                                        if (msg.d == "100") {
                                            jAlert('Visitor Out-Time recorded successfully.', 'Success');
                                            fnGetExistingdetails("0");
                                        }
                                    }
                                });
                            }
                        }
                    });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            $('#txtdate').val(item.Date);
            $('#txtvisitorname').val(item.Name);
            $('#txtcontact').val(item.ContactNo);
            $('#txtvisitorfrom').val(item.LocalAddress);
            $('#txtregarding').val(item.Publication);
            $('#txtvisitormeet').val(item.BranchName);
            $('#txtcardid').val(item.ColAddress);
            $('#txtvisitortime').val(item.StartTime);
            $('#txtvisitorouttime').val(item.EndTime);
            $('#txtvisitorid').val(item.ID);
            $('#HiddenPhoto').val(item.Imagepath);
            $('#HiddenMode').val("2"); // Update mode
            $('#btnsubmit').val("Update");
        }
        
        function fnDelete(id) {
            jConfirm('Are you sure you want to delete this record?', 'Confirmation', function(r) {
                if(r) {
                    $.ajax({
                        type: "POST",
                        url: "visitor_entry.aspx/DeleteVisitor",
                        data: "{id:'" + id + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d == "1") {
                                jAlert('Record deleted successfully.', 'Success', function () {
                                    fnGetExistingdetails("0");
                                });
                            } else {
                                jAlert('Error while deleting record.', 'Error');
                            }
                        },
                        error: function (msg) {
                            jAlert('An error occurred.', 'Error');
                        }
                    });
                }
            });
        }


        function onlyNumbers(evt) {

            var charCode = (evt.which) ? evt.which : evt.keyCode;

            // Allow only numbers
            if (charCode < 48 || charCode > 57) {
                return false;
            }

            return true;
        }

        function onlyAlphabets(evt) {

            var charCode = (evt.which) ? evt.which : evt.keyCode;

            // Allow A-Z, a-z and space
            if ((charCode >= 65 && charCode <= 90) ||
                (charCode >= 97 && charCode <= 122) ||
                charCode == 32) {
                return true;
            }

            return false;
        }



    </script>


    <div class="visitor-header">
        <button type="button" class="btn-add-visitor" onclick="openModal(false)">+ ADD VISITORS</button>
    </div>

    <div class="visitor-table-container">
        <table id="visitorTable" class="visitor-table">
            <thead>
                <tr>
                    <th style="width: 40px;">SR NO</th>
                    <th style="width: 100px;">DATE</th>
                    <th style="width: 80px;">IN-TIME</th>
                    <th style="width:15%;">VISITOR NAME</th>
                    <th style="width: 10%;">MOBILE NO.</th>
                    <th>MEETING WITH</th>
                    <th>FROM</th>
                    <th>REGARDING</th>
                    <th>CARD NO.</th>
                    <th style="width: 100px;">OUT-TIME</th>
                    <th style="width: 80px; text-align: center;">UPDATE</th>
                </tr>
            </thead>
            <tbody>
                <!-- Data will be populated here -->
            </tbody>
        </table>
    </div>

    <!-- Visitor Information Modal -->
    <div id="visitorModal" class="modal-overlay">
        <div class="modal-container">
            <div class="modal-header">
                <span class="modal-title"><span class="modal-title-icon">&#8599;</span> VISITOR INFORMATION</span>
                <span class="close-modal" onclick="closeModal()">&times;</span>
            </div>
            <div class="modal-body">
                <div class="form-row" id="timeRow">
                    <div class="form-group third">
                        <label>Date</label>
                        <input type="text" id="txtdate" readonly class="gray-input" />
                    </div>
                    <div class="form-group third">
                        <label>In Time</label>
                        <input type="text" id="txtvisitortime" readonly class="gray-input" />
                    </div>
                    <div class="form-group third" id="outTimeRow" style="display:none;">
                        <label>Out Time</label>
                        <input type="text" id="txtvisitorouttime" class="gray-input" />
                    </div>
                </div>
                <div class="form-group">
                    <label>Visitor Name</label>
                    <input type="text" id="txtvisitorname"placeholder="Enter Visitor Name" onkeypress="return onlyAlphabets(event);" />
                </div>
                <div class="form-group">
                    <label>Mobile Number</label>
                    <input type="text" id="txtcontact" maxlength="10" placeholder="Enter Mobile Number" onkeypress="return onlyNumbers(event);" />
                </div>
                <div class="form-group">
                    <label>From</label>
                    <input type="text" id="txtvisitorfrom" placeholder="Enter From Location" />
                </div>
                <div class="form-group">
                    <label>Meeting With</label>
                    <input type="text" id="txtvisitormeet" placeholder="Enter Person to Meet" />
                </div>
                <div class="form-group">
                    <label>Regarding</label>
                    <select id="txtregarding" style="height:0%">
                        <option value="">--SELECT TYPE--</option>
                        <option value="Personal">Personal</option>
                        <option value="Official">Official</option>
                        <option value="Interview">Interview</option>
                        <option value="Delivery">Delivery</option>
                        <option value="Other">Other</option>
                    </select>
                </div>
                <div class="form-group">
                    <label>V-Card Number</label>
                    <input type="text" id="txtcardid" placeholder="Enter V-Card Number" />
                </div>
                <input type="hidden" id="txtvisitorid" value="0" />
                <input type="hidden" id="HiddenMode" value="1" />
                <input type="hidden" id="HiddenPhoto" value="" />
            </div>
            <div class="modal-footer">
                <input type="button" value="Submit" id="btnsubmit" onclick="insertdata();" class="btn-submit" />
            </div>
        </div>
    </div>

</asp:Content>


