<%@ Page Title="Student Request Form" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="RequestFormforstudent.aspx.cs" Inherits="ParentsLogin_RequestFormforstudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script> 	
    <script type="text/javascript">
        // Shim $.browser for legacy jquery.alerts.js compatibility
        jQuery.browser = jQuery.browser || {};
        (function () {
            jQuery.browser.msie = jQuery.browser.msie !== undefined ? jQuery.browser.msie : /(msie|trident)/i.test(navigator.userAgent);
            jQuery.browser.version = jQuery.browser.version || (/(?:msie |rv:)(\d+(\.\d+)?)/i.test(navigator.userAgent) ? RegExp.$1 : "0");
        })();
    </script>
    <script type="text/javascript" src="../Javascript/jquery.maskedinput.min.js"></script>  
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap" rel="stylesheet">
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    
    <style type="text/css">
        :root {
            --primary-color: #4361ee;
            --secondary-color: #3f37c9;
            --accent-color: #4895ef;
            --bg-light: #f8f9fa;
            --text-main: #2b2d42;
            --text-muted: #6c757d;
            --glass-bg: rgba(255, 255, 255, 0.95);
            --shadow-soft: 0 10px 30px rgba(0, 0, 0, 0.05);
            --card-radius: 16px;
        }

        .notices-page-container {
            padding: 30px;
            background: linear-gradient(135deg, #f0f4ff 0%, #ffffff 100%);
            background-image: radial-gradient(circle at 2px 2px, rgba(67, 97, 238, 0.05) 1px, transparent 0);
            background-size: 30px 30px;
            min-height: calc(100vh - 100px);
            font-family: 'Inter', sans-serif;
        }

        .page-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 25px;
            padding-bottom: 15px;
            border-bottom: 2px solid #eef2ff;
        }

        .header-title {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .header-title i {
            font-size: 28px;
            color: var(--primary-color);
            background: rgba(67, 97, 238, 0.1);
            width: 50px;
            height: 50px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 12px;
        }

        .header-text h1 {
            font-size: 24px;
            font-weight: 700;
            margin: 0;
            color: var(--text-main);
        }

        .header-text p {
            font-size: 14px;
            color: var(--text-muted);
            margin: 0;
        }

        .modern-tabs {
            display: flex;
            gap: 10px;
            margin: 0 auto 25px auto;
            background: var(--glass-bg);
            padding: 6px;
            border-radius: 12px;
            box-shadow: var(--shadow-soft);
            width: fit-content;
            border: 1px solid rgba(255, 255, 255, 0.5);
        }

        .modern-tabs input[type="radio"] {
            display: none;
        }

        .tab-label {
            padding: 10px 24px;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
            color: var(--text-muted);
            cursor: pointer;
            transition: all 0.3s ease;
            display: flex;
            align-items: center;
            gap: 10px;
            margin: 0;
        }

        .modern-tabs input[type="radio"]:checked + .tab-label {
            background: var(--primary-color);
            color: white;
            box-shadow: 0 4px 12px rgba(67, 97, 238, 0.25);
        }

        .content-wrapper {
            max-width: 800px;
            margin: 0 auto;
            width: 100%;
        }

        .glass-form-card {
            background: var(--glass-bg);
            border: 1px solid rgba(255, 255, 255, 0.5);
            border-radius: var(--card-radius);
            padding: 30px;
            box-shadow: var(--shadow-soft);
            animation: fadeInUp 0.5s ease forwards;
        }

        .form-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
            margin-bottom: 20px;
        }

        .form-group {
            display: flex;
            flex-direction: column;
            gap: 8px;
            margin-bottom: 20px;
        }

        .form-group label {
            font-size: 13px;
            font-weight: 600;
            color: var(--text-main);
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }

        .form-group label span {
            color: #dc2626;
        }

        .modern-input, .modern-select, .modern-textarea {
            width: 100%;
            padding: 12px 15px;
            border: 1px solid #cbd5e1;
            border-radius: 10px;
            font-size: 15px;
            font-family: inherit;
            transition: all 0.3s ease;
            background: #ffffff;
            color: var(--text-main);
            box-shadow: inset 0 1px 3px rgba(0,0,0,0.02);
        }

        .modern-input:focus, .modern-select:focus, .modern-textarea:focus {
            outline: none;
            border-color: var(--primary-color);
            box-shadow: 0 0 0 3px rgba(67, 97, 238, 0.15);
        }

        .time-input-group {
            display: flex;
            gap: 10px;
        }

        .time-input-group .modern-input { flex-grow: 1; }
        .time-input-group .modern-select { width: 90px; flex-shrink: 0; }

        .form-actions {
            margin-top: 30px;
            display: flex;
            justify-content: flex-end;
            border-top: 1px dashed #e2e8f0;
            padding-top: 20px;
        }

        .modern-btn {
            background: var(--primary-color);
            color: white;
            border: none;
            padding: 14px 28px;
            border-radius: 10px;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            display: inline-flex;
            align-items: center;
            gap: 10px;
        }

        .modern-btn:hover {
            background: var(--secondary-color);
            transform: translateY(-2px);
            box-shadow: 0 10px 20px rgba(67, 97, 238, 0.2);
        }

        .notices-list {
            display: flex;
            flex-direction: column;
            gap: 20px;
        }

        .notice-card-horizontal {
            background: var(--glass-bg);
            border: 1px solid rgba(255, 255, 255, 0.3);
            border-radius: var(--card-radius);
            padding: 24px;
            box-shadow: var(--shadow-soft);
            position: relative;
            overflow: hidden;
            display: flex;
            flex-direction: row;
            align-items: flex-start;
            gap: 25px;
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }

        .notice-card-horizontal::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 6px;
            height: 100%;
            background: var(--primary-color);
            border-radius: 6px 0 0 6px;
        }

        .notice-card-horizontal:hover {
            transform: translateX(5px);
            box-shadow: 0 15px 35px rgba(67, 97, 238, 0.15), 0 5px 15px rgba(0, 0, 0, 0.05);
            border-color: rgba(67, 97, 238, 0.3);
            background: #ffffff;
        }

        .notice-date-box {
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            background: linear-gradient(135deg, rgba(67, 97, 238, 0.1) 0%, rgba(63, 55, 201, 0.15) 100%);
            border-radius: 12px;
            min-width: 90px;
            height: 90px;
            color: var(--primary-color);
            flex-shrink: 0;
            border: 1px solid rgba(67, 97, 238, 0.1);
        }

        .notice-date-box .month {
            font-size: 13px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 2px;
            color: var(--secondary-color);
        }

        .notice-date-box .day {
            font-size: 32px;
            font-weight: 700;
            line-height: 1;
            color: var(--text-main);
        }

        .notice-date-box .year {
            font-size: 12px;
            font-weight: 600;
            color: var(--text-muted);
            margin-top: 2px;
        }

        .notice-details {
            flex-grow: 1;
            display: flex;
            flex-direction: column;
            gap: 12px;
            min-width: 0;
        }

        .notice-header-row {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 15px;
        }

        .notice-subject {
            font-size: 18px;
            font-weight: 700;
            color: var(--text-main);
            margin: 0;
            line-height: 1.3;
        }

        .status-badge {
            padding: 5px 14px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
            text-transform: uppercase;
            white-space: nowrap;
        }

        .status-active {
            background: #d1fae5;
            color: #059669;
            border: 1px solid #34d399;
        }

        .status-inactive {
            background: #fee2e2;
            color: #dc2626;
            border: 1px solid #f87171;
        }

        .notice-body {
            font-size: 14px;
            color: #4a5568;
            line-height: 1.6;
        }

        .notice-feedback {
            margin-top: 5px;
            background: #f8fafc;
            padding: 12px 15px;
            border-radius: 10px;
            border-left: 3px solid var(--accent-color);
        }

        .no-data {
            text-align: center;
            padding: 60px 20px;
            background: white;
            border-radius: 20px;
            border: 2px dashed #e2e8f0;
            animation: fadeInUp 0.5s ease;
        }

        .no-data i {
            font-size: 60px;
            color: #cbd5e0;
            margin-bottom: 20px;
        }

        @keyframes fadeInUp {
            from { opacity: 0; transform: translateY(20px); }
            to { opacity: 1; transform: translateY(0); }
        }

        @media (max-width: 768px) {
            .notice-card-horizontal { flex-direction: column; padding: 20px; }
            .notice-date-box {
                width: 100%; flex-direction: row; height: auto; padding: 12px; gap: 15px;
            }
            .notice-date-box .month, .notice-date-box .year { margin: 0; }
            .notice-header-row { flex-direction: column; }
            .form-row { grid-template-columns: 1fr; }
        }
    </style>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
            });

            $('#txtEventTime')[0].value = fngettime();
            $("#txtEventTime").mask("99:99", { placeholder: 'HH:MM' });
        });

        function OnRadioClick(radio) {
            if (radio.value == 1) {
                $('#tableAdd').fadeIn(300);
                $('#newsupdation').hide();
                $('#btnsubmit').text("Submit Request");
            } else {
                $('#tableAdd').hide();
                $('#newsupdation').fadeIn(300);
                getexistingnews();
            }
        }

        function addnews() {
            var dateVal = $('#txtdate').val();
            var timeVal = $('#txtEventTime').val();
            var descVal = $('#txtDesc').val();
            var subjVal = $('#txtsubject').val();

            if (!dateVal) {
                jAlert('Please enter date.', 'Information Message', function () { $('#txtdate').focus(); });
                return;
            }
            if (!timeVal) {
                jAlert('Please enter time.', 'Information Message', function () { $('#txtEventTime').focus(); });
                return;
            }
            if (!descVal) {
                jAlert('Please enter Request Description', 'Information Message', function () { $('#txtDesc').focus(); });
                return;
            }
            
            var selectedRadio = $('input[name=Chknewupdate]:checked').val() || "1";
            var timeFormat = $('#ddlTimeFormat option:selected').val();

            var ListDetails = [
                dateVal,
                timeVal,
                timeFormat,
                subjVal,
                descVal,
                "1",
                selectedRadio
            ];
            
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $('#wait').show();
            
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "RequestFormforstudent.aspx/insertnews",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#wait').hide();
                    if (msg != null && msg.d != null) {
                        if (msg.d == "100" || msg.d == 100) {
                            jAlert('Request successfully saved!', 'Success Message', function () {
                                cleartext();
                                $('#rbtexisting').prop('checked', true);
                                OnRadioClick(document.getElementById('rbtexisting'));
                            });
                        }
                        else if (msg.d == "101" || msg.d == 101) {
                            jAlert('This request has already been logged.', 'Information Message', function () {
                                cleartext();
                                $('#rbtexisting').prop('checked', true);
                                OnRadioClick(document.getElementById('rbtexisting'));
                            });
                        } else {
                            jAlert('Success, but unexpected response: ' + msg.d, 'Information Message', function() {
                                cleartext();
                                $('#rbtexisting').prop('checked', true);
                                OnRadioClick(document.getElementById('rbtexisting'));
                            });
                        }
                    }
                },
                error: function (r) {
                    $('#wait').hide();
                    jAlert('Sorry, please try again. ' + (r.responseText || ''), 'Error Message');
                }
            });
        }

        function getexistingnews() {
            $.ajax({
                type: "POST",
                url: "RequestFormforstudent.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#newsupdation').empty();
                    
                    if (msg && msg.d && msg.d.length > 0) {
                        $.each(msg.d, function (index, item) {
                            renderRequestCard(item, index);
                        });
                    } else {
                        $('#newsupdation').append(`
                            <div class="no-data">
                                <i class="fa-solid fa-inbox"></i>
                                <h3>No Requests Found</h3>
                                <p>You have not submitted any active requests yet.</p>
                            </div>
                        `);
                    }
                },
                error: function (msg) {
                    jAlert('Error fetching requests', 'Error Message');
                }
            });
        }

        function renderRequestCard(item, index) {
            const dateStr = item.Date || 'N/A';
            const subject = (item.Subject || 'General Request');
            const description = item.School || ''; // Maps to School backend prop
            const feedback = (item.AgencyName && item.AgencyName.trim() !== "") ? item.AgencyName : "Waiting for response...";
            const status = item.Status || 'PENDING';

            let statusClass = status.toUpperCase() === 'PENDING' ? 'status-inactive' : 'status-active';

            let dayStr = '--', monthStr = 'MMM', yearStr = 'YYYY', rawFormatted = dateStr;
            if (dateStr && dateStr.includes('/')) {
                const parts = dateStr.split('/');
                dayStr = parts[0];
                const monthNum = parseInt(parts[1]) - 1;
                const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                monthStr = months[monthNum] || 'MMM';
                yearStr = parts[2] || 'YYYY';
                if (yearStr.length === 2) yearStr = '20' + yearStr;
                rawFormatted = `${dayStr} ${monthStr} ${yearStr}`;
            }

            const card = `
                <div class="notice-card-horizontal" style="animation-delay: ${index * 0.1}s;">
                    <div class="notice-date-box">
                        <span class="month">${monthStr}</span>
                        <span class="day">${dayStr}</span>
                        <span class="year">${yearStr}</span>
                    </div>

                    <div class="notice-details">
                        <div class="notice-header-row">
                            <h3 class="notice-subject">${subject}</h3>
                            <span class="status-badge ${statusClass}">${status}</span>
                        </div>
                        <div class="notice-body">
                            <strong style="color: var(--text-main); font-size: 13px; text-transform: uppercase;">Description</strong><br/>
                            ${description}
                        </div>
                        <div class="notice-feedback">
                            <strong style="color: var(--text-main); font-size: 13px; text-transform: uppercase;"><i class="fa-solid fa-reply"></i> Institute Feedback</strong><br/>
                            <span style="color: var(--text-muted); font-size: 14px;">${feedback}</span>
                        </div>
                    </div>
                </div>
            `;
            
            $('#newsupdation').append(card);
        }

        function cleartext() {
            $('#txtdate')[0].value = "";
            $('#txtEventTime')[0].value = "";
            $('#txtsubject')[0].value = "";
            $('#txtDesc')[0].value = "";
        }
    </script>

    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />

    <div class="notices-page-container">
        <div class="page-header">
            <div class="header-title">
                <i class="fa-solid fa-paper-plane"></i>
                <div class="header-text">
                    <h1>Student Requests</h1>
                    <p>Submit inquiries or requests directly to the administration</p>
                </div>
            </div>
        </div>

        <div class="content-wrapper">
            <div class="modern-tabs">
                <input type="radio" value="1" id="rbtnew" name="Chknewupdate" onclick="OnRadioClick(this);" checked="checked" />
                <label for="rbtnew" class="tab-label"><i class="fa-solid fa-pen-to-square"></i> New Request</label>

                <input type="radio" value="2" id="rbtexisting" name="Chknewupdate" onclick="OnRadioClick(this);" />
                <label for="rbtexisting" class="tab-label"><i class="fa-solid fa-list-check"></i> Request Status</label>
            </div>

            <div id="tableAdd" class="glass-form-card">
                <div class="form-row">
                    <div class="form-group">
                        <label>Date <span>*</span></label>
                        <input type="text" id="txtdate" class="modern-input" placeholder="DD/MM/YYYY" />
                    </div>
                    <div class="form-group">
                        <label>Timing <span>*</span></label>
                        <div class="time-input-group">
                            <input type="text" id="txtEventTime" class="modern-input" placeholder="HH:MM" />
                            <select id="ddlTimeFormat" class="modern-select">
                                <option value="AM">AM</option>
                                <option value="PM">PM</option>
                            </select>
                        </div>
                    </div>
                </div>

                <div class="form-group">
                    <label>Request For</label>
                    <input type="text" id="txtsubject" class="modern-input" placeholder="e.g. Leave, Transport, Fee issue" />
                </div>

                <div class="form-group" style="margin-bottom: 0;">
                    <label>Request Description <span>*</span></label>
                    <textarea id="txtDesc" class="modern-textarea" rows="5" placeholder="Elaborate on your request..."></textarea>
                </div>

                <div class="form-actions">
                    <button type="button" id="btnsubmit" class="modern-btn" onclick="addnews()">
                        <i class="fa-solid fa-paper-plane"></i> <span id="btnText">Submit Request</span>
                    </button>
                </div>
            </div>

            <div id="newsupdation" class="notices-list" style="display: none;">
                <!-- Requests will be populated here -->
            </div>
        </div>
    </div>

    <!-- Hidden native checkbox if relied upon by inline legacy code behind -->
    <input type="checkbox" id="chkisselected" name="active" style="display: none;" />

    <div align="center" id="wait" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999; justify-content: center; align-items: center;">
        <img src="../img/loading_wait.gif" alt="Processing" style="border-radius: 10px;" />
    </div>

</asp:Content>
