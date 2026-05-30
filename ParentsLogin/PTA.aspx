<%@ Page Title="PTA Meetings" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="PTA.aspx.cs" Inherits="ParentsLogin_PTA" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap" rel="stylesheet">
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
            margin-bottom: 30px;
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
            transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
            position: relative;
            overflow: hidden;
            display: flex;
            flex-direction: row;
            align-items: flex-start;
            gap: 25px;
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
            min-width: 0; /* Prevents flex flex-wrap issues */
        }

        .notice-header-row {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 15px;
        }

        .notice-subject {
            font-size: 20px;
            font-weight: 700;
            color: var(--text-main);
            margin: 0;
            line-height: 1.3;
            word-break: break-word;
        }

        .notice-badge {
            background: #eef2ff;
            color: var(--primary-color);
            padding: 5px 14px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
            text-transform: uppercase;
            white-space: nowrap;
            flex-shrink: 0;
        }

        .notice-body {
            font-size: 15px;
            color: #4a5568;
            line-height: 1.6;
            white-space: pre-wrap;
        }

        .notice-footer {
            margin-top: 5px;
            padding-top: 15px;
            border-top: 1px dashed #e2e8f0;
            display: flex;
            align-items: center;
            gap: 25px;
            flex-wrap: wrap;
        }

        .footer-item {
            display: flex;
            align-items: center;
            gap: 6px;
            font-size: 13px;
            color: var(--text-muted);
            font-weight: 500;
        }

        .footer-item i {
            color: var(--accent-color);
            font-size: 15px;
        }

        /* Loading Skeleton */
        .skeleton {
            background: #eee;
            background: linear-gradient(110deg, #ececec 8%, #f5f5f5 18%, #ececec 33%);
            border-radius: 10px;
            background-size: 200% 100%;
            animation: 1.5s shine linear infinite;
        }

        @keyframes shine {
            to {
                background-position-x: -200%;
            }
        }

        .no-data {
            text-align: center;
            padding: 80px 20px;
            background: white;
            border-radius: 20px;
            border: 2px dashed #e2e8f0;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
        }

        .no-data i {
            font-size: 60px;
            color: #cbd5e0;
            margin-bottom: 20px;
        }

        @media (max-width: 768px) {
            .notice-card-horizontal {
                flex-direction: column;
                padding: 20px;
            }
            .notice-date-box {
                width: 100%;
                flex-direction: row;
                height: auto;
                padding: 12px;
                gap: 15px;
                background: linear-gradient(90deg, rgba(67, 97, 238, 0.1) 0%, rgba(63, 55, 201, 0.05) 100%);
            }
            .notice-date-box .month, .notice-date-box .year { margin: 0; }
            .notice-header-row {
                flex-direction: column;
            }
            .notice-badge {
                align-self: flex-start;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="notices-page-container">
        <div class="page-header">
            <div class="header-title">
                <i class="fa-solid fa-users"></i>
                <div class="header-text">
                    <h1>PTA Meetings</h1>
                    <p>Stay updated with Parent-Teacher Association activities</p>
                </div>
            </div>
        </div>

        <div id="notices-container" class="notices-list">
            <!-- Loading Skeletons -->
            <div class="notice-card-horizontal">
                <div class="skeleton" style="width: 90px; height: 90px; flex-shrink: 0; border-radius: 12px;"></div>
                <div class="notice-details">
                    <div class="notice-header-row">
                        <div class="skeleton" style="height: 24px; width: 60%;"></div>
                        <div class="skeleton" style="height: 24px; width: 100px; border-radius: 20px;"></div>
                    </div>
                    <div class="skeleton" style="height: 48px; width: 100%;"></div>
                    <div class="skeleton" style="height: 20px; width: 40%; margin-top: 5px;"></div>
                </div>
            </div>
            <div class="notice-card-horizontal">
                <div class="skeleton" style="width: 90px; height: 90px; flex-shrink: 0; border-radius: 12px;"></div>
                <div class="notice-details">
                    <div class="notice-header-row">
                        <div class="skeleton" style="height: 24px; width: 60%;"></div>
                        <div class="skeleton" style="height: 24px; width: 100px; border-radius: 20px;"></div>
                    </div>
                    <div class="skeleton" style="height: 48px; width: 100%;"></div>
                    <div class="skeleton" style="height: 20px; width: 40%; margin-top: 5px;"></div>
                </div>
            </div>
        </div>
    </div>

    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            getexistingnews();
        });

        function getexistingnews() {
            $.ajax({
                type: "POST",
                url: "PTA.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#notices-container').empty();
                    
                    if (msg && msg.d && msg.d.length > 0) {
                        $.each(msg.d, function (index, item) {
                            renderNoticeCard(item, index);
                        });
                    } else {
                        $('#notices-container').append(`
                            <div class="no-data">
                                <i class="fa-solid fa-folder-open"></i>
                                <h3>No PTA Meetings Found</h3>
                                <p>There are no active PTA meetings at the moment. Please check back later.</p>
                            </div>
                        `);
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Error fetching PTA meetings:", error);
                    $('#notices-container').html(`
                        <div class="no-data" style="border-color: #feb2b2; background: #fff5f5;">
                            <i class="fa-solid fa-circle-exclamation" style="color: #f56565;"></i>
                            <h3>Error Loading Meetings</h3>
                            <p>Something went wrong while fetching the PTA meetings. Please try refreshing the page.</p>
                        </div>
                    `);
                }
            });
        }

        function renderNoticeCard(item, index) {
            const dateStr = item.Date || 'N/A';
            const timeStr = item.Time || '';
            const subject = (item.Subject || 'No Subject').toUpperCase();
            const message = item.School || ''; 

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

            let timeHtml = '';
            if (timeStr) {
                timeHtml = `<div class="footer-item"><i class="fa-regular fa-clock"></i><span>${timeStr}</span></div>`;
            }

            const card = `
                <div class="notice-card-horizontal" style="animation: fadeInUp 0.5s ease forwards; animation-delay: ${index * 0.1}s; opacity: 0;">
                    
                    <div class="notice-date-box">
                        <span class="month">${monthStr}</span>
                        <span class="day">${dayStr}</span>
                        <span class="year">${yearStr}</span>
                    </div>

                    <div class="notice-details">
                        <div class="notice-header-row">
                            <h3 class="notice-subject">${subject}</h3>
                            <span class="notice-badge">Meeting</span>
                        </div>
                        <div class="notice-body">${message}</div>
                        
                        <div class="notice-footer">
                            <div class="footer-item">
                                <i class="fa-solid fa-users"></i>
                                <span>Parent-Teacher Association</span>
                            </div>
                            ${timeHtml}
                            <div class="footer-item" style="display: none;">
                                <i class="fa-regular fa-calendar-check"></i>
                                <span>${rawFormatted}</span>
                            </div>
                        </div>
                    </div>

                </div>
            `;
            
            $('#notices-container').append(card);
        }
    </script>

    <style>
        @keyframes fadeInUp {
            from {
                opacity: 0;
                transform: translateX(-20px);
            }
            to {
                opacity: 1;
                transform: translateX(0);
            }
        }
    </style>
</asp:Content>
