<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Homeworklist.aspx.cs" Inherits="ParentsLogin_Homeworklist" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
        <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800;900&display=swap"
            rel="stylesheet">

        <style type="text/css">
            :root {
                --primary: #4361ee;
                --primary-glow: rgba(67, 97, 238, 0.4);
                --secondary: #4cc9f0;
                --glass-bg: rgba(255, 255, 255, 0.7);
                --glass-border: rgba(255, 255, 255, 0.4);
                --text-main: #0f172a;
                --text-muted: #475569;
                --neon-danger: #ef476f;
                --neon-success: #06d6a0;
            }

            .homework-wrapper {
                padding: 40px 20px;
                min-height: calc(100vh - 80px);
                font-family: 'Inter', sans-serif;
                position: relative;
                background: #f1f5f9;
                overflow: hidden;
            }

            /* Animated Background Atmosphere */
            .bg-orb {
                position: absolute;
                width: 700px;
                height: 700px;
                background: radial-gradient(circle, var(--primary-glow), transparent 70%);
                z-index: 0;
                opacity: 0.15;
                pointer-events: none;
                animation: atmosfera 30s infinite alternate ease-in-out;
            }
            .orb-1 { top: -200px; right: -100px; background: radial-gradient(circle, rgba(168, 85, 247, 0.3), transparent 70%); }
            .orb-2 { bottom: -200px; left: -100px; background: radial-gradient(circle, rgba(34, 211, 238, 0.2), transparent 70%); animation-delay: -10s; }

            @keyframes atmosfera {
                0% { transform: translate(0, 0) rotate(0deg) scale(1); }
                100% { transform: translate(100px, 100px) rotate(180deg) scale(1.3); }
            }

            .content-container {
                position: relative;
                z-index: 1;
                max-width: 1300px;
                margin: 0 auto;
            }

            .hub-header {
                text-align: left;
                margin-bottom: 50px;
                display: flex;
                align-items: center;
                gap: 20px;
                padding-left: 10px;
            }

            .header-icon-box {
                width: 65px;
                height: 65px;
                background: linear-gradient(135deg, var(--primary), var(--secondary));
                border-radius: 18px;
                display: flex;
                align-items: center;
                justify-content: center;
                color: #fff;
                font-size: 28px;
                box-shadow: 0 10px 25px var(--primary-glow);
            }

            .header-text-group h1 {
                font-size: 38px;
                font-weight: 900;
                color: var(--text-main);
                margin: 0;
                letter-spacing: -1.5px;
                line-height: 1;
            }

            .header-text-group p {
                font-size: 15px;
                color: var(--text-muted);
                font-weight: 600;
                margin: 8px 0 0 0;
            }

            .homework-grid {
                display: grid;
                grid-template-columns: repeat(auto-fill, minmax(500px, 1fr));
                gap: 30px;
            }

            .glass-hw-card {
                background: var(--glass-bg);
                backdrop-filter: blur(25px);
                -webkit-backdrop-filter: blur(25px);
                border: 1px solid var(--glass-border);
                border-radius: 40px;
                box-shadow: 0 15px 45px rgba(0,0,0,0.03);
                transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
                display: flex;
                flex-direction: column;
                animation: bounceIn 0.8s ease-out forwards;
                opacity: 0;
            }

            @keyframes bounceIn {
                from { opacity: 0; transform: translateY(40px) scale(0.98); }
                to { opacity: 1; transform: translateY(0) scale(1); }
            }

            .glass-hw-card:hover {
                transform: translateY(-10px) scale(1.02);
                background: rgba(255, 255, 255, 0.85);
                box-shadow: 0 30px 60px rgba(99, 102, 241, 0.15);
                border-color: rgba(99, 102, 241, 0.4);
            }

            .due-neon {
                background: #fff;
                padding: 6px 16px;
                border-radius: 50px;
                font-size: 11px;
                font-weight: 850;
                text-transform: uppercase;
                letter-spacing: 1px;
                display: flex;
                align-items: center;
                gap: 8px;
                box-shadow: 0 5px 15px rgba(0,0,0,0.05);
                border: 1px solid rgba(0,0,0,0.03);
            }
            .due-urgent { color: var(--neon-danger); border-color: rgba(239, 71, 111, 0.2); }

            .media-dock {
                display: flex;
                gap: 15px;
                flex-wrap: wrap;
            }

            .dock-btn {
                padding: 12px 22px;
                border-radius: 15px;
                font-size: 13px;
                font-weight: 800;
                text-decoration: none !important;
                transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
                display: flex;
                align-items: center;
                gap: 10px;
                border: 1px solid rgba(0,0,0,0.05);
                box-shadow: 0 4px 10px rgba(0,0,0,0.03);
            }

            .dock-btn:hover {
                transform: translateY(-5px);
                box-shadow: 0 10px 20px rgba(0,0,0,0.1);
            }

            .btn-pdf { background: #e0f2fe; color: #0369a1; }
            .btn-img { background: #f0fdf4; color: #15803d; }
            .btn-vid { background: #fff7ed; color: #c2410c; }

            .yt-frame-lux {
                width: 100%;
                border-radius: 25px;
                overflow: hidden;
                background: #000;
                box-shadow: 0 15px 45px rgba(0,0,0,0.3);
                margin-top: 30px;
                position: relative;
            }

            .player-controls-content {
                position: relative;
                width: 100%;
                padding-top: 56.25%; /* 16:9 Aspect Ratio */
            }

            .player-controls-content iframe {
                position: absolute;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                border: none;
            }

            .empty-state-lux {
                grid-column: 1 / -1;
                padding: 100px;
                text-align: center;
            }

            @media (max-width: 650px) {
                .homework-grid { grid-template-columns: 1fr; }
                .hub-header { flex-direction: column; text-align: center; align-items: center; }
                .header-text-group h1 { font-size: 32px; }
                .glass-hw-card { padding: 25px; border-radius: 30px; }
            }
        </style>

        <div class="homework-wrapper">
            <div class="bg-orb orb-1"></div>
            <div class="bg-orb orb-2"></div>

            <div class="content-container">
                <div class="hub-header">
                    <div class="header-icon-box">
                        <i class="fa-solid fa-book-bookmark"></i>
                    </div>
                    <div class="header-text-group">
                        <h1>Homework</h1>
                        <p>Analyze your tasks and stay ahead of your learning cycle</p>
                    </div>
                </div>

                <div id="homework-grid" class="homework-grid">
                    <div class="empty-state-lux">
                        <i class="fa-solid fa-atom fa-spin fa-4x" style="color: var(--primary)"></i>
                        <p style="margin-top: 25px; color: var(--text-muted); font-weight: 750; letter-spacing: 1px;">SYNCING ASSIGNMENTS...</p>
                    </div>
                </div>
            </div>
        </div>

        <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
        <script type="text/javascript">
            $(document).ready(function () {
                existhlydetail();
            });

            function existhlydetail() {
                $.ajax({
                    type: "POST",
                    url: "Homeworklist.aspx/existholydetail",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        const grid = $('#homework-grid').empty();
                        if (msg && msg.d && msg.d.length > 0) {
                            $.each(msg.d, function (index, item) {
                                renderHWCard(grid, item, index);
                            });
                        } else {
                            grid.append(`
                            <div class="empty-state-lux">
                                <i class="fa-solid fa-face-party fa-4x" style="color: var(--primary); opacity: 0.3; margin-bottom: 20px;"></i>
                                <h3 style="color: var(--text-main); font-weight: 900; font-size: 24px;">Workspace Empty</h3>
                                <p style="color: var(--text-muted); font-weight: 600;">No pending homework for this cycle. Relish your free time!</p>
                            </div>
                        `);
                        }
                    },
                    error: function () {
                        $('#homework-grid').html(`
                        <div class="empty-state-lux">
                            <i class="fa-solid fa-triangle-exclamation fa-3x" style="color: var(--neon-danger); margin-bottom: 20px;"></i>
                            <p style="color: var(--text-muted); font-weight: 600;">System issue detected. Try refreshing the page or checking your connection.</p>
                        </div>
                    `);
                    }
                });
            }

            function renderHWCard(grid, item, index) {
                let videoHtml = '';
                if (item.LeaveReason) {
                    const vidId = getYouTubeID(item.LeaveReason);
                    if (vidId) {
                        videoHtml = `
                        <div class="yt-frame-lux">
                            <div class="player-controls-content">
                                <iframe src="https://www.youtube.com/embed/${vidId}?modestbranding=1&rel=0" allowfullscreen></iframe>
                            </div>
                        </div>
                    `;
                    }
                }

                const card = `
                <div class="glass-hw-card" style="animation-delay: ${index * 0.1}s; padding: 40px;">
                    <div style="display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 25px; flex-wrap: wrap; gap: 15px;">
                        <div style="font-size: 13px; font-weight: 850; color: var(--primary); text-transform: uppercase; letter-spacing: 1px; display: flex; align-items: center; gap: 8px;">
                            <i class="fa-solid fa-book-open-reader"></i> SUBJECT : ${item.FatherMail || 'General'}
                        </div>
                        <div class="due-neon due-urgent">
                            <i class="fa-solid fa-clock-rotate-left"></i> SUBMISSION : ${item.Subject || 'TBD'}
                        </div>
                    </div>

                    <div style="font-size: 26px; font-weight: 850; color: var(--text-main); line-height: 1.4; margin-bottom: 30px; letter-spacing: -0.5px;">
                        ${item.FilledDate || 'Homework task details will appear here once assigned...'}
                    </div>

                    <div style="display: flex; justify-content: space-between; align-items: center; padding-top: 25px; border-top: 1px solid rgba(0,0,0,0.05); flex-wrap: wrap; gap: 20px;">
                        <div style="display: flex; align-items: center; gap: 12px;">
                            <div style="width: 36px; height: 36px; background: var(--primary-glow); border-radius: 50%; display: flex; align-items: center; justify-content: center; color: var(--primary); border: 1px solid rgba(67, 97, 238, 0.2);">
                                <i class="fa-solid fa-chalkboard-user"></i>
                            </div>
                            <div>
                                <div style="font-size: 10px; color: var(--text-muted); font-weight: 800; text-transform: uppercase;">Teacher</div>
                                <div style="font-size: 14px; font-weight: 900; color: var(--text-main);">${item.Name || 'Class Mentor'}</div>
                            </div>
                        </div>

                        <div class="media-dock" style="margin: 0; gap: 10px;">
                            ${item.page ? `<a href="${item.page}" target="_blank" class="dock-btn btn-pdf" style="padding: 10px 20px; border-radius: 50px; font-size: 12px;"><i class="fa-solid fa-file-pdf"></i> Resources</a>` : ''}
                            ${item.First_Sibling_Name ? `<a href="${item.First_Sibling_Name}" target="_blank" class="dock-btn btn-img" style="padding: 10px 20px; border-radius: 50px; font-size: 12px;"><i class="fa-solid fa-image"></i> Media</a>` : ''}
                            ${item.LeaveReason ? `<div class="dock-btn btn-vid" style="padding: 10px 20px; border-radius: 50px; font-size: 12px; border: 1.5px solid #fb923c;"><i class="fa-solid fa-play"></i> yt vedia</div>` : ''}
                        </div>
                    </div>

                    ${videoHtml}
                </div>
            `;
                grid.append(card);
            }

            function getYouTubeID(url) {
                if (!url) return null;
                let id = '';
                if (url.includes('youtu.be/')) {
                    id = url.split('/').pop().split('?')[0];
                } else if (url.includes('v=')) {
                    id = url.split('v=').pop().split('&')[0];
                } else if (url.includes('/shorts/')) {
                    id = url.split('/shorts/').pop().split('?')[0];
                } else {
                    id = url.split('/').pop().split('?')[0];
                }
                return id;
            }
        </script>
    </asp:Content>