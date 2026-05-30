<%@ Page Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="StudentAttendanceReport.aspx.cs" Inherits="Reports_StudentAttendanceReport" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
        <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&display=swap"
            rel="stylesheet">

        <style type="text/css">
            :root {
                --primary: #4361ee;
                --success: #06d6a0;
                --danger: #ef476f;
                --warning: #ffd166;
                --card-bg: #ffffff;
                --text-main: #1e293b;
                --text-muted: #64748b;
                --glass: rgba(255, 255, 255, 0.9);
            }

            .attendance-container {
                padding: 30px;
                background: #f8fafc;
                min-height: calc(100vh - 80px);
                font-family: 'Inter', sans-serif;
                background-image: radial-gradient(#e2e8f0 1px, transparent 1px);
                background-size: 20px 20px;
            }

            .report-header {
                margin-bottom: 30px;
                display: flex;
                align-items: center;
                justify-content: space-between;
            }

            .header-left h1 {
                font-size: 24px;
                font-weight: 800;
                color: var(--text-main);
                margin: 0;
                display: flex;
                align-items: center;
                gap: 12px;
            }

            .header-left h1 i {
                color: var(--primary);
                background: rgba(67, 97, 238, 0.1);
                padding: 10px;
                border-radius: 12px;
            }

            .header-left p {
                color: var(--text-muted);
                margin: 5px 0 0 0;
                font-size: 14px;
            }

            /* Summary Cards Grid */
            .summary-grid {
                display: grid;
                grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
                gap: 20px;
                margin-bottom: 40px;
            }

            .month-card {
                background: var(--card-bg);
                border-radius: 20px;
                padding: 24px;
                box-shadow: 0 10px 25px rgba(0, 0, 0, 0.03);
                border: 1px solid #eef2f7;
                transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
                display: flex;
                flex-direction: column;
                gap: 20px;
                position: relative;
                overflow: hidden;
            }

            .month-card:hover {
                transform: translateY(-5px);
                box-shadow: 0 20px 40px rgba(0, 0, 0, 0.08);
                border-color: var(--primary);
            }

            .card-top {
                display: flex;
                justify-content: space-between;
                align-items: flex-start;
            }

            .month-name {
                font-size: 20px;
                font-weight: 700;
                color: var(--text-main);
            }

            .avg-badge {
                background: rgba(67, 97, 238, 0.1);
                color: var(--primary);
                padding: 4px 12px;
                border-radius: 20px;
                font-size: 13px;
                font-weight: 700;
            }

            .stats-row {
                display: grid;
                grid-template-columns: 1fr 1fr 1fr;
                gap: 10px;
            }

            .stat-item {
                text-align: center;
                padding: 12px 8px;
                border-radius: 12px;
                cursor: pointer;
                transition: background 0.2s;
            }

            .stat-item:hover {
                background: #f1f5f9;
            }

            .stat-val {
                display: block;
                font-size: 18px;
                font-weight: 700;
                margin-bottom: 4px;
            }

            .stat-lbl {
                display: block;
                font-size: 11px;
                font-weight: 600;
                text-transform: uppercase;
                color: var(--text-muted);
            }

            .val-total {
                color: var(--text-main);
            }

            .val-present {
                color: var(--success);
            }

            .val-absent {
                color: var(--danger);
            }

            /* Progress Bar */
            .progress-container {
                height: 8px;
                background: #eef2f7;
                border-radius: 10px;
                overflow: hidden;
            }

            .progress-bar {
                height: 100%;
                background: linear-gradient(90deg, var(--primary), var(--success));
                border-radius: 10px;
                transition: width 1s ease-out;
            }

            /* Detail Modal */
            .detail-modal-overlay {
                display: none;
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: rgba(15, 23, 42, 0.7);
                backdrop-filter: blur(4px);
                z-index: 9999;
                justify-content: center;
                align-items: center;
                padding: 20px;
            }

            .detail-modal {
                background: #fff;
                width: 100%;
                max-width: 600px;
                max-height: 80vh;
                border-radius: 24px;
                overflow: hidden;
                display: flex;
                flex-direction: column;
                box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.25);
                animation: modalIn 0.3s ease-out;
            }

            @keyframes modalIn {
                from {
                    opacity: 0;
                    transform: scale(0.95) translateY(20px);
                }

                to {
                    opacity: 1;
                    transform: scale(1) translateY(0);
                }
            }

            .modal-header {
                padding: 24px;
                background: #fff;
                border-bottom: 1px solid #f1f5f9;
                display: flex;
                justify-content: space-between;
                align-items: center;
            }

            .modal-title {
                font-size: 18px;
                font-weight: 700;
                color: var(--text-main);
            }

            .modal-close {
                width: 32px;
                height: 32px;
                border-radius: 50%;
                background: #f1f5f9;
                display: flex;
                align-items: center;
                justify-content: center;
                cursor: pointer;
                color: var(--text-muted);
                transition: all 0.2s;
            }

            .modal-close:hover {
                background: var(--danger);
                color: white;
            }

            .modal-body {
                padding: 0;
                overflow-y: auto;
            }

            .detail-table {
                width: 100%;
                border-collapse: collapse;
            }

            .detail-table th {
                padding: 16px 24px;
                background: #f8fafc;
                font-size: 12px;
                font-weight: 700;
                color: var(--text-muted);
                text-transform: uppercase;
                letter-spacing: 0.5px;
                position: sticky;
                top: 0;
            }

            .detail-table td {
                padding: 16px 24px;
                border-bottom: 1px solid #f1f5f9;
                font-size: 14px;
                color: var(--text-main);
                font-weight: 500;
            }

            .detail-table tr:hover td {
                background: #fcfdfe;
            }

            .status-badge {
                padding: 6px 12px;
                border-radius: 8px;
                font-size: 11px;
                font-weight: 700;
                text-transform: uppercase;
                letter-spacing: 0.5px;
                display: inline-block;
                min-width: 80px;
            }

            .status-Present {
                background: rgba(6, 214, 160, 0.1);
                color: #059669;
            }

            .status-Absent {
                background: rgba(239, 71, 111, 0.1);
                color: #dc2626;
            }

            .status-Holiday {
                background: rgba(255, 209, 102, 0.1);
                color: #d97706;
            }

            /* Helpers */
            .text-center {
                text-align: center;
            }

            .p-40 {
                padding: 40px;
            }

            @keyframes fadeInUp {
                from {
                    opacity: 0;
                    transform: translateY(20px);
                }

                to {
                    opacity: 1;
                    transform: translateY(0);
                }
            }
        </style>

        <div class="attendance-container">
            <div class="report-header">
                <div class="header-left">
                    <h1><i class="fa-solid fa-calendar-check"></i> Attendance</h1>
                    <p>Monthly overview of your academic presence and engagement</p>
                </div>
            </div>

            <div id="summary-container" class="summary-grid">
                <!-- Loading Skeletons -->
                <div class="month-card">
                    <div class="p-40 text-center"><i class="fa-solid fa-circle-notch fa-spin"></i></div>
                </div>
                <div class="month-card">
                    <div class="p-40 text-center"><i class="fa-solid fa-circle-notch fa-spin"></i></div>
                </div>
                <div class="month-card">
                    <div class="p-40 text-center"><i class="fa-solid fa-circle-notch fa-spin"></i></div>
                </div>
            </div>
        </div>

        <!-- Detail Modal -->
        <div id="detail-modal-overlay" class="detail-modal-overlay" onclick="closeModal(event)">
            <div class="detail-modal" onclick="event.stopPropagation()">
                <div class="modal-header">
                    <span id="modal-title" class="modal-title">Attendance Details</span>
                    <div class="modal-close" onclick="closeModal(event)">
                        <i class="fa-solid fa-xmark"></i>
                    </div>
                </div>
                <div id="modal-body" class="modal-body">
                    <table class="detail-table">
                        <thead>
                            <tr>
                                <th style="width: 50px;">Sr</th>
                                <th class="text-center">Date</th>
                                <th class="text-center">Status</th>
                            </tr>
                        </thead>
                        <tbody id="detail-table-body">
                            <!-- Content via JS -->
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
        <script type="text/javascript">
            $(document).ready(function () {
                fngetdata2();

                // Close modal on Escape key
                $(document).keydown(function (e) {
                    if (e.keyCode === 27) closeModal();
                });
            });

            function fngetdata2() {
                $.ajax({
                    type: "POST",
                    data: "{}",
                    url: "StudentAttendanceReport.aspx/GetStudentDetails2",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('#summary-container').empty();
                        if (msg && msg.d && msg.d.length > 0) {
                            $.each(msg.d, function (index, item) {
                                renderMonthCard(item, index);
                            });
                        } else {
                            $('#summary-container').append(`
                            <div class="month-card" style="grid-column: 1 / -1;">
                                <div class="p-40 text-center" style="grid-column: 1 / -1;">
                                    <i class="fa-solid fa-folder-open" style="font-size: 40px; color: #cbd5e1; margin-bottom: 15px;"></i>
                                    <p style="color: #64748b;">No attendance records found for this year.</p>
                                </div>
                            </div>
                        `);
                        }
                    },
                    error: function (xhr) {
                        console.error("Fetch Error:", xhr);
                    }
                });
            }

            function renderMonthCard(item, index) {
                // Mapping (with weird names from backend)
                const month = item.institute; // Month Name
                const total = item.GrandUniform; // Total Days
                const present = item.SingleMonthFee; // Present
                const absent = item.GrandBook; // Absent
                const avg = parseInt(item.ComputerMonth) || 0; // Average %
                const id = item.totalcardAmount; // ID for drill-down

                const card = `
                <div class="month-card" style="animation: fadeInUp 0.4s ease forwards; animation-delay: ${index * 0.1}s; opacity: 0;">
                    <div class="card-top">
                        <span class="month-name">${month}</span>
                        <span class="avg-badge">${avg}% Score</span>
                    </div>
                    
                    <div class="progress-container">
                        <div class="progress-bar" style="width: ${avg}%"></div>
                    </div>

                    <div class="stats-row">
                        <div class="stat-item" onclick="fetchDrillDown('${id}', 'total', '${month}')">
                            <span class="stat-val val-total">${total}</span>
                            <span class="stat-lbl">Total</span>
                        </div>
                        <div class="stat-item" onclick="fetchDrillDown('${id}', 'present', '${month}')">
                            <span class="stat-val val-present">${present}</span>
                            <span class="stat-lbl">Present</span>
                        </div>
                        <div class="stat-item" onclick="fetchDrillDown('${id}', 'absent', '${month}')">
                            <span class="stat-val val-absent">${absent}</span>
                            <span class="stat-lbl">Absent</span>
                        </div>
                    </div>
                </div>
            `;
                $('#summary-container').append(card);
            }

            function fetchDrillDown(id, type, month) {
                let url = "StudentAttendanceReport.aspx/GetStudentattendenceDetails2"; // Total
                let titlePrefix = "Total Days - ";

                if (type === 'present') {
                    url = "StudentAttendanceReport.aspx/GetStudentpresentattendenceDetails2";
                    titlePrefix = "Present Days - ";
                } else if (type === 'absent') {
                    url = "StudentAttendanceReport.aspx/GetStudentabsentattendenceDetails2";
                    titlePrefix = "Absent Days - ";
                }

                $('#modal-title').text(titlePrefix + month);
                $('#detail-table-body').html('<tr><td colspan="3" class="text-center p-40"><i class="fa-solid fa-spinner fa-spin"></i> Loading...</td></tr>');
                $('#detail-modal-overlay').css('display', 'flex').hide().fadeIn(200);
                $('body').css('overflow', 'hidden');

                $.ajax({
                    type: "POST",
                    data: JSON.stringify({ val: id }),
                    url: url,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('#detail-table-body').empty();
                        if (msg && msg.d && msg.d.length > 0) {
                            $.each(msg.d, function (idx, entry) {
                                const statusText = entry.AM || 'Present';
                                const statusClass = "status-" + statusText;

                                let displayDate = entry.state || '';
                                if (displayDate.includes('/')) {
                                    const parts = displayDate.split('/');
                                    if (parts.length === 3 && parts[2].length === 2) {
                                        displayDate = parts[0] + '/' + parts[1] + '/20' + parts[2];
                                    }
                                }

                                const row = `
                                <tr>
                                    <td class="text-center">${idx + 1}</td>
                                    <td class="text-center">${displayDate}</td>
                                    <td class="text-center">
                                        <span class="status-badge ${statusClass}">${statusText}</span>
                                    </td>
                                </tr>
                            `;
                                $('#detail-table-body').append(row);
                            });
                        } else {
                            $('#detail-table-body').append('<tr><td colspan="3" class="text-center p-40">No records found.</td></tr>');
                        }
                    },
                    error: function (xhr) {
                        console.error("Drill Error:", xhr);
                        $('#detail-table-body').html(`<tr><td colspan="3" class="text-center p-40" style="color: var(--danger)">Failed to load data.</td></tr>`);
                    }
                });
            }

            function closeModal() {
                $('#detail-modal-overlay').fadeOut(200);
                $('body').css('overflow', 'auto');
            }
        </script>
    </asp:Content>