<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HomPg.aspx.cs"
    Inherits="Groupanduser_DisplayUser" EnableEventValidation="false" %>


    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>

        <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap"
            rel="stylesheet" />
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" integrity="sha512-DTOQO9RWCH3ppGqcWaEA1BIZOC6xxalwEsw9c2QQeAIftl+Vegovlnee1c9QX4TctnWMn13TZye+giMm8e2LwA==" crossorigin="anonymous" referrerpolicy="no-referrer" />

        <meta charset="UTF-8">
        <style>
            /* 🔒 Dashboard Scope - isolates styling */
            #DashboardScope {
                font-family: 'Inter', sans-serif;
                padding: 20px;
            }

            #DashboardScope * {
                box-sizing: border-box;
            }

            /* MAIN WRAPPER - stable at all zoom levels */
            #DashboardScope .dashboard-wrapper {
                width: 100%;
                /*max-width: 1500px;*/
                margin: 0 auto;
            }

            /* STRONG BORDERS EVERYWHERE */
            #DashboardScope .stat-card,
            #DashboardScope .reg-card,
            #DashboardScope .chart-card,
            #DashboardScope .birthday-item {
                border: 1px solid #c4c4c4 !important;
            }

            /* ------------------------------------
   HEADER
--------------------------------------- */
            #DashboardScope .dashboard-header {
                display: flex;
                justify-content: space-between;
                align-items: center;
                flex-wrap: wrap;
                margin-bottom: 20px;
            }

            #DashboardScope .header-title h1 {
                margin: 0;
                font-size: 26px;
                font-weight: 700;
            }

            #DashboardScope .header-title p {
                margin: 4px 0 0;
                color: #6b7280;
            }

            #DashboardScope .date-badge {
                padding: 8px 14px;
                background: #fff;
                border-radius: 10px;
                display: flex;
                gap: 7px;
                font-weight: 600;
                border: 1px solid #c4c4c4;
            }

            /* ------------------------------------
   TOP STAT CARDS
--------------------------------------- */
            #DashboardScope .stats-grid {
                display: grid;
                gap: 10px;
                grid-template-columns: repeat(4, minmax(0, 1fr));
                /* Always 4 cards per row */
                margin-bottom: 20px;
            }


            #DashboardScope .stat-card {
                background: white;
                padding: 17px;
                border-radius: 14px;
                position: relative;
                transition: 0.2s ease;
                min-height: 100px;
            }

            #DashboardScope .stat-card:hover {
                transform: translateY(-3px);
                box-shadow: 0 4px 12px rgba(0, 0, 0, 0.12);
            }

            /* Side colored bar */
            #DashboardScope .stat-card::before {
                content: "";
                position: absolute;
                left: 0;
                top: 0;
                width: 5px;
                height: 100%;
                border-radius: 5px;
            }

            /* COLORS */
            #DashboardScope .indigo::before {
                background: #4f46e5;
            }

            #DashboardScope .blue::before {
                background: #3b82f6;
            }

            #DashboardScope .green::before {
                background: #10b981;
            }

            #DashboardScope .amber::before {
                background: #f59e0b;
            }

            #DashboardScope .red::before {
                background: #ef4444;
            }

            #DashboardScope .purple::before {
                background: #8b5cf6;
            }

            #DashboardScope .stat-header {
                display: flex;
                justify-content: space-between;
                margin-bottom: -3px;
            }

            #DashboardScope .stat-title {
                font-size: 13px;
                text-transform: uppercase;
                color: #6b7280;
                font-weight: 600;
                border-radius: 12px;
                /* border: 2px solid #4da3ff;*/
                padding: 10px 19px;
                transform: translateY(-3px);
                background-color: #dcecff;
                cursor: pointer;
            }

            #DashboardScope .stat-icon {
                width: 40px;
                height: 40px;
                border-radius: 50%;
                background: #eef2ff;
                display: flex;
                justify-content: center;
                align-items: center;
            }

            /* Value */
            #DashboardScope .stat-value {
                font-size: 22px;
                font-weight: 700;
            }

            #DashboardScope .stat-footer {
                font-size: 12px;
                color: #6b7280;
                margin-top: 4px;
            }

            /* ------------------------------------
   REGISTRATION CARDS
--------------------------------------- */
            #DashboardScope .reg-grid {
                display: grid;
                gap: 10px;
                grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
                margin-bottom: 25px;
            }

            #DashboardScope .reg-card {
                background: white;
                padding: 17px;
                border-radius: 14px;
                display: flex;
                align-items: center;
                justify-content: space-between;
            }

            #DashboardScope .reg-value {
                font-size: 26px;
                font-weight: 800;
            }

            /* ------------------------------------
   PERFECT RESPONSIVE MAIN GRID
--------------------------------------- */
            #DashboardScope .content-grid {
                display: grid;
                grid-template-columns: minmax(0, 2fr) minmax(320px, 1fr);
                gap: 10px;
                width: 100%;
            }

            @media (max-width: 1000px) {
                #DashboardScope .content-grid {
                    grid-template-columns: 1fr;
                }
            }

            /* ------------------------------------
   CHART CARD
--------------------------------------- */

            #DashboardScope .chart-card {
                background: white;
                padding: 17px;
                border-radius: 14px;
                margin: 10px 0;
                /* top/bottom = 10px, left/right = 0 */
            }


            #DashboardScope .chart-header {
                padding-bottom: 10px;
                border-bottom: 1px solid #ddd;
                margin-bottom: 15px;
            }

            /*#DashboardScope .chart-wrapper {
            background: #fafafa;
            border: 1px solid #deddde;*/
            /*height: 300px;*/
            /*border-radius: 10px;
            padding: 8px;
        }

        #DashboardScope .chart-wrapper-sm {
            height: 230px;
        }*/
            /* ... around line 208 */
            #DashboardScope .chart-wrapper {
                background: #fafafa;
                border: 1px solid #deddde;
                min-height: 250px;
                /* ADDED: Ensure minimum display height */
                border-radius: 10px;
                padding: 8px;
            }

            /* ... */
            #DashboardScope .chart-wrapper-sm {
                height: 230px;
            }

            /* ADD THIS NEW BLOCK to explicitly set the height for the top chart wrapper */
            #DashboardScope .chart-card .full-width>.chart-wrapper {
                height: 300px;
                /* Set a fixed height for the bar chart container */
            }

            /* ------------------------------------
   BIRTHDAY
--------------------------------------- */
            #DashboardScope .birthday-item {
                background: #f0f9ff;
                padding: 10px;
                border-radius: 10px;
                display: flex;
                justify-content: space-between;
            }

            #DashboardScope .birthday-count {
                width: 35px;
                height: 35px;
                background: #0ea5e9;
                color: white;
                border-radius: 50%;
                display: flex;
                align-items: center;
                justify-content: center;
                font-weight: 700;
            }

            /* Registration Card Emoji Icon */
            #DashboardScope .reg-emoji {
                font-size: 2.4rem;
                /* Large & clear icon */
                opacity: 0.85;
                /* Slight transparency look */
                line-height: 1;
                display: flex;
                align-items: center;
                justify-content: center;
                background: #f9fafb;
                /* Light subtle background */
                border-radius: 12px;
                /* Smooth rounded */
                padding: 8px 14px;
                /* Balanced spacing */
                border: 1px solid #d1d5db;
                /* Soft visible border */
            }

            /* Bigger on large screens */
            @media (min-width: 1200px) {
                #DashboardScope .reg-emoji {
                    font-size: 2.8rem;
                }
            }

            /* Slightly smaller on small screens */
            @media (max-width: 500px) {
                #DashboardScope .reg-emoji {
                    font-size: 2rem;
                    padding: 6px 10px;
                }
            }

            /* NEW MAIN CONTENT GRID */
            #DashboardScope .content-grid-new {
                display: grid;
                grid-template-columns: 70% 30%;
                gap: 10px;
                width: 100%;
            }


            /* LEFT 2×2 GRID */
            /* LEFT GRID NEW LAYOUT — First row full width */
            #DashboardScope .left-grid {
                display: grid;
                grid-template-columns: 1fr 1fr;
                gap: 10px;
            }

            #DashboardScope .left-grid .full-width {
                grid-column: 1 / 3;
                /* span across both columns */
            }

            /* RIGHT VERTICAL STACK */
            #DashboardScope .right-stack {
                display: flex;
                flex-direction: column;
                gap: 10px;
            }

            /* Responsive fixes */
            @media(max-width: 1200px) {
                #DashboardScope .left-grid {
                    grid-template-columns: 1fr;
                }
            }

            @media(max-width: 900px) {
                #DashboardScope .content-grid-new {
                    grid-template-columns: 1fr;
                }
            }

            /* Calendar Widget */
            #DashboardScope .calendar-widget {
                padding: 10px;
            }

            #DashboardScope .calendar-header {
                display: flex;
                justify-content: space-between;
                align-items: center;
                margin-bottom: 10px;
                font-weight: 600;
                font-size: 16px;
            }

            #DashboardScope .calendar-nav {
                cursor: pointer;
                padding: 5px 10px;
                background: #f3f4f6;
                border-radius: 6px;
                border: 1px solid #d1d1d1;
            }

            #DashboardScope .calendar-nav:hover {
                background: #e5e7eb;
            }

            #DashboardScope .calendar-table {
                width: 100%;
                border-collapse: collapse;
                text-align: center;
            }

            #DashboardScope .calendar-table th {
                padding: 6px;
                background: #e5e7eb;
                border-radius: 50px;
                font-size: 13px;
                text-align: center;
            }

            #DashboardScope .calendar-table td {
                padding: 10px;
                border-radius: 8px;
                cursor: pointer;
                font-size: 14px;
                border: 1px solid #efefef;
            }

            #DashboardScope .calendar-table td:hover {
                background: #f1f5f9;
            }

            /* Highlight today's date */
            #DashboardScope .today {
                background: #2563eb !important;
                color: #fff !important;
                font-weight: 700;
                border-radius: 8px;
            }

            #DashboardScope .sunday {
                color: red !important;
                font-weight: 700;
            }

            #DashboardScope .holiday {
                background: #ffe5e5 !important;
                color: red !important;
                border: 1px solid #ffb3b3 !important;
                font-weight: 700;
            }

            /* FIX LARGE GAP BETWEEN CHARTS */
            #DashboardScope .chart-card {
                margin: 5px 0 !important;
            }

            #DashboardScope .left-grid {
                gap: 5px !important;
            }

            #version {
                position: absolute;
                font-size: 20px;
                bottom: 20px;
                right: 0px;
                left: 50px;
                width: 250px;
            }

            @media (min-width: 300px) and (max-width: 650px) {

                #DashboardScope .stats-grid {
                    display: grid;
                    gap: 10px;
                    grid-template-columns: repeat(4, minmax(0, 1fr));
                    /* Always 4 cards per row */
                    margin-bottom: 20px;
                   /* padding-left: 10%;*/
                    width: 705px;
                }


            }
        </style>
        <style>
            /* Layout */
            .dashboard-container {
                display: flex;
                gap: 20px;
                flex-wrap: wrap;
                font-family: Arial, sans-serif;
                padding-bottom: 6px;
            }

            /* Box */
            .box {
                flex: 1;
                min-width: 400px;
                background: #f9fafb;
                border: 1px solid #ddd;
                border-radius: 10px;
                padding: 15px;
            }

                .box h3 {
                    margin-bottom: 15px;
                }

            /* ---------------- QUICK ACTIONS ---------------- */
            .quick-grid {
                display: flex;
                /*  flex-wrap: wrap;*/
                gap: 10px;
                justify-content: center;
            }

            .quick-item {
                width: 110px;
                height: 90px;
                border-radius: 8px;
                color: #fff;
                display: flex;
                flex-direction: column;
                justify-content: center;
                align-items: center;
                cursor: pointer;
                transition: 0.3s;
            }

            .quick-icon {
                font-size: 26px;
                margin-bottom: 5px;
            }

            .quick-item p {
                margin: 0;
                font-size: 13px;
                text-align: center;
            }

            .quick-item:hover {
                transform: translateY(-5px);
            }


            /* ---------- MEDIA QUERIES ---------- */

            /* Tablet */
            @media (max-width: 992px) {
                .quick-item {
                    flex: 1 1 calc(33.33% - 10px); /* 3 items */
                }

                .report-item {
                    flex: 1 1 calc(50% - 10px); /* 2 items */
                }


                .quick-grid {
                    display: flex;
                    /*   flex-wrap: wrap;*/
                    gap: 10px;
                    justify-content: center;
                }
            }

            /* Mobile */
            @media (max-width: 600px) {
                .quick-item {
                    flex: 1 1 calc(50% - 10px); /* 2 items */
                }

                .report-item {
                    flex: 1 1 100%; /* 1 item */
                }

                .quick-icon {
                    font-size: 20px;
                }

                .quick-item p {
                    font-size: 12px;
                }
            }

            /* Small mobile */
            @media (max-width: 400px) {
                .quick-item {
                    flex: 1 1 100%; /* full width */
                }
            }


            @media (min-width: 2500px) and (max-width: 3500px) {

                .quick-grid {
                    display: flex;
                    flex-wrap: wrap;
                    gap: 10px;
                }
            }

            /* ---------------- REPORTS ---------------- */
            .report-grid {
                display: flex;
                flex-wrap: wrap;
                gap: 10px;
            }

            .report-item {
                flex: 1 1 calc(33.33% - 10px);
                padding: 12px;
                border-radius: 6px;
                color: #fff;
                font-size: 14px;
                cursor: pointer;
                text-align: center;
                transition: 0.3s;
            }

                .report-item:hover {
                    transform: scale(1.05);
                }

            /* ---------------- COLORS ---------------- */
            .blue {
                background: #3b82f6;
            }

            .green {
                background: #22c55e;
            }

            .orange {
                background: #f59e0b;
            }

            .teal {
                background: #14b8a6;
            }

            .red {
                background: #ef4444;
            }

            .purple {
                background: #a855f7;
            }

            .darkblue {
                background: #1e3a8a;
            }

            .brown {
                background: #a16207;
            }


            @media (min-width: 2500px) and (max-width: 3500px) {
                .notification-btn {
                    margin-left: 834px
                }
            }


            .quick-item {
                cursor: pointer; /* pointer show hoga */
            }

                .quick-item * {
                    pointer-events: none; /* andar ke elements click block nahi karenge */
                }
        </style>

        <style>
                    .enquiry-stats-panel {
                        position: relative;
                        border-left: 4px solid #007bff;
                        padding: 1px;
                        background: white;
                        border-radius: 8px;
                        box-shadow: 0 2px 10px rgba(0,0,0,0.1);
                        margin-bottom: 10px;
                        margin-Top: -1%;
                    }
                    
                    .enquiry-sidebar {
                       /* position: absolute;*/
                        left: -4px;
                        top: 0;
                        bottom: 0;
                        /*width: 10px;*/
                        font-size:18px;
                        /*background: linear-gradient(to bottom, #007bff, #0056b3);*/
                    }
                    
                    .enquiry-stats-grid {
                        display: grid;
                        grid-template-columns: repeat(auto-fit, minmax(140px, 1fr));
                        gap: 15px;
                        margin-top: 0px;
                    }
                    
                    .enquiry-stat-card {
                        background: white;
                        border-radius: 12px;
                        padding: 7px;
                        text-align: center;
                        box-shadow: 0 4px 12px rgba(0,0,0,0.08);
                        transition: transform 0.2s, box-shadow 0.2s;
                        border: 1px solid rgba(255,255,255,0.5);
                        position: relative;
                        overflow: hidden;
                    }
                    
                    .enquiry-stat-card:hover {
                        transform: translateY(-2px);
                        box-shadow: 0 8px 20px rgba(0,0,0,0.15);
                    }
                    
                    .enquiry-stat-card::before {
                        content: '';
                        position: absolute;
                        top: 0;
                        left: 0;
                        right: 0;
                        height: 4px;
                        /*background: var(--enquiry-card-color, #dc3545);*/
                    }
                    
                    /*.enquiry-red::before { background: #dc3545; --enquiry-card-color: #dc3545; color: #721c24; }
                    .enquiry-blue::before { background: #007bff; --enquiry-card-color: #007bff; color: #004085; }
                    .enquiry-green::before { background: #28a745; --enquiry-card-color: #28a745; color: #155724; }
                    .enquiry-gray::before { background: #6c757d; --enquiry-card-color: #6c757d; color: #383d41; }*/
                    
                    .enquiry-stat-header {
                        display: flex;
                        align-items: center;
                        justify-content: center;
                        gap: 8px;
                        margin-bottom: 8px;
                    }
                    
                    .enquiry-stat-icon {
                        font-size: 20px;
                        width: 28px;
                        height: 28px;
                        display: flex;
                        align-items: center;
                        justify-content: center;
                        border-radius: 50%;
                        background: rgba(var(--enquiry-card-color-rgb, 220,53,69), 0.1);
                        color: var(--enquiry-card-color, #dc3545);
                    }
                    
                    .enquiry-stat-icon i {
                        font-size: 16px;
                    }
                    
                    .enquiry-red .enquiry-stat-icon { background: rgba(220,53,69,0.1); color: #dc3545; }
                    .enquiry-blue .enquiry-stat-icon { background: rgba(0,123,255,0.1); color: #007bff; }
                    .enquiry-green .enquiry-stat-icon { background: rgba(40,167,69,0.1); color: #28a745; }
                    .enquiry-gray .enquiry-stat-icon { background: rgba(108,117,125,0.1); color: #6c757d; }
                    
                    .enquiry-stat-title {
                        font-size: 12px;
                        font-weight: 600;
                        opacity: 0.9;
                        white-space: nowrap;
                    }
                    
                    .enquiry-stat-value {
                        font-size: 24px;
                        font-weight: 700;
                        /*color: var(--enquiry-card-color, #dc3545);*/
                        color:#070606;
                        line-height: 1.2;
                    }
                    
                    @media (max-width: 768px) {
                        .enquiry-stats-grid {
                            grid-template-columns: repeat(2, 1fr);
                            gap: 12px;
                        }
                    }
                </style>
        <script>
            $(document).ready(function () {
                debugger;
                if (window.location.pathname.toLowerCase() === "/home/homedashboard") {
                    window.location.replace("/Home/HomPg.aspx");
                }
                var User = '<%=Session["GroupID"]%>';
                if (User.toLowerCase().trim() == "1") {
                    $("#DashboardScopeAdmin").show
                    $("#DashboardScopeAdmin1").show();
                }
                else {
                    $("#DashboardScopeAdmin").hide();
                    $("#DashboardScopeAdmin1").hide();
                }


            });
        </script>

        <!-- 🔒 START DASHBOARD SCOPE -->

        <div id="DashboardScope">

            <div class="dashboard-wrapper">

                <div class="stats-grid" id="DashboardScopeAdmin">
                    <div class="stat-card indigo" ;><%--style="box-shadow: 0 4px 8px rgba(5, 5, 5, 2)"--%>
                            <div class="stat-header">
                                <div class="stat-title">Total Collections</div>
                                <div class="stat-icon">&#8377;</div>
                            </div>
                            <div class="stat-value" id="txtToatCollection">&#8377;0</div>
                    </div>

                    <div class="stat-card blue">
                        <div class="stat-header">
                            <div class="stat-title">Total Concession</div>
                            <div class="stat-icon">&#8377;</div>
                        </div>
                        <div class="stat-value" id="txtDiscount">0</div>
                    </div>

                    <div class="stat-card green">
                        <div class="stat-header">
                            <div class="stat-title">Total Late Fee</div>
                            <div class="stat-icon">&#8377;</div>
                        </div>
                        <div class="stat-value" id="txtLate">0</div>
                    </div>

                    <div class="stat-card amber">
                        <div class="stat-header">
                            <div class="stat-title">Total Outstanding</div>
                            <div class="stat-icon">&#8377;</div>
                        </div>
                        <div class="stat-value" id="txtPending">0</div>
                    </div>

                </div>




                <div class="enquiry-stats-panel">
                <div class="enquiry-sidebar">&ensp;Enquiry Details</div>
                <div class="enquiry-stats-grid">
                    <div class="enquiry-stat-card enquiry-red">
                        <div class="enquiry-stat-header">
                            <div class="enquiry-stat-icon">
                                <i class="fas fa-comments"></i>
                            </div>
                            <div class="enquiry-stat-title">
                                <a href="../Enquiry/EnquiryRegistrFollowup.aspx?value=5"
                        title="Shortcut: Alt + Y"
                        style="font-size: 14px; line-height: 1; text-decoration: none;">Total Enquiries</a>
                            </div>
                        </div>
                        <div class="enquiry-stat-value" id="txtToatEnquery">0</div>
                    </div>
                    <div class="enquiry-stat-card enquiry-blue">
                        <div class="enquiry-stat-header">
                            <div class="enquiry-stat-icon">
                                <i class="fas fa-file-alt"></i>
                            </div>
                            <div class="enquiry-stat-title">
                                <a href="../Enquiry/enquirystudentlist.aspx"
                                    title="Shortcut: Alt + M"
                                    style="font-size: 14px; line-height: 1; text-decoration: none; color: #123cb1;">New Enquiries</a>
                            </div>
                        </div>
                        <div class="enquiry-stat-value" id="todayEnquiry">0</div>
                    </div>
                    <div class="enquiry-stat-card enquiry-green">
                        <div class="enquiry-stat-header">
                            <div class="enquiry-stat-icon">
                                <i class="fas fa-check-circle"></i>
                            </div>
                            <div class="enquiry-stat-title">
                                <a href="../Enquiry/EnquiryRegistrFollowup.aspx?value=1"
                                    title="Shortcut: Alt + I"
                                    style="font-size: 14px; line-height: 1; text-decoration: none; color: #1e9a34;">Admission Taken</a>
                            </div>
                        </div>
                        <div class="enquiry-stat-value" id="txtTaken">0</div>
                    </div>
                    <div class="enquiry-stat-card enquiry-red">
                        <div class="enquiry-stat-header">
                            <div class="enquiry-stat-icon">
                                <i class="fas fa-times-circle"></i>
                            </div>
                                <div class="enquiry-stat-title">
                                    <a href="../Enquiry/EnquiryRegistrFollowup.aspx?value=2"
                                        title="Shortcut: Alt + B"
                                        style="font-size: 14px; line-height: 1; text-decoration: none; color: #d51414;">Not Interested/Rejected</a>
                                </div>
                            </div>
                        <div class="enquiry-stat-value" id="txtReject">0</div>
                    </div>
                    <div class="enquiry-stat-card enquiry-gray">
                        <div class="enquiry-stat-header">
                            <div class="enquiry-stat-icon">
                                <i class="fas fa-balance-scale"></i>
                            </div>
                            <div class="enquiry-stat-title">
                                <a href="../Enquiry/EnquiryRegistrFollowup.aspx?value=0"  title="Shortcut: Alt + B" style="font-size:14px; line-height:1; text-decoration:none;color:#555151;">Follow-Up
                                    </a></div>
                        </div>
                        <div class="enquiry-stat-value" id="txtBalance">0</div>
                    </div>
                </div>
                </div>


                <div class="dashboard-container">
                <!-- Quick Actions -->
                <div class="box">
                    <h4>Quick Actions</h4>
                    <div class="quick-grid">

                        <div class="quick-item blue" onclick="openAdmission()" title="Shortcut: Alt + A">
                            <div class="quick-icon"><i class="fa-solid fa-user-plus"></i></div>
                            <p>Add Admission</p>
                        </div>

                        <div class="quick-item green" onclick="openReAdmission()" title="Shortcut: Alt + R">
                            <div class="quick-icon"><i class="fa-solid fa-user-graduate"></i></div>
                            <p>Add Re-Admission</p>
                        </div>

                        <div class="quick-item orange" onclick="openFeeEntry()" title="Shortcut: Alt + J">
                            <div class="quick-icon"><i class="fa-solid fa-money-bill-wave"></i></div>
                            <p>Fee Collection</p>
                        </div>

                        <div class="quick-item teal" onclick="openstudentmaster()" title="Shortcut: Alt + S">
                            <div class="quick-icon"><i class="fa-solid fa-envelope"></i></div>
                            <p>Student Master</p>
                        </div>

                        <div class="quick-item red" onclick="openEnquiry()" title="Shortcut: Alt + E">
                            <div class="quick-icon"><i class="fa-solid fa-file-pen"></i></div>
                            <p>Add Enquiry</p>
                        </div>

                        <div class="quick-item blue" onclick="openVisitor()" title="Shortcut: Alt + V">
                            <div class="quick-icon"><i class="fa-solid fa-users"></i></div>
                            <p>Add Visitor</p>
                        </div>

                    </div>
                </div>

                <script>                
                    function openAdmission() { window.location.href = "../Registration/AdmissionEntry.aspx"; }
                    function openReAdmission() { window.location.href = "../Registration/RenewAdmission.aspx"; }
                    function openFeeEntry() { window.location.href = "../Fee_collection/AllFeeEntry.aspx"; }
                    function openstudentmaster() { window.location.href = "../Master/StudentsMaster.aspx"; }
                    function openEnquiry() { window.location.href = "../Enquiry/enquiryregistration.aspx"; }
                    function openVisitor() { window.location.href = "../Visitor/visitor_entry.aspx"; }

                </script>

                <!-- Reports -->
                <div class="box">
                    <h4>Reports</h4>
                    <div class="report-grid">
                        <a href="../Reports/collectionreport.aspx" class="report-item darkblue" title="Shortcut: Ctrl + Alt + C">
                            <i class="fa-solid fa-coins"></i>Collection Report
                        </a>

                        <a href="../Reports/PendingFeeReport.aspx" class="report-item purple" title="Shortcut: Ctrl + Alt + P">
                            <i class="fa-solid fa-hourglass-half"></i>Pending Report
                        </a>

                        <a href="../Document/StudentList.aspx" class="report-item brown" title="Shortcut: Ctrl + Alt + D">
                            <i class="fa-solid fa-list"></i>Student List
                        </a>

                        <a href="../HR/EmployeeList.aspx" class="report-item blue" title="Shortcut: Ctrl + Alt + T">
                            <i class="fa-solid fa-list"></i>Staff List
                        </a>

                        <a href="../Enquiry/enquirystudentlist.aspx" class="report-item red" title="Shortcut: Ctrl + Alt + N">
                            <i class="fa-solid fa-circle-question"></i>Enquiry Report
                        </a>

                        <a href="../Visitor/VisitorReport.aspx" class="report-item green" title="Shortcut: Ctrl + Alt + V">
                            <i class="fa-solid fa-circle-question"></i>Visitor Report
                        </a>
                    </div>
                </div>
            </div>

                <!-- MAIN CONTENT -->
                <div class="content-grid-new">

                    <!-- LEFT GRID (2×2) -->
                    <div class="left-grid">

                        <!-- FULL WIDTH FIRST ROW -->
                        <div class="chart-card full-width">
                            <div class="chart-header">
                                <div class="chart-title">Total Students (Year Wise)</div>
                            </div>
                            <div class="chart-wrapper" id="chartYearWise"></div>
                        </div>

                        <!-- SIDE BY SIDE SECOND ROW -->
                        <div class="chart-card">
                            <div class="chart-header">
                                <div class="chart-title">Current Academic Year Status</div>
                            </div>
                            <div class="chart-wrapper" id="chartStudentCount"></div>
                        </div>

                        <div class="chart-card">
                            <div class="chart-header">
                                <div class="chart-title">Section Wise Distribution</div>
                            </div>
                            <div class="chart-wrapper" id="chartSectionWise"></div>
                        </div>

                    </div>


                    <!-- RIGHT SIDE STACK -->
                    <div class="right-stack">

                        <div class="chart-card">
                            <div class="chart-header">
                                <div class="chart-title">&#127874; Today's Birthdays</div>
                            </div>

                            <div class="birthday-item">
                                <div>
                                    <h4>Students</h4>
                                    <p id="studentBirthdayDateLabel">--</p>
                                </div>
                                <div class="birthday-count" id="studentBirthdayCount">0</div>
                            </div>

                            <div class="birthday-item" style="margin-top: 10px;">
                                <div>
                                    <h4>Staff</h4>
                                    <p id="staffBirthdayDateLabel">--</p>
                                </div>
                                <div class="birthday-count" id="staffBirthdayCount">0</div>
                            </div>
                        </div>

                        <div class="chart-card">
                            <div class="chart-header">
                                <div class="chart-title">Staff Gender Split</div>
                            </div>
                            <div class="chart-wrapper chart-wrapper-sm" id="chartStaff"></div>
                        </div>

                        <div class="chart-card">
                            <div class="chart-header">
                                <div class="chart-title">&#128197; Calendar</div>
                            </div>

                            <div class="calendar-widget">

                                <div class="calendar-header">
                                    <span class="calendar-nav" onclick="changeMonth(-1)">&#11013;</span>
                                    <span id="calendarMonthLabel"></span>
                                    <span class="calendar-nav" onclick="changeMonth(1)">&#10145;</span>
                                </div>

                                <table class="calendar-table" id="dashboardCalendarTable"></table>
                            </div>
                        </div>


                    </div>
                </div>

            

               
                <!-- TOP STATS -->
                <div class="stats-grid" id="DashboardScopeAdmin1">
                    <div class="stat-card indigo">
                        <div class="stat-header">
                            <div class="stat-title">Today's Collection</div>
                            <div class="stat-icon">&#8377;</div>
                        </div>
                        <div class="stat-value" id="todayCollection">&#8377;0</div>
                        <div class="stat-footer">Updated: <span id="collectionDate">--</span></div>
                    </div>

                    <div class="stat-card blue">
                        <div class="stat-header">
                            <div class="stat-title">Today's Admission</div>
                            <div class="stat-icon">&#127891;</div>
                        </div>
                        <div class="stat-value" id="todayAdmission">0</div>
                        <div class="stat-footer">Updated: <span id="admissionDate">--</span></div>
                    </div>

                    <div class="stat-card amber">
                        <div class="stat-header">
                            <div class="stat-title">Today's Visitors</div>
                            <div class="stat-icon">&#128101;</div>
                        </div>
                        <div class="stat-value" id="visitorsToday">0</div>
                        <div class="stat-footer">Updated: <span id="visitorsDate">--</span></div>
                    </div>

                    <div class="stat-card purple">
                        <div class="stat-header">
                            <div class="stat-title">Student Attendance</div>
                            <div class="stat-icon">&#128221;</div>
                        </div>
                        <div class="stat-value" id="studentAttendance">0</div>
                        <div class="stat-footer">Updated: <span id="studentAttDate">--</span></div>
                    </div>


                    <div class="stat-card purple">
                        <div class="stat-header">
                            <div class="stat-title">Staff Attendance</div>
                            <div class="stat-icon">&#128188;</div>
                        </div>
                        <div class="stat-value" id="staffAttendance">0</div>
                        <div class="stat-footer">Updated: <span id="staffAttDate">--</span></div>
                    </div>

                    <div class="stat-card green">
                        <div class="stat-header">
                            <div class="stat-title">Day-Boarding Students</div>
                            <div class="stat-icon">&#127979;</div>
                        </div>
                        <div class="stat-value" id="dayBoardingCount">0</div>
                        <%--<div class="stat-footer">Updated: <span id="enquiryDate">--</span></div>--%>
                    </div>

                    <div class="stat-card green">
                        <div class="stat-header">
                            <div class="stat-title">Transport Students</div>
                            <div class="stat-icon">&#128652;</div>
                        </div>
                        <div class="stat-value" id="transportCount">0</div>
                        <%--<div class="stat-footer">Updated: <span id="enquiryDate">--</span></div>--%>
                    </div>

                    <div class="stat-card green">
                        <div class="stat-header">
                            <div class="stat-title">Hostel Students</div>
                            <div class="stat-icon">&#128202;</div>
                        </div>
                        <div class="stat-value" id="hostelCount">0</div>
                        <%--<div class="stat-footer">Updated: <span id="enquiryDate">--</span></div>--%>
                    </div>

                    <!-- Deleted Students -->
                    <%--<div class="stat-card red">
                        <div class="stat-header">
                            <div class="stat-title">Deleted Students</div>
                            <div class="stat-icon">&#128465;</div>
                        </div>
                        <div class="stat-value" id="deletedStudents">0</div>
                        <div class="stat-footer">Updated: Today</div>
                    </div>--%>

                    <!-- Deleted Receipts -->
                    <%--<div class="stat-card red">
                        <div class="stat-header">
                            <div class="stat-title">Deleted Receipts</div>
                            <div class="stat-icon">&#128448;</div>
                        </div>
                        <div class="stat-value" id="deletedReceipts">0</div>
                        <div class="stat-footer">Updated: Today</div>
                    </div>--%>

                </div>

                <!-- REG CARDS (This is not Use)-->
                <div class="reg-grid" style="display:none">
                    <div class="reg-card" style="border-left: 4px solid #ec4899;">
                        <div class="reg-info">
                            <h3>Transport Students</h3>
                            <div class="reg-value" id="transportCount1">0</div>
                        </div>
                        <div class="reg-emoji">&#128652;</div>
                    </div>

                    <div class="reg-card" style="border-left: 4px solid #3b82f6;">
                        <div class="reg-info">
                            <h3>Hostel Students</h3>
                            <div class="reg-value" id="hostelCount1">0</div>
                        </div>
                        <div class="reg-emoji">&#127970;</div>
                    </div>

                    <div class="reg-card" style="border-left: 4px solid #f59e0b;">
                        <div class="reg-info">
                            <h3>Day-Boarding Students</h3>
                            <div class="reg-value" id="dayBoardingCount1">0</div>
                        </div>
                        <div class="reg-emoji">&#127979;</div>
                    </div>
                </div>
                <!--End-->

                

            </div>

        </div>
        <a href="http://edusofterp.in/" target="_blank"> <span style="
            /* margin-left: 14px; */
            font-weight: bold;
            color: Navy;
            font-size: 90%;
            font-size: 15px;
            " id="vig3"><b "="">Version :&nbsp;<%=Session["version"]%></b></span>
        </a>
        <!-- 🔒 END DASHBOARD SCOPE -->






        <div class="sticky-icon">
         

              <a href="../Document/Support.aspx" target="_blank" class="support24">
                Support  <img style="border-radius: 50%;" src="../Images/service1.png"> </a>


            <%-- <a href="../TicketManagement/TicketModuleGrid.aspx" class="ticket">
                <img style="border-radius: 50%;" src="../Images/tickets.png" />Ticket</a>--%>

                 <a href="../Retrieval/StudentRetrival.aspx" class="mis">
                    SIS <img style="border-radius: 50%;" src="../Images/mis-label.jpg"></a>


               <a href="https://api.whatsapp.com/send?phone=(<%=Session[" supportno1"]%>)&text=<%=Session["Sname"]%>
                        &amp;source=&amp;data=&amp;app_absent" target="_blank" class="What">
                        Whatsapp <img style="border-radius: 50%;" src="../Images/what.png"></a>
            

        </div>

      <style>
            .pannelcal {
                padding-left: 0px !important;
                padding-right: 0px !important;
                padding-top: 0px !important;
                padding-bottom: 0px !important;
            }


            /*  .Calendar tbody{

                height: 189px !important;



        }*/




            .sticky-icon {
                position: fixed !important;
                top: 65% !important;
                left: 0% !important;
                right: auto !important;
                width: 142px !important;
                display: flex !important;
                flex-direction: column !important;
            }

                .sticky-icon a {
                    transform: translate(-100px, 0px);
                    border-radius: 0px 50px 50px 0px;
                    text-align: right;
                    margin: 2px;
                    text-decoration: none;
                    text-transform: uppercase;
                    padding-top: 4px;
                    padding-bottom: 4px;
                    padding-left: 10px;
                    padding-right: 10px;
                    font-size: 15px;
                    font-family: 'Oswald', sans-serif;
                    transition: all 0.8s;
                }

                    .sticky-icon a:hover {
                        color: #FFF;
                        transform: translate(0px, 0px);
                    }

                        .sticky-icon a:hover img {
                            transform: rotate(360deg);
                        }

            /*.search_icon a:hover i  {
                transform:rotate(360deg);}*/
            .support24 {
                background: linear-gradient(344deg, #18dcdd, #0ceac7, #ff6f71, #76ffde);
                background-size: 200% 200%;
                animation: gradient 3s ease infinite;
                color: #FFF;
            }

            .ticket {
                background: linear-gradient(207deg, #44e1b4, #67e3cf, #e3c672cf, #f2dd0e);
                background-size: 200% 200%;
                animation: gradient 3s ease infinite;
                color: #FFF;
            }

            .mis {
                background: linear-gradient(358deg, #ee7752, #6fdf41, #e8d836, #36b5d8);
                background-size: 200% 200%;
                animation: gradient 3s ease infinite;
                color: #FFF;
            }



            .What {
                background: linear-gradient(220deg, #f5f5f5, #ececec, #41d523, #23d523);
                background-size: 200% 200%;
                animation: gradient 3s ease infinite;
                color: #FFF;
            }

            .sticky-icon a img {
                background-color: #FFF;
                height: 26px;
                width: 26px;
                color: #000;
                text-align: center;
                line-height: 40px;
                border-radius: 50%;
                margin-left: auto;
                margin-right: 0;
                order: 2;
                transition: all 0.5s;
            }

                .sticky-icon a img.fa-facebook-f {
                    background-color: #FFF;
                    color: #2C80D3;
                }

                .sticky-icon a img.fa-google-plus-g {
                    background-color: #FFF;
                    color: #d34836;
                }

                .sticky-icon a img.fa-instagram {
                    background-color: #FFF;
                    color: #FD1D1D;
                }

                .sticky-icon a img.fa-youtube {
                    background-color: #FFF;
                    color: #fa0910;
                }

                .sticky-icon a img.fa-twitter {
                    background-color: #FFF;
                    color: #53c5ff;
                }
        </style>

        <style>
            .birthday-modal {
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: rgba(0, 0, 0, 0.7);
                display: flex;
                justify-content: center;
                align-items: center;
                z-index: 10000;
                backdrop-filter: blur(5px);
            }

            .modal-content {
                background: linear-gradient(135deg, #ff9a9e, #fecfef, #fecfef, #ff9a9e);
                padding: 30px;
                border-radius: 20px;
                max-width: 400px;
                text-align: center;
                box-shadow: 0 20px 40px rgba(0, 0, 0, 0.3);
                animation: bounceIn 0.5s ease;
            }

            .wish-header {
                font-size: 24px;
                font-weight: bold;
                margin-bottom: 20px;
                color: #d63384;
            }

            .wish-text {
                font-size: 18px;
                margin-bottom: 25px;
                color: #333;
                line-height: 1.5;
            }

            .wish-footer {
                display: flex;
                gap: 10px;
                justify-content: center;
            }

            .send-btn,
            .close-btn {
                padding: 12px 24px;
                border: none;
                border-radius: 25px;
                font-size: 16px;
                cursor: pointer;
                transition: all 0.3s;
            }

            .send-btn {
                background: #28a745;
                color: white;
            }

            .send-btn:hover {
                background: #218838;
                transform: scale(1.05);
            }

            .close-btn {
                background: #6c757d;
                color: white;
            }

            .close-btn:hover {
                background: #545b62;
                transform: scale(1.05);
            }

            @keyframes bounceIn {
                0% {
                    transform: scale(0.3);
                    opacity: 0;
                }

                50% {
                    transform: scale(1.05);
                }

                70% {
                    transform: scale(0.9);
                }

                100% {
                    transform: scale(1);
                    opacity: 1;
                }
            }
        </style>















        <script src="https://cdn.jsdelivr.net/npm/apexcharts"></script>

        <!-- Your existing JS code stays same… -->
        <script type="text/javascript">
            // --- Utilities-- -
            function formatCurrency(value) {
                return new Intl.NumberFormat('en-IN', {
                    style: 'currency', currency: 'INR', minimumFractionDigits: 0, maximumFractionDigits: 0
                }).format(value);
            }

            function formatNumber(num) {
                return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
            }

            // --- Initialization ---
            const today = new Date();
            const dateStr = today.toLocaleDateString('en-US', { day: 'numeric', month: 'long', year: 'numeric' });
            const fullDateStr = today.toLocaleDateString('en-US', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' });

            //document.getElementById('headerDate').textContent = dateStr;
            //document.getElementById('currentDate').textContent = 'Overview for ' + fullDateStr;
            if (document.getElementById('headerDate')) {
                document.getElementById('headerDate').textContent = dateStr;
            }

            if (document.getElementById('currentDate')) {
                document.getElementById('currentDate').textContent = 'Overview for ' + fullDateStr;
            }


            const dateIds = ['collectionDate', 'admissionDate', 'enquiryDate', 'studentAttDate', 'staffAttDate', 'visitorsDate', 'studentBirthdayDateLabel', 'staffBirthdayDateLabel'];
            dateIds.forEach(id => {
                const el = document.getElementById(id);
                if (el) el.textContent = dateStr;
            });

            // --- Data Loading ---
            async function loadData() {
                try {
                    // 1. Stats
                    PageMethods.TodaysCollection(res => { if (res && res.length) document.getElementById('todayCollection').textContent = formatCurrency(res[0].BookSetNo || 0); });
                    PageMethods.GetTodayAdmission(res => { if (res && res.length) document.getElementById('todayAdmission').textContent = formatNumber(res[0].TotalFee || 0); });
                    PageMethods.TodaysEnquriy(res => { if (res && res.length) document.getElementById('todayEnquiry').textContent = formatNumber(res[0].BookSetNo || 0); });
                    PageMethods.StudentsAttendence(res => { if (res && res.length) document.getElementById('studentAttendance').textContent = formatNumber(res[0].BookSetNo || 0); });
                    PageMethods.StaffAttendence(res => { if (res && res.length) document.getElementById('staffAttendance').textContent = formatNumber(res[0].BookSetNo || 0); });
                    PageMethods.Visitorreport(res => { if (res && res.length) document.getElementById('visitorsToday').textContent = formatNumber(res[0].BookSetNo || 0); });

                    PageMethods.GetDashbordFeeData(res => {
                        if (res && res.length > 0) {
                            const data = res[0];
                            //document.getElementById('txtToatfee').textContent = formatNumber(data.TotalFee || 0);
                            document.getElementById('txtToatCollection').textContent = formatNumber(data.PaidFee || 0);
                            document.getElementById('txtDiscount').textContent = formatNumber(data.DiscountFee || 0);
                            document.getElementById('txtLate').textContent = formatNumber(data.lateFee || 0);
                            document.getElementById('txtPending').textContent = formatNumber(parseFloat(data.isInOutPaid) || 0);
                        }
                    });

                    // 2. Registration
                    PageMethods.TodaysStudentsTransportReg(res => { if (res && res.length) document.getElementById('transportCount').textContent = formatNumber(res[0].BookSetNo || 0); });
                    PageMethods.TodaysStudentsHostelReg(res => { if (res && res.length) document.getElementById('hostelCount').textContent = formatNumber(res[0].BookSetNo || 0); });
                    PageMethods.TodaysStudentsDayBoardingReg(res => { if (res && res.length) document.getElementById('dayBoardingCount').textContent = formatNumber(res[0].BookSetNo || 0); });

                    // 3. Birthdays
                    //PageMethods.Birthday1(res => { if (res && res.length) document.getElementById('studentBirthdayCount').textContent = formatNumber(res[0].BookSetNo || 0); });

                    PageMethods.Birthday1(res => {
                        if (res && res.length) {
                            const count = res[0].BookSetNo || 0; document.getElementById('studentBirthdayCount').textContent = formatNumber(count);
                            if (count > 0) {
                                attachBirthdayClickHandler();
                            }
                        }

                    });

                    //PageMethods.staffBirthday1(res => { if (res && res.length) document.getElementById('staffBirthdayCount').textContent = formatNumber(res[0].PaidFee || 0); });

                    PageMethods.staffBirthday1(res => {
                        debugger;
                        if (res && res.length) {
                            const count = res[0].PaidFee || 0; document.getElementById('staffBirthdayCount').textContent = formatNumber(count);
                            if (count > 0) {
                                attachBirthdayClickHandlerForStaff();
                            }
                        }

                    });



                    // 4. Charts

                    // Year Wise
                    //PageMethods.GetChartData(res => {
                    //    if (res && res.length) {
                    //        const cats = res.map(i => i.monthpp1).reverse();
                    //        const data = res.map(i => parseInt(i.monthp1) || 0).reverse();
                    //        new ApexCharts(document.querySelector("#chartYearWise"), {
                    //            series: [{ name: 'Students', data: data }],
                    //            chart: {
                    //                type: 'bar',
                    //                height: "100%",
                    //                fontFamily: 'Inter, sans-serif',
                    //                toolbar: { show: false },
                    //                offsetY: -15
                    //            },
                    //            grid: {
                    //                borderColor: '#f1f5f9',
                    //                padding: {
                    //                    top: 0, bottom: 0, left: 0, right: 0
                    //                }
                    //            },
                    //            colors: ['#232354'],
                    //            plotOptions: {
                    //                bar: {
                    //                    borderRadius: 4,
                    //                    columnWidth: '55%',
                    //                    barHeight: '70%'
                    //                }
                    //            },
                    //            dataLabels: { enabled: false },
                    //            xaxis: { categories: cats },
                    //            yaxis: { min: 0, forceNiceScale: true } // ADDED: Ensures minimum is 0, reducing top space.
                    //        }).render();

                    //    }
                    //});


                    PageMethods.GetChartData(res => {
                        if (res && res.length) {
                            const years = res.map(i => i.monthpp1).reverse();
                            const boysData = res.map(i => parseInt(i.monthp1) || 0).reverse();  // Boys
                            const girlsData = res.map(i => parseInt(i.monthp2) || 0).reverse(); // Girls
                            const TotalStudents = res.map(i => parseInt(i.monthp3) || 0).reverse(); // Total


                            //const testCategories =

                            new ApexCharts(document.querySelector("#chartYearWise"), {
                                series: [
                                    { name: 'Boys', data: boysData },
                                    { name: 'Girls', data: girlsData }
                                ],
                                chart: {
                                    type: 'bar',
                                    height: "100%",
                                    fontFamily: 'Inter, sans-serif',
                                    toolbar: { show: false },
                                    offsetY: -15
                                },
                                grid: {
                                    borderColor: '#f1f5f9',
                                    padding: {
                                        top: 0, bottom: 0, left: 0, right: 0
                                    }
                                },
                                colors: ['#4040bd', '#0aab59'], // Blue for Boys, Pink for Girls
                                plotOptions: {
                                    bar: {
                                        borderRadius: 4,
                                        columnWidth: '45%',  // Thoda kam spacing ke liye
                                        horizontal: false,
                                    }
                                },
                                dataLabels: {
                                    enabled: true,
                                    style: { fontSize: '12px' }
                                },
                                xaxis: {
                                    categories: years.map((year, index) => `${year} (Total: ${TotalStudents[index]})`),
                                    labels: {
                                        rotate: -45,
                                        style: {
                                            fontSize: '12px',
                                            fontWeight: 'bold'
                                        }
                                    }
                                },
                                yaxis: {
                                    min: 0,
                                    forceNiceScale: true,
                                    title: { text: 'Student Count' }
                                },
                                legend: {
                                    position: 'top',
                                    horizontalAlign: 'right',
                                    fontSize: '14px'
                                },
                                stroke: {
                                    show: true,
                                    width: 2,
                                    colors: ['transparent']
                                },
                                responsive: [{
                                    breakpoint: 480,
                                    options: {
                                        legend: { position: 'bottom' }
                                    }
                                }]
                            }).render();
                        }
                    });






                    // Student Count (Active/Left/Total)
                    PageMethods.GetChartDatanew(res => {
                        if (res && res.length) {
                            let active = 0, left = 0, total = 0;
                            res.forEach(i => {
                                const v = parseInt(i.monthp1) || 0;
                                if (i.monthpp1 === 'ACTIVE') active = v;
                                else if (i.monthpp1 === 'LEFT') left = v;
                                else if (i.monthpp1 === 'TOTAL') total = v;
                            });
                            new ApexCharts(document.querySelector("#chartStudentCount"), {
                                series: [{ name: 'Students', data: [active, left, total] }],
                                chart: { type: 'bar', height: 300, fontFamily: 'Inter, sans-serif', toolbar: { show: false } },
                                colors: ['#4040bd', '#ff0000bd', '#0aab59'],
                                plotOptions: { bar: { borderRadius: 4, columnWidth: '40%', distributed: true } },
                                dataLabels: { enabled: true },
                                xaxis: { categories: ['Active', 'Left', 'Total'] },
                                legend: { show: false },
                                grid: { padding: { top: 0 } }

                            }).render();
                        }
                    });

                    // Section Wise
                    PageMethods.GetPieData(res => {
                        if (res && res.length) {
                            new ApexCharts(document.querySelector("#chartSectionWise"), {
                                series: res.map(i => parseInt(i.Student) || 0),
                                labels: res.map(i => `${i.Batch}(${i.Student})`),
                                chart: { type: 'donut', height: 320, fontFamily: 'Inter, sans-serif' },
                                colors: ['#0aab59d9', '#4040bd', '#fe4400', '#d49b27', '#c0392b'],
                                plotOptions: {
                                    pie: {
                                        donut: {
                                            size: '65%',
                                            labels: {
                                                show: true,
                                                total: {
                                                    show: true,
                                                    showAlways: true,
                                                    label: 'Total Students',
                                                    fontSize: '14px',
                                                    fontWeight: 600,
                                                    color: '#374151',
                                                    formatter: function (w) {
                                                        return w.globals.seriesTotals.reduce((a, b) => a + b, 0);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                },
                                legend: {
                                    position: 'bottom',
                                    labels: {
                                        useSeriesColors: true
                                    }
                                }
                            }).render();
                        }
                    });


                    // Staff Gender
                    PageMethods.GetPieData1(res => {
                        debugger;
                        if (res && res.length) {
                            new ApexCharts(document.querySelector("#chartStaff"), {
                                series: res.map(i => parseInt(i.Student) || 0),
                                labels: res.map((i, index) => `${i.Batch}(${i.Student})`), // Format: Male(20)
                                //labels: res.map(i => i.Batch),
                                chart: { type: 'donut', height: 220, fontFamily: 'Inter, sans-serif' },
                                colors: ['#4040bd', '#0aab59'],
                                plotOptions: {
                                    pie: {
                                        donut: {
                                            size: '65%',
                                            labels: {
                                                show: true,
                                                total: {
                                                    show: true,
                                                    showAlways: true,
                                                    label: 'Total Staff',
                                                    fontSize: '14px',
                                                    fontWeight: 600,
                                                    color: '#374151',
                                                    formatter: function (w) {
                                                        return w.globals.seriesTotals.reduce((a, b) => a + b, 0);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                },
                                legend: {
                                    position: 'bottom',
                                    labels: {
                                        useSeriesColors: true
                                    }
                                },
                                //dataLabels: { enabled: false } // Ensure no overlapping labels
                            }).render();
                        }
                    });


                    // Deleted
                    //PageMethods.StudentsDeleted(delStu => {
                    //    PageMethods.StudentsDeletedReceipt(delRec => {

                    //        const s = (delStu && delStu.length) ? (delStu[0].BookSetNo || 0) : 0;
                    //        const r = (delRec && delRec.length) ? (delRec[0].BookSetNo || 0) : 0;

                    //        // FILL TOP STATS CARDS
                    //        document.getElementById("deletedStudents").textContent = s;
                    //        document.getElementById("deletedReceipts").textContent = r;

                    //        // If you added a TOTAL deleted stat card:
                    //        if (document.getElementById("deletedTotal"))
                    //            document.getElementById("deletedTotal").textContent = s + r;

                    //    });
                    //});


                    // 5. Holidays                 
                    loadHolidays();



                    PageMethods.GetDashbordEnquery(res => {
                        if (res && res.length > 0) {
                            const data = res[0];
                            //document.getElementById('txtToatfee').textContent = formatNumber(data.TotalFee || 0);
                            document.getElementById('txtToatEnquery').textContent = formatNumber(data.Total1 || 0);
                            document.getElementById('txtTaken').textContent = formatNumber(data.Total2 || 0);
                            document.getElementById('txtReject').textContent = formatNumber(data.ReturnAmountTostudent || 0);
                            document.getElementById('txtBalance').textContent = formatNumber(parseFloat(data.ChildCount) || 0);
                        }
                    });

                } catch (e) {
                    console.error(e);
                } finally {
                    //setTimeout(() => document.getElementById('loader').style.display = 'none', 800);
                }
            }

            let holidayList = [];
            let loadedHolidayYear = null;

            function loadHolidays() {

                // 🚀 Prevent unnecessary calls
                if (loadedHolidayYear === currentYear) {
                    buildCalendar(); // just rebuild UI
                    return;
                }

                loadedHolidayYear = currentYear;

                PageMethods.GetHolidayList(currentYear, function (res) {

                    holidayList = {};

                    res.forEach(h => {
                        let date = new Date(h.Date);
                        let mm = String(date.getMonth() + 1).padStart(2, "0");
                        let dd = String(date.getDate()).padStart(2, "0");

                        holidayList[`${mm}-${dd}`] = h.Subject;
                    });

                    buildCalendar();
                });
            }

            let currentMonth = new Date().getMonth();
            let currentYear = new Date().getFullYear();



            function buildCalendar() {
                const monthNames = [
                    "January", "February", "March", "April", "May", "June",
                    "July", "August", "September", "October", "November", "December"
                ];

                const today = new Date();
                const firstDay = new Date(currentYear, currentMonth, 1).getDay();
                const totalDays = new Date(currentYear, currentMonth + 1, 0).getDate();

                document.getElementById("calendarMonthLabel").innerText =
                    `${monthNames[currentMonth]} ${currentYear}`;

                let table =
                    `<tr>
            <th style="color:red;">Sun</th>
            <th>Mon</th>
            <th>Tue</th>
            <th>Wed</th>
            <th>Thu</th>
            <th>Fri</th>
            <th>Sat</th>
        </tr><tr>`;

                let cell = 0;

                // Blank cells before 1st day
                for (let i = 0; i < firstDay; i++) {
                    table += `<td></td>`;
                    cell++;
                }

                // Dates
                for (let d = 1; d <= totalDays; d++) {

                    const dateObj = new Date(currentYear, currentMonth, d);
                    const day = dateObj.getDay(); // 0=Sunday

                    const mm = String(currentMonth + 1).padStart(2, "0");
                    const dd = String(d).padStart(2, "0");
                    const key = `${mm}-${dd}`;

                    let classList = "";

                    // Highlight today
                    const isToday =
                        d === today.getDate() &&
                        currentMonth === today.getMonth() &&
                        currentYear === today.getFullYear();

                    if (isToday) classList += " today ";

                    // Highlight Sundays (red)
                    if (day === 0) classList += " sunday ";

                    // Highlight fixed Indian holidays
                    //if (indianFixedHolidays[key]) classList += " holiday ";
                    let holidayName = "";

                    // DB holiday
                    if (holidayList[key]) {
                        classList += " holiday ";
                        holidayName = holidayList[key];
                    }


                    // Generate cell
                    //table += `<td class="${classList}" title="${indianFixedHolidays[key] || ""}">
                    //    ${d}
                    //  </td>`;
                    table += `<td class="${classList}" title="${holidayName}">
            ${d}
          </td>`;

                    cell++;

                    if (cell % 7 === 0) table += "</tr><tr>";
                }

                table += "</tr>";

                document.getElementById("dashboardCalendarTable").innerHTML = table;
            }

            function changeMonth(direction) {
                currentMonth += direction;

                if (currentMonth < 0) {
                    currentMonth = 11;
                    currentYear--;
                }
                if (currentMonth > 11) {
                    currentMonth = 0;
                    currentYear++;
                }

                loadHolidays(); // 👈 IMPORTANT
            }


            // Start
            if (typeof Sys !== 'undefined' && Sys.Application) {
                Sys.Application.add_load(loadData);
                Sys.Application.add_load(buildCalendar);   // 👈 ADD THIS
            } else {
                window.addEventListener('load', loadData);
                window.addEventListener('load', buildCalendar); // 👈 ADD THIS
            }


            /*Start Birhtday Wish*/

            function attachBirthdayClickHandler() {
                const countEl = document.getElementById('studentBirthdayCount');
                countEl.style.cursor = 'pointer'; // Make it clickable
                countEl.style.color = '#ff6b6b';   // Festive color

                countEl.addEventListener('click', function () {
                    showBirthdayWishPopup();
                });
            }
            function attachBirthdayClickHandlerForStaff() {
                debugger;
                const countEl = document.getElementById('staffBirthdayCount');
                if (countEl) {  // ✅ Null check added
                    countEl.style.cursor = 'pointer';
                    countEl.style.color = '#ff6b6b';

                    countEl.addEventListener('click', function () {
                        showBirthdayWishPopupForStaff();
                    });
                    console.log('Staff handler attached'); // ✅ Debug log
                }
                else {
                    console.log('staffBirthdayCount element not found'); // ✅ Debug
                }
            }

            function showBirthdayWishPopup() {
                // Birthday wishes array
                const wishes = [
                    " Happy Birthday, dear student! On this special day, as you celebrate another year of growth, I reflect on the incredible young person you have become. Your kindness brightens our classroom, your curiosity inspires us all, and your determination shows the bright future ahead. From your thoughtful contributions to the big milestones you have achieved, you have made learning a joy. May this birthday bring you endless joy, good health, and every success you deserve. Here is to more discoveries, achievements, and a year filled with knowledge and happiness!",
                    " Happy Birthday, dear student! Today marks not just another year, but a testament to your resilience, growth, and bright spirit. You have overcome challenges with grace, turned lessons into opportunities, and built a path that is truly your own. As you step into this new chapter, dream big, study hard, and believe in your unlimited potential. Surround yourself with positivity, chase your passions, and let this year be your most extraordinary yet. Wishing you boundless energy, prosperity, and moments of true accomplishment. Celebrate your journey today!",
                    " Dear student, Happy Birthday! You are growing into such an amazing person—too wonderful to count the candles! Can you believe another year has passed? It has been filled with your epic wins in class, fun moments, and all the progress you have made. You have a magical way of turning ordinary lessons into exciting adventures, whether through your smart questions or creative ideas. This year, may your life be packed with great grades, fun learning, surprise successes, and good vibes. Here is to getting better and bolder every year—keep shining, birthday star!",
                    " Happy Birthday, dear student! Thinking of our time together, my heart fills with pride for the wonderful person you are. You have been a bright light in class, eager to learn and grow through every lesson. On your special day, I wish you deep peace, strong health, and a heart full of confidence. May every goal you set come true, every opportunity open wide, and every moment remind you how valued you are. Thank you for being such a dedicated student—here is to a birthday as bright as your future!"
                ];

                // Pick random wish
                const randomWish = wishes[Math.floor(Math.random() * wishes.length)];
                debugger;
                // Create modal HTML
                const modalHtml = `
        <div id="birthdayModal" class="birthday-modal" onclick="closeModal(event)">
            <div class="modal-content" onclick="event.stopPropagation()">
                <div class="wish-header">Birthday Celebrations! &#127874;</div>
                <div class="wish-text">${randomWish}</div>
                <div class="wish-footer">
                    <button id="sendWishBtn" class="send-btn">Send Wish</button>
                </div>
            </div>
        </div>
    `;

                // Insert modal into body
                document.body.insertAdjacentHTML('beforeend', modalHtml);

                // Send button handler (customize as needed - e.g., copy, share, or AJAX call)
                document.getElementById('sendWishBtn').addEventListener('click', function () {
                    const wishText = document.querySelector('.wish-text').textContent;
                    debugger;
                    SendBirthdayWish(wishText);
                    closeModal();
                });

                // Auto-focus close button
                //document.getElementById('closeBtn').focus();
            }
            function showBirthdayWishPopupForStaff() {
                debugger;
                const staffWishes = [  // ✅ Staff के लिए अलग wishes
                    "Happy Birthday dear Staff! Your dedication inspires us all. &#127874;",
                    "Wishing you a fantastic year ahead! Thank you for your guidance. &#127881;",
                    "Happy Birthday! Your hard work makes a difference every day. &#127775;"
                ];

                const randomWish = staffWishes[Math.floor(Math.random() * staffWishes.length)];

                const modalHtml = `
        <div id="birthdayModal" class="birthday-modal" onclick="closeModal(event)">
            <div class="modal-content" onclick="event.stopPropagation()">
                <div class="wish-header">Staff Birthday Wish! &#127874;</div>
                <div class="wish-text">${randomWish}</div>
                <div class="wish-footer">
                    <button id="sendWishBtn" class="send-btn">Send Wish</button>
                </div>
            </div>
        </div>
    `;

                document.body.insertAdjacentHTML('beforeend', modalHtml);

                document.getElementById('sendWishBtn').addEventListener('click', function () {
                    const wishText = document.querySelector('.wish-text').textContent;
                    SendBirthdayWishToStaff(wishText);  // ✅ Correct function
                });
            }

            function closeModal(event) {
                const modal = document.getElementById('birthdayModal');
                if (modal) {
                    modal.remove();
                }
            }


            function SendBirthdayWish(wishText) {  // ✅ Fixed name
                $('#wait').show();
                try {
                    $.ajax({
                        type: "POST",
                        url: "HomPg.aspx/SendBirthdayWish",  // ✅ Fixed typo
                        data: JSON.stringify({ Wish: wishText }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d >= 1) {
                                jAlert('Send Your Best Wishes Successfully on his/her Notice', '!!!Birthday Message!!!', function (r) {
                                    $('#wait').hide();
                                });
                            }
                            else if (msg.d == -1) {
                                jAlert('Something is missing', 'Alert', function (r) {
                                    $('#wait').hide();
                                });
                            }
                            else {
                                jAlert('Sorry Techincal Issue Please contact administrator', 'Alert', function (r) {
                                    $('#wait').hide();
                                });
                            }
                        },
                        error: function (xhr) {
                            debugger;
                            console.log(xhr.responseText); // 👈 debug help
                            jAlert('Loading Error', 'Error Message', function () {
                                $('#wait').hide();
                            });
                        }
                    });

                } catch (e) {
                    debugger;
                    $('#wait').hide();
                    alert(e);
                }
            }
            function SendBirthdayWishToStaff(wishText) {
                debugger;
                $('#wait').show();
                try {
                    $.ajax({
                        type: "POST",
                        url: "HomPg.aspx/SendBirthdayWishToStaff",
                        data: JSON.stringify({ Wish: wishText }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $('#wait').hide();
                            if (msg.d >= 1) {
                                jAlert('Birthday wish sent to the staff!', '!!!Birthday Message!!!', function () { });
                                $('#wait').hide();
                            }
                            else if (msg.d == -1) {
                                jAlert('Somthis is Missing', 'Alert', function () { });
                                $('#wait').hide();
                            }
                            else {
                                jAlert('Technical Issue - contact to Admin', 'Error', function () { });
                                $('#wait').hide();
                            }
                        },
                        error: function (xhr) {
                            $('#wait').hide();
                            console.error('Staff AJAX Error:', xhr.responseText);
                            jAlert('Network Error', 'Error', function () { });
                        }
                    });
                } catch (e) {
                    $('#wait').hide();
                    console.error('Staff Send Error:', e);
                }
            }


            /*End Birhtday Wish*/

        </script>
        <!--Start of Tawk.to Script-->
<script type="text/javascript">
    var Tawk_API = Tawk_API || {}, Tawk_LoadStart = new Date();
    (function () {
        var s1 = document.createElement("script"), s0 = document.getElementsByTagName("script")[0];
        s1.async = true;
        s1.src = 'https://embed.tawk.to/60d2e3f97f4b000ac03911ff/1f8rsl27a';
        s1.charset = 'UTF-8';
        s1.setAttribute('crossorigin', '*');
        s0.parentNode.insertBefore(s1, s0);
    })();
</script>
<!--End of Tawk.to Script-->

    </asp:Content>