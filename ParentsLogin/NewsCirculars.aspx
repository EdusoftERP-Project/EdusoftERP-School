<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="NewsCirculars.aspx.cs" Inherits="ParentsLogin_NewsCirculars" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
        <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700;800&display=swap"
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
            }

            .circulars-wrapper {
                padding: 40px 20px;
                min-height: calc(100vh - 80px);
                font-family: 'Inter', sans-serif;
                position: relative;
                background: #f1f5f9;
                overflow: hidden;
            }

            /* Animated Aesthetic Orbs */
            .bg-orb {
                position: absolute;
                width: 600px;
                height: 600px;
                background: radial-gradient(circle, var(--primary-glow), transparent 70%);
                z-index: 0;
                opacity: 0.2;
                pointer-events: none;
                animation: float-pulse 20s infinite alternate ease-in-out;
            }

            .orb-1 { top: -200px; right: -100px; background: radial-gradient(circle, rgba(99, 102, 241, 0.3), transparent 70%); }
            .orb-2 { bottom: -200px; left: -100px; background: radial-gradient(circle, rgba(6, 214, 160, 0.2), transparent 70%); animation-delay: -7s; }

            @keyframes float-pulse {
                0% { transform: translateY(0) scale(1); }
                100% { transform: translateY(100px) scale(1.15); }
            }

            .content-container {
                position: relative;
                z-index: 1;
                max-width: 1200px;
                margin: 0 auto;
            }

            .header-lux {
                text-align: center;
                margin-bottom: 50px;
            }

            .header-lux h1 {
                font-size: 40px;
                font-weight: 900;
                color: var(--text-main);
                letter-spacing: -1.5px;
                background: linear-gradient(135deg, var(--primary), var(--secondary));
                -webkit-background-clip: text;
                background-clip: text;
                -webkit-text-fill-color: transparent;
                margin-bottom: 5px;
            }

            .circulars-grid {
                display: grid;
                grid-template-columns: repeat(auto-fill, minmax(500px, 1fr));
                gap: 30px;
            }

            .glass-circ-card {
                background: var(--glass-bg);
                backdrop-filter: blur(25px);
                -webkit-backdrop-filter: blur(25px);
                border: 1px solid var(--glass-border);
                border-radius: 35px;
                padding: 30px;
                box-shadow: 0 10px 40px rgba(0,0,0,0.04);
                transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
                display: flex;
                flex-direction: column;
                animation: entryScale 0.6s ease-out forwards;
                opacity: 0;
            }

            @keyframes entryScale {
                from { opacity: 0; transform: scale(0.95); }
                to { opacity: 1; transform: scale(1); }
            }

            .glass-circ-card:hover {
                transform: translateY(-8px) scale(1.02);
                background: rgba(255, 255, 255, 0.85);
                box-shadow: 0 25px 50px rgba(67, 97, 238, 0.15);
                border-color: rgba(67, 97, 238, 0.3);
            }

            .meta-strip {
                display: flex;
                justify-content: space-between;
                align-items: center;
                margin-bottom: 20px;
            }

            .badge-lux {
                background: var(--primary);
                color: white;
                padding: 5px 15px;
                border-radius: 50px;
                font-size: 11px;
                font-weight: 800;
                text-transform: uppercase;
                box-shadow: 0 4px 15px var(--primary-glow);
            }

            .time-label {
                font-size: 12px;
                font-weight: 700;
                color: var(--text-muted);
                letter-spacing: 0.5px;
                opacity: 0.8;
            }

            .circ-subject {
                font-size: 22px;
                font-weight: 900;
                color: var(--text-main);
                margin-bottom: 15px;
                line-height: 1.3;
            }

            .circ-content {
                font-size: 15px;
                line-height: 1.7;
                color: var(--text-muted);
                background: rgba(255,255,255,0.4);
                padding: 15px 20px;
                border-radius: 20px;
                border: 1px solid rgba(255,255,255,0.5);
            }

            .loading-state-lux {
                grid-column: 1 / -1;
                padding: 120px 20px;
                text-align: center;
            }

            @media (max-width: 600px) {
                .circulars-grid { grid-template-columns: 1fr; }
                .header-lux h1 { font-size: 32px; }
                .glass-circ-card { padding: 25px; border-radius: 30px; }
            }
        </style>

        <div class="circulars-wrapper">
            <div class="bg-orb orb-1"></div>
            <div class="bg-orb orb-2"></div>

            <div class="content-container">
                <div class="header-lux">
                    <h1> Circulars</h1>
                   
                </div>

                <div id="circulars-grid" class="circulars-grid">
                    <div class="loading-state-lux">
                        <i class="fa-solid fa-satellite-dish fa-spin fa-3x" style="color: var(--primary)"></i>
                        <p style="margin-top: 25px; color: var(--text-muted); font-weight: 700;">Connecting to school stream...</p>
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
                    url: "NewsCirculars.aspx/getdetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        const grid = $('#circulars-grid').empty();
                        if (msg && msg.d && msg.d.length > 0) {
                            $.each(msg.d, function (index, item) {
                                renderCircularCard(grid, item, index);
                            });
                        } else {
                            grid.append(`
                            <div class="loading-state">
                                <i class="fa-solid fa-box-open fa-4x" style="color: #cbd5e1; margin-bottom: 20px;"></i>
                                <h3 style="color: var(--text-main); font-weight: 700;">No Circulars Found</h3>
                                <p style="color: var(--text-muted);">Check back later for any new official announcements.</p>
                            </div>
                        `);
                        }
                    },
                    error: function () {
                        $('#circulars-grid').html(`
                        <div class="loading-state">
                            <i class="fa-solid fa-triangle-exclamation fa-3x" style="color: var(--danger); margin-bottom: 20px;"></i>
                            <p style="color: var(--text-muted); font-weight: 600;">Unable to connect to school servers. Please refresh.</p>
                        </div>
                    `);
                    }
                });
            }

            function renderCircularCard(grid, item, index) {
                // Mappings:
                // item.Date -> Date
                // item.Time -> Timing
                // item.Subject -> Subject
                // item.School -> Description

                const card = `
                <div class="glass-circ-card" style="animation-delay: ${index * 0.15}s">
                    <div class="meta-strip">
                        <span class="badge-lux">${item.Date || 'Recent'}</span>
                        <span class="time-label"><i class="fa-regular fa-clock"></i> ${item.Time || ''}</span>
                    </div>
                    
                    <h2 class="circ-subject">${item.Subject || 'Administrative Circular'}</h2>
                    
                    <div class="circ-content">
                        ${item.School || 'Update content is being prepared by administration...'}
                    </div>
                </div>
            `;
                grid.append(card);
            }
        </script>
    </asp:Content>