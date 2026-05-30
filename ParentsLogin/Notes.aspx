<%@ Page Title="Study Hub" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Notes.aspx.cs" Inherits="ParentsLogin_Notes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800;900&display=swap" rel="stylesheet">
    
    <style type="text/css">
        :root {
            --primary: #4361ee;
            --primary-glow: rgba(67, 97, 238, 0.3);
            --secondary: #4cc9f0;
            --glass-bg: rgba(255, 255, 255, 0.7);
            --glass-border: rgba(255, 255, 255, 0.4);
            --text-main: #0f172a;
            --text-muted: #475569;
        }

        .study-hub-wrapper {
            padding: 40px 20px;
            min-height: calc(100vh - 80px);
            font-family: 'Inter', sans-serif;
            position: relative;
            background: #f1f5f9;
            overflow: hidden;
        }

        .bg-blob {
            position: absolute;
            width: 600px;
            height: 600px;
            background: radial-gradient(circle, var(--primary-glow), transparent 70%);
            z-index: 0;
            opacity: 0.2;
            pointer-events: none;
            animation: float-orb 25s infinite alternate ease-in-out;
        }

        .orb-1 { top: -200px; right: -100px; background: radial-gradient(circle, rgba(99, 102, 241, 0.3), transparent 70%); }
        .orb-2 { bottom: -200px; left: -100px; background: radial-gradient(circle, rgba(6, 214, 160, 0.2), transparent 70%); animation-delay: -7s; }

        @keyframes float-orb {
            0% { transform: translate(0, 0) scale(1); }
            100% { transform: translate(150px, 80px) scale(1.2); }
        }

        .content-container {
            position: relative;
            z-index: 1;
            max-width: 1200px;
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

        .notes-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(500px, 1fr));
            gap: 30px;
        }

        .glass-note-card {
            background: var(--glass-bg);
            backdrop-filter: blur(25px);
            -webkit-backdrop-filter: blur(25px);
            border: 1px solid var(--glass-border);
            border-radius: 35px;
            padding: 40px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.04);
            transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
            display: flex;
            flex-direction: column;
            animation: cardReveal 0.6s ease-out forwards;
            opacity: 0;
        }

        @keyframes cardReveal {
            from { opacity: 0; transform: translateY(40px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .glass-note-card:hover {
            transform: translateY(-8px) scale(1.01);
            background: rgba(255, 255, 255, 0.85);
            box-shadow: 0 25px 50px -12px rgba(99, 102, 241, 0.2);
            border-color: rgba(99, 102, 241, 0.3);
        }

        .meta-strip {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
        }

        .date-label {
            font-size: 12px;
            font-weight: 800;
            color: var(--text-muted);
            letter-spacing: 0.5px;
        }

        .study-btn {
            padding: 10px 18px;
            border-radius: 50px;
            font-size: 12px;
            font-weight: 800;
            text-decoration: none !important;
            transition: all 0.3s;
            display: flex;
            align-items: center;
            gap: 10px;
            border: 1px solid rgba(0,0,0,0.05);
        }

        .btn-vid-pill { background: #fee2e2; color: #dc2626; }
        .btn-pdf-pill { background: #e0f2fe; color: #0284c7; }
        .btn-img-pill { background: #f0fdf4; color: #16a34a; }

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

        .status-empty {
            grid-column: 1 / -1;
            padding: 120px 20px;
            text-align: center;
        }

        @media (max-width: 600px) {
            .notes-grid { grid-template-columns: 1fr; }
            .hub-header { flex-direction: column; text-align: center; align-items: center; }
            .header-text-group h1 { font-size: 32px; }
            .glass-note-card { padding: 25px; border-radius: 25px; }
        }
    </style>

    <div class="study-hub-wrapper">
        <div class="bg-blob orb-1"></div>
        <div class="bg-blob orb-2"></div>

        <div class="content-container">
            <div class="hub-header">
                <div class="header-icon-box">
                    <i class="fa-solid fa-graduation-cap"></i>
                </div>
                <div class="header-text-group">
                    <h1>Teaching Updates</h1>
                    <p>Access high-fidelity records and recorded lesson summaries</p>
                </div>
            </div>

            <div id="notes-grid" class="notes-grid">
                <div class="status-empty">
                    <i class="fa-solid fa-compass-drafting fa-spin fa-3x" style="color: var(--primary)"></i>
                    <p style="margin-top: 25px; color: var(--text-muted); font-weight: 700;">Loading academic resources...</p>
                </div>
            </div>
        </div>
    </div>

    <script src="../Javascript/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            getmotinotes();
        });

        function getmotinotes() {
            $.ajax({
                type: "POST",
                url: "Notes.aspx/getmotidetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    const grid = $('#notes-grid').empty();
                    if (msg && msg.d && msg.d.length > 0) {
                        $.each(msg.d, function (index, item) {
                            renderLuxNote(grid, item, index);
                        });
                    } else {
                        grid.append(`
                            <div class="status-empty">
                                <i class="fa-solid fa-folder-open fa-4x" style="color: #cbd5e1; margin-bottom: 25px;"></i>
                                <h2 style="color: var(--text-main); font-weight: 900;">Desk is Clean</h2>
                                <p style="color: var(--text-muted);">No teaching updates available for your current curriculum.</p>
                            </div>
                        `);
                    }
                },
                error: function () {
                    $('#notes-grid').html(`
                        <div class="status-empty">
                            <i class="fa-solid fa-triangle-exclamation fa-3x" style="color: #ef4444;"></i>
                            <p style="color: var(--text-muted); font-weight: 700; margin-top: 20px;">Curriculum connection issues. Please refresh.</p>
                        </div>
                    `);
                }
            });
        }

        function renderLuxNote(grid, item, index) {
            let videoHtml = '';
            if (item.LeaveReason) {
                let vidId = '';
                const url = item.LeaveReason;
                if (url.includes('youtu.be/')) vidId = url.split('/').pop().split('?')[0];
                else if (url.includes('v=')) vidId = url.split('v=').pop().split('&')[0];
                else vidId = url.split('/').pop().split('?')[0];
                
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
                <div class="glass-note-card" style="animation-delay: ${index * 0.15}s; padding: 40px;">
                    <div class="meta-strip" style="margin-bottom: 25px;">
                        <div style="font-size: 13px; font-weight: 850; color: var(--primary); text-transform: uppercase; letter-spacing: 1px; display: flex; align-items: center; gap: 8px;">
                            <i class="fa-solid fa-graduation-cap"></i> SUBJECT : ${item.FatherMail || 'General'}
                        </div>
                        <span class="date-label" style="font-size: 12px; font-weight: 800; color: var(--text-muted);"><i class="fa-solid fa-calendar-day"></i> ${item.BatchFor || 'RECENT'}</span>
                    </div>
                    
                    <div style="font-size: 26px; font-weight: 850; color: var(--text-main); line-height: 1.4; margin-bottom: 30px; letter-spacing: -0.5px;">
                        ${item.FilledDate || 'Detailed topic notes and academic updates will be displayed here...'}
                    </div>
                    
                    <div style="display: flex; justify-content: space-between; align-items: center; padding-top: 25px; border-top: 1px solid rgba(0,0,0,0.05); flex-wrap: wrap; gap: 20px;">
                        <div style="display: flex; align-items: center; gap: 12px;">
                            <div style="width: 36px; height: 36px; background: var(--primary-glow); border-radius: 50%; display: flex; align-items: center; justify-content: center; color: var(--primary); border: 1px solid rgba(67, 97, 238, 0.2);">
                                <i class="fa-solid fa-user-tie"></i>
                            </div>
                            <div>
                                <div style="font-size: 10px; color: var(--text-muted); font-weight: 800; text-transform: uppercase;">Teacher</div>
                                <div style="font-size: 14px; font-weight: 900; color: var(--text-main);">${item.Name || 'Class Mentor'}</div>
                            </div>
                        </div>

                        <div class="action-tray" style="margin: 0; gap: 10px;">
                            ${item.page ? `<a href="${item.page}" target="_blank" class="study-btn btn-pdf-pill" style="padding: 10px 20px; border-radius: 50px; font-size: 12px;"><i class="fa-solid fa-file-pdf"></i> Notes PDF</a>` : ''}
                            ${item.First_Sibling_Name ? `<a href="${item.First_Sibling_Name}" target="_blank" class="study-btn btn-img-pill" style="padding: 10px 20px; border-radius: 50px; font-size: 12px;"><i class="fa-solid fa-image"></i> Media</a>` : ''}
                            ${item.LeaveReason ? `<span class="study-btn btn-vid-pill" style="padding: 10px 20px; border-radius: 50px; font-size: 12px; border: 1.5px solid #ef4444;"><i class="fa-solid fa-play"></i> Video</span>` : ''}
                        </div>
                    </div>
                    
                    ${videoHtml}
                </div>
            `;
            grid.append(card);
        }
    </script>
</asp:Content>
