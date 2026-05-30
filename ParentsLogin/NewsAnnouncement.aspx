<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="NewsAnnouncement.aspx.cs" Inherits="ParentsLogin_NewsAnnouncement" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
        <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&display=swap"
            rel="stylesheet">

        <style type="text/css">
            :root {
                --primary: #4361ee;
                --primary-light: rgba(67, 97, 238, 0.1);
                --success: #06d6a0;
                --warning: #ffd166;
                --card-bg: #ffffff;
                --text-main: #1e293b;
                --text-muted: #64748b;
                --border: #eef2f7;
            }

            .news-container {
                padding: 30px;
                background: #f8fafc;
                min-height: calc(100vh - 80px);
                font-family: 'Inter', sans-serif;
                background-image: radial-gradient(#e2e8f0 1px, transparent 1px);
                background-size: 20px 20px;
            }

            .header-section {
                margin-bottom: 30px;
            }

            .title-box h1 {
                font-size: 24px;
                font-weight: 800;
                color: var(--text-main);
                margin: 0;
                display: flex;
                align-items: center;
                gap: 12px;
            }

            .title-box h1 i {
                color: var(--primary);
                background: var(--primary-light);
                padding: 10px;
                border-radius: 12px;
            }

            .news-grid {
                display: grid;
                grid-template-columns: repeat(auto-fill, minmax(400px, 1fr));
                gap: 24px;
            }

            .announcement-card {
                background: var(--card-bg);
                border-radius: 20px;
                padding: 24px;
                border: 1px solid var(--border);
                box-shadow: 0 4px 15px rgba(0, 0, 0, 0.02);
                transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
                display: flex;
                flex-direction: column;
                gap: 15px;
                position: relative;
                overflow: hidden;
                animation: fadeInUp 0.5s ease-out forwards;
                opacity: 0;
            }

            .announcement-card:hover {
                transform: translateY(-5px);
                box-shadow: 0 15px 35px rgba(0, 0, 0, 0.08);
                border-color: var(--primary);
            }

            .card-header {
                display: flex;
                justify-content: space-between;
                align-items: flex-start;
            }

            .date-badge {
                background: #f1f5f9;
                color: var(--text-muted);
                padding: 6px 14px;
                border-radius: 10px;
                font-size: 12px;
                font-weight: 700;
                display: flex;
                align-items: center;
                gap: 6px;
            }

            .type-icon {
                font-size: 20px;
                color: var(--primary);
                opacity: 0.2;
                position: absolute;
                right: 20px;
                bottom: 20px;
            }

            .announcement-title {
                font-size: 17px;
                font-weight: 700;
                color: var(--text-main);
                line-height: 1.5;
                margin: 0;
            }

            .card-footer {
                margin-top: auto;
                border-top: 1px solid #f1f5f9;
                padding-top: 15px;
                display: flex;
                align-items: center;
                gap: 10px;
            }

            .status-dot {
                width: 8px;
                height: 8px;
                border-radius: 50%;
                background: var(--success);
                box-shadow: 0 0 0 4px rgba(6, 214, 160, 0.1);
            }

            .status-text {
                font-size: 12px;
                font-weight: 600;
                color: var(--text-muted);
                text-transform: uppercase;
                letter-spacing: 0.5px;
            }

            /* Loading & Empty States */
            .loading-box {
                grid-column: 1 / -1;
                padding: 80px;
                text-align: center;
                background: white;
                border-radius: 20px;
                border: 1px dashed var(--border);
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

            @media (max-width: 600px) {
                .news-grid {
                    grid-template-columns: 1fr;
                }
            }
        </style>

        <div class="news-container">
            <div class="header-section">
                <div class="title-box">
                    <h1><i class="fa-solid fa-bullhorn"></i> Announcements</h1>
                    <p style="color: var(--text-muted); margin-top: 5px; font-size: 14px;">Keep track of the latest
                        updates and school news</p>
                </div>
            </div>

            <div id="news-grid" class="news-grid">
                <div class="loading-box">
                    <i class="fa-solid fa-circle-notch fa-spin fa-2x" style="color: var(--primary)"></i>
                    <p style="margin-top: 15px; color: var(--text-muted); font-weight: 600;">Fetching announcements...
                    </p>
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
                    url: "NewsAnnouncement.aspx/getdetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        const grid = $('#news-grid').empty();
                        if (msg && msg.d && msg.d.length > 0) {
                            $.each(msg.d, function (index, item) {
                                const card = `
                                <div class="announcement-card" style="animation-delay: ${index * 0.1}s">
                                    <div class="card-header">
                                        <div class="date-badge">
                                            <i class="fa-regular fa-calendar"></i>
                                            ${item.Date}
                                        </div>
                                    </div>
                                    <h3 class="announcement-title">${item.Subject}</h3>
                                    <i class="fa-solid fa-quote-right type-icon"></i>
                                    <div class="card-footer">
                                        <div class="status-dot"></div>
                                        <span class="status-text">Official Update</span>
                                    </div>
                                </div>
                            `;
                                grid.append(card);
                            });
                        } else {
                            grid.append(`
                            <div class="loading-box">
                                <i class="fa-solid fa-folder-open fa-3x" style="color: #cbd5e1; margin-bottom: 20px;"></i>
                                <p style="color: var(--text-muted); font-weight: 600;">No announcements posted yet.</p>
                            </div>
                        `);
                        }
                    },
                    error: function () {
                        $('#news-grid').html(`
                        <div class="loading-box">
                            <i class="fa-solid fa-triangle-exclamation fa-3x" style="color: var(--danger); margin-bottom: 20px;"></i>
                            <p style="color: var(--text-muted); font-weight: 600;">Unable to connect to service. Try again later.</p>
                        </div>
                    `);
                    }
                });
            }
        </script>
    </asp:Content>