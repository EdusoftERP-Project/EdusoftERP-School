<%@ Page Title="Newsletters" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="video.aspx.cs" Inherits="Master_video" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap" rel="stylesheet">
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />

    <style type="text/css">
        :root {
            --primary-color: #6366f1; /* Indigo */
            --secondary-color: #4f46e5;
            --accent-color: #818cf8;
            --bg-light: #e0e7ff;
            --text-main: #1e293b;
            --text-muted: #64748b;
            --glass-bg: rgba(255, 255, 255, 0.95);
            --shadow-soft: 0 10px 30px rgba(0, 0, 0, 0.05);
            --card-radius: 16px;
        }

        .notices-page-container {
            padding: 30px;
            background: linear-gradient(135deg, #e0e7ff 0%, #ffffff 100%);
            background-image: radial-gradient(circle at 2px 2px, rgba(99, 102, 241, 0.05) 1px, transparent 0);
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
            border-bottom: 2px solid #a5b4fc;
        }

        .header-title {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .header-title i {
            font-size: 28px;
            color: var(--secondary-color);
            background: rgba(99, 102, 241, 0.15);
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

        .header-actions {
            display: flex;
            align-items: center;
            gap: 15px;
            background: var(--glass-bg);
            padding: 8px 15px;
            border-radius: 12px;
            box-shadow: var(--shadow-soft);
            border: 1px solid rgba(255, 255, 255, 0.5);
        }

        .header-actions select {
            padding: 8px 15px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-size: 14px;
            font-family: inherit;
            color: var(--text-main);
            outline: none;
            background: #ffffff;
            cursor: pointer;
            transition: all 0.3s ease;
        }

        .header-actions select:focus {
            border-color: var(--primary-color);
            box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.2);
        }

        .content-wrapper {
            max-width: 900px;
            margin: 0 auto;
            width: 100%;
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
            align-items: stretch;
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
            transform: translateY(-3px);
            box-shadow: 0 15px 35px rgba(99, 102, 241, 0.15), 0 5px 15px rgba(0, 0, 0, 0.05);
            border-color: rgba(99, 102, 241, 0.3);
            background: #ffffff;
        }

        .notice-icon-box {
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            background: linear-gradient(135deg, rgba(99, 102, 241, 0.1) 0%, rgba(79, 70, 229, 0.15) 100%);
            border-radius: 12px;
            min-width: 90px;
            color: var(--secondary-color);
            flex-shrink: 0;
            border: 1px solid rgba(99, 102, 241, 0.15);
            font-size: 38px;
        }

        .notice-details {
            flex-grow: 1;
            display: flex;
            flex-direction: column;
            gap: 8px;
            min-width: 0;
            padding-right: 15px;
            justify-content: center;
        }

        .notice-header-row {
            display: flex;
            align-items: center;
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
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
            text-transform: uppercase;
            white-space: nowrap;
            background: #f1f5f9;
            color: #475569;
            border: 1px solid #cbd5e1;
            display: flex;
            align-items: center;
            gap: 6px;
        }

        .card-actions {
            display: flex;
            align-items: center;
            padding-left: 20px;
            border-left: 1px dashed #e2e8f0;
        }

        .modern-btn {
            background: var(--primary-color);
            color: white;
            border: none;
            padding: 12px 20px;
            border-radius: 10px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            text-decoration: none;
            transition: all 0.3s ease;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            white-space: nowrap;
        }

        .modern-btn:hover {
            background: var(--secondary-color);
            transform: translateY(-2px);
            box-shadow: 0 8px 15px rgba(99, 102, 241, 0.25);
            color: white;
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

        /* Loading Skeleton Animation */
        .skeleton {
            background: #e2e8f0;
            position: relative;
            overflow: hidden;
            border-radius: 8px;
        }

        .skeleton::after {
            content: "";
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: linear-gradient(90deg, transparent, rgba(255, 255, 255, 0.4), transparent);
            animation: shimmer 1.5s infinite;
        }

        @keyframes shimmer {
            0% { transform: translateX(-100%); }
            100% { transform: translateX(100%); }
        }

        @keyframes fadeInUp {
            from { opacity: 0; transform: translateY(20px); }
            to { opacity: 1; transform: translateY(0); }
        }

        @media (max-width: 768px) {
            .page-header { flex-direction: column; align-items: flex-start; gap: 15px; }
            .header-actions { width: 100%; justify-content: space-between; }
            .notice-card-horizontal { flex-direction: column; padding: 20px; }
            .notice-icon-box { width: 100%; flex-direction: row; height: 70px; gap: 15px; }
            .notice-header-row { flex-direction: column; align-items: flex-start; }
            .card-actions { border-left: none; border-top: 1px dashed #e2e8f0; padding-left: 0; padding-top: 15px; margin-top: 10px; width: 100%; justify-content: flex-end; }
        }
    </style>

    <script type="text/javascript">
        // Shim $.browser for legacy compatibility if external plugins are used
        jQuery.browser = jQuery.browser || {};
        (function () {
            jQuery.browser.msie = jQuery.browser.msie !== undefined ? jQuery.browser.msie : /(msie|trident)/i.test(navigator.userAgent);
            jQuery.browser.version = jQuery.browser.version || (/(?:msie |rv:)(\d+(\.\d+)?)/i.test(navigator.userAgent) ? RegExp.$1 : "0");
        })();

        $(document).ready(function () {
            // Populate Month Dropdown
            const months = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
            const $ddlMonth = $('#ddlMonth');
            
            const currentMonthName = months[new Date().getMonth()];
            
            months.forEach(function(month) {
                const isSelected = (month === currentMonthName) ? 'selected' : '';
                $ddlMonth.append(`<option value="${month}" ${isSelected}>${month}</option>`);
            });

            // Trigger fetch on load
            fetchNewsletters(currentMonthName);

            // Trigger fetch on select change
            $ddlMonth.on('change', function() {
                fetchNewsletters($(this).val());
            });
        });

        function fetchNewsletters(month) {
            const $container = $('#videoList');
            
            // Show skeleton loader
            $container.empty().append(`
                <div class="notice-card-horizontal">
                    <div class="notice-icon-box skeleton"></div>
                    <div class="notice-details">
                        <div class="skeleton" style="height: 24px; width: 60%; margin-bottom: 10px;"></div>
                        <div class="skeleton" style="height: 16px; width: 30%;"></div>
                    </div>
                    <div class="card-actions">
                        <div class="skeleton" style="height: 40px; width: 100px; border-radius: 10px;"></div>
                    </div>
                </div>
            `);

            $.ajax({
                type: "POST",
                url: "video.aspx/GetNewsletterDetails",
                data: JSON.stringify({ month: month }),
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (res) {
                    $container.empty();
                    
                    if (res && res.d && res.d[0] && res.d[0].error) {
                         $container.append(`
                            <div class="no-data">
                                <i class="fa-solid fa-triangle-exclamation" style="color: #6366f1;"></i>
                                <h3>Data Error</h3>
                                <p>${res.d[0].error}</p>
                            </div>
                        `);
                        return;
                    }

                    const items = res.d || [];
                    
                    if (items.length > 0) {
                        items.forEach(function (item, index) {
                            renderNewsletterCard(item, index, $container);
                        });
                    } else {
                        $container.append(`
                            <div class="no-data">
                                <i class="fa-solid fa-envelope-open-text"></i>
                                <h3>No Newsletters Found</h3>
                                <p>There are no newsletters uploaded for ${month}.</p>
                            </div>
                        `);
                    }
                },
                error: function (err) {
                    $container.empty().append(`
                        <div class="no-data">
                            <i class="fa-solid fa-triangle-exclamation" style="color: #6366f1;"></i>
                            <h3>Connection Error</h3>
                            <p>Failed to connect to the server.</p>
                        </div>
                    `);
                }
            });
        }

        function renderNewsletterCard(item, index, $container) {
            const fileName = item.FileName || "Untitled Newsletter";
            let filePath = item.FilePath || "#";
            const uploadDate = item.Date || "--";
            
            // Auto-append https:// if missing from GDrive URL to prevent relative URL redirection
            if (filePath && filePath !== "#" && !filePath.toLowerCase().startsWith('http')) {
                filePath = "https://" + filePath;
            }

            const card = `
                <div class="notice-card-horizontal" style="animation-delay: ${index * 0.1}s;">
                    <div class="notice-icon-box">
                        <i class="fa-solid fa-envelope-open-text"></i>
                    </div>

                    <div class="notice-details">
                        <div class="notice-header-row">
                            <h3 class="notice-subject">${fileName}</h3>
                        </div>
                        <div style="font-size: 13px; color: var(--text-muted); margin-top: 5px; display: flex; align-items: center; gap: 8px;">
                            <i class="fa-regular fa-calendar-days"></i> Uploaded: ${uploadDate}
                        </div>
                    </div>

                    <div class="card-actions">
                        <a href="${filePath}" target="_blank" class="modern-btn">
                            <i class="fa-solid fa-file-pdf"></i> Read Newsletter
                        </a>
                    </div>
                </div>
            `;
            $container.append(card);
        }
    </script>
    
    <div class="notices-page-container">
        <div class="page-header">
            <div class="header-title">
                <i class="fa-solid fa-envelope-open-text"></i>
                <div class="header-text">
                    <h1>Newsletters</h1>
                    <p>Read monthly updates, announcements, and school reports</p>
                </div>
            </div>
            <div class="header-actions">
                <i class="fa-solid fa-filter" style="color: var(--text-muted);"></i>
                <select id="ddlMonth">
                    <!-- Javascript populates standard months here -->
                </select>
            </div>
        </div>

        <div class="content-wrapper">
            <div id="videoList" class="notices-list">
                <!-- Data populated dynamically via AJAX -->
            </div>
        </div>
    </div>
</asp:Content>
