<%@ Page Title="Std Wise Timetable Report" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StdWiseLecturerReport.aspx.cs" Inherits="class_TT_StdWiseLecturerReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Core Styles & Fonts -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="Style/ClassTTCommon.css?v=29" rel="stylesheet" type="text/css" />

    <!-- High-Fidelity Styles for Consolidated Layout -->
    <style>
        /* Toggle Segmented Control Styling */
        .report-toggle-group {
            display: flex;
            background: #f1f5f9;
            padding: 4px;
            border-radius: 10px;
            border: 1px solid #e2e8f0;
            align-items: center;
            height: 40px;
            box-sizing: border-box;
        }
        .report-toggle-option {
            flex: 1;
            text-align: center;
        }
        .report-toggle-option input[type="radio"] {
            display: none;
        }
        .report-toggle-option label {
            display: block;
            padding: 8px 12px;
            font-size: 12px;
            font-weight: 700;
            color: #64748b;
            border-radius: 7px;
            cursor: pointer;
            transition: all 0.2s ease;
            user-select: none;
            text-transform: uppercase;
            letter-spacing: 0.3px;
            margin-bottom: 0;
            white-space: nowrap;
        }
        .report-toggle-option input[type="radio"]:checked + label {
            background: #ffffff;
            color: #4f46e5;
            box-shadow: 0 2px 4px rgba(0,0,0,0.05);
        }

        /* Single Consolidated Horizontal Filter Layout */
        .horizontal-filter-bar {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 16px;
            background: #fafafc;
            padding: 20px 24px;
            border-bottom: 1px solid #e2e8f0;
            box-sizing: border-box;
        }
        
        .h-filter-item {
            flex: 1;
            min-width: 150px;
        }

        .h-filter-item-lg {
            flex: 1.2;
            min-width: 180px;
        }

        .h-filter-item-sm {
            flex: 0.6;
            min-width: 100px;
        }

        .h-filter-btn-container {
            flex: 0;
            min-width: 140px;
        }

        /* Clean up component overrides inside filter bar */
        .horizontal-filter-bar .form-group {
            margin-bottom: 0 !important;
        }
        .horizontal-filter-bar .form-control {
            height: 40px !important;
            padding-top: 0 !important;
            padding-bottom: 0 !important;
            font-size: 13px;
            line-height: 40px !important;
        }
        .horizontal-filter-bar select.form-control {
            line-height: 38px !important;
        }

        /* Cards & Outputs */
        .date-report-day-block {
            margin-bottom: 30px;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 16px;
            box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);
            overflow: hidden;
        }
        .date-report-day-header {
            padding: 16px 24px;
            background: linear-gradient(to right, #f8fafc, #eff6ff);
            border-bottom: 1px solid #e2e8f0;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        .date-report-day-title {
            font-size: 16px;
            font-weight: 800;
            color: #1e3a8a;
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .date-report-day-badge {
            font-size: 11px;
            font-weight: 700;
            background: #dbeafe;
            color: #1d4ed8;
            padding: 4px 12px;
            border-radius: 20px;
            text-transform: uppercase;
        }

        .lectures-list-wrapper {
            padding: 0;
        }
        .lecture-row-item {
            display: grid;
            grid-template-columns: 150px 2fr 1.5fr 1fr;
            padding: 16px 24px;
            border-bottom: 1px solid #f1f5f9;
            align-items: center;
            transition: background 0.2s;
        }
        .lecture-row-item:hover {
            background: #f8fafc;
        }
        .lecture-row-item:last-child {
            border-bottom: none;
        }
        .lect-time {
            font-size: 12px;
            font-weight: 700;
            color: #4b5563;
        }
        .lect-subject {
            font-size: 14px;
            font-weight: 700;
            color: #111827;
        }
        .lect-teacher {
            font-size: 13px;
            font-weight: 500;
            color: #4b5563;
            display: flex;
            align-items: center;
            gap: 6px;
        }
        .lect-room {
            font-size: 13px;
            font-weight: 600;
            color: #0d9488;
            display: flex;
            align-items: center;
            gap: 6px;
        }
        .lect-period-badge {
            font-size: 10px;
            font-weight: 800;
            color: #3b82f6;
            background: #eff6ff;
            padding: 2px 6px;
            border-radius: 4px;
            display: inline-block;
            margin-bottom: 4px;
            border: 1px solid #bfdbfe;
        }
        .recess-row-item {
            background: #fffbeb;
            grid-template-columns: 150px 1fr;
            display: grid;
            padding: 14px 24px;
            align-items: center;
            border-bottom: 1px solid #fde68a;
        }
        .recess-label-box {
            color: #b45309;
            font-weight: 800;
            font-size: 13px;
            letter-spacing: 0.5px;
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .recess-time-box {
            font-size: 12px;
            font-weight: 700;
            color: #b45309;
            opacity: 0.9;
        }

        /* GREEN Styled Feature Navigation Bar for Reports Module */
        .tt-feature-nav-green {
            display: flex;
            flex-wrap: wrap;
            gap: 12px;
            background: #10b981 !important; /* Vibrant Emerald Green! */
            padding: 14px 20px;
            border-radius: 12px;
            margin-bottom: 24px;
            box-shadow: 0 4px 6px -1px rgba(0,0,0,0.05);
            align-items: center;
        }
    </style>

    <div class="tt-wrapper">
        
        <!-- GREEN Feature Navigation Bar for Reports Module -->
        <div class="tt-feature-nav-green">
            <div class="tt-feature-nav-title">
                <i class="fas fa-chart-pie"></i> Timetable Report Modules
            </div>
            <div class="tt-feature-options">
                <label class="tt-feature-radio">
                    <input type="radio" name="rpt_module" value="teacher_wise" onclick="window.open('TeacherWiseReport.aspx','_self');" /> Teacher-Wise Timetable
                </label>
                <label class="tt-feature-radio" style="margin-left:15px;">
                    <input type="radio" name="rpt_module" value="std_wise" checked="checked" onclick="window.open('StdWiseLecturerReport.aspx','_self');" /> Standard-Wise Report
                </label>
                <label class="tt-feature-radio" style="margin-left:15px;">
                    <input type="radio" name="rpt_module" value="subject_wise" onclick="window.open('SubjectWiseReport.aspx','_self');" /> Subject-Wise Report
                </label>
                <label class="tt-feature-radio" style="margin-left:15px;">
                    <input type="radio" name="rpt_module" value="location_wise" onclick="window.open('LocationWiseReport.aspx','_self');" /> Location-Wise Report
                </label>
            </div>
        </div>

        <!-- High-Fidelity Page Header -->
        <div class="tt-header">
            <div class="tt-title-group">
                <h1>Standard-Wise Timetable Report</h1>
                <p>Analyze, preview, and export chronological high-quality academic schedules.</p>
            </div>
            <div class="tt-header-actions">
                <a href="CreateClassTT.aspx" class="btn-tt" style="background:#ffffff; color:#4f46e5; border:1.5px solid #e0e7ff; box-shadow:0 1px 3px rgba(0,0,0,0.05); padding: 10px 16px;">
                    <i class="fas fa-arrow-left"></i> Return to List
                </a>
            </div>
        </div>

        <!-- Consolidated Single Full-Width Card -->
        <div class="tt-card" style="width: 100%;">
            
            <!-- Integrated Horizontal Filter Bar -->
            <div class="horizontal-filter-bar">
                
                <!-- 1. Segmented Mode Selector -->
                <div class="h-filter-item-lg">
                    <div class="report-toggle-group">
                        <div class="report-toggle-option">
                            <input type="radio" name="reportMode" id="modeDay" value="day" checked>
                            <label for="modeDay"><i class="far fa-calendar"></i> Day-Wise</label>
                        </div>
                        <div class="report-toggle-option">
                            <input type="radio" name="reportMode" id="modeMonthly" value="monthly">
                            <label for="modeMonthly"><i class="far fa-calendar-alt"></i> Monthly</label>
                        </div>
                    </div>
                </div>

                <!-- 2. Academic Batch Selector -->
                <div class="h-filter-item">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Academic Batch</label>
                        <div class="form-control-wrapper">
                            <i class="fas fa-graduation-cap" style="font-size:13px; left:12px;"></i>
                            <select id="ddlbatch" class="form-control" style="padding-left: 34px;">
                                <option value="">-- Select --</option>
                            </select>
                        </div>
                    </div>
                </div>

                <!-- 3. Standard / Class Selector -->
                <div class="h-filter-item">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Standard / Class</label>
                        <div class="form-control-wrapper">
                            <i class="fas fa-users" style="font-size:13px; left:12px;"></i>
                            <select id="ddlclass" class="form-control" disabled style="padding-left: 34px;">
                                <option value="">-- Select --</option>
                            </select>
                        </div>
                    </div>
                </div>

                <!-- 4. Division Selector -->
                <div class="h-filter-item-sm">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Division</label>
                        <div class="form-control-wrapper">
                            <i class="fas fa-layer-group" style="font-size:13px; left:12px;"></i>
                            <select id="ddldivision" class="form-control" disabled style="padding-left: 34px;">
                                <option value="">-- Div --</option>
                            </select>
                        </div>
                    </div>
                </div>

                <!-- 5. Dynamic Day Calendar (Singular Date) -->
                <div id="dayFiltersContainer" class="h-filter-item">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Select Date</label>
                        <div class="form-control-wrapper">
                            <i class="far fa-calendar-alt" style="font-size:13px; left:12px;"></i>
                            <input type="date" id="txtDay" class="form-control" style="padding-left: 34px;">
                        </div>
                    </div>
                </div>

                <!-- 5. Dynamic Month Selector -->
                <div id="monthFiltersContainer" class="h-filter-item" style="display: none;">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Select Month & Year</label>
                        <div class="form-control-wrapper">
                            <i class="far fa-calendar-check" style="font-size:13px; left:12px;"></i>
                            <input type="month" id="txtMonth" class="form-control" style="padding-left: 34px;">
                        </div>
                    </div>
                </div>

                <!-- 6. Run Report Action Trigger -->
                <div class="h-filter-btn-container">
                    <button type="button" id="btnGenerate" class="btn-tt btn-tt-primary" style="width:100%; height:40px; margin-top:0; padding: 0 16px;">
                        <i class="fas fa-chart-line"></i> View Report
                    </button>
                </div>

            </div>

            <!-- Main Integrated Report Output Content Container -->
            <div id="reportOutput" style="padding: 30px; min-height: 450px; box-sizing:border-box;">
                <!-- Initial Empty Prompt -->
                <div id="emptyState" style="text-align: center; padding: 80px 0;">
                    <div style="width: 80px; height: 80px; background: #eff6ff; border-radius: 50%; display: flex; align-items: center; justify-content: center; margin: 0 auto 18px auto; border: 1px solid #dbeafe;">
                        <i class="fas fa-filter" style="font-size: 32px; color: #3b82f6;"></i>
                    </div>
                    <h3 style="font-size: 18px; font-weight: 800; color: #1e293b; margin-bottom: 6px;">Refine Filters to Generate</h3>
                    <p style="color: #64748b; font-size: 13px; max-width: 420px; margin: 0 auto; line-height: 1.5;">
                        Specify the Academic Batch, Standard, and Division above, and configure a single date or entire month to render a pristine chronological lecture schedule.
                    </p>
                </div>

                <!-- Loading Core Visual Component -->
                <div id="reportLoader" style="display: none; text-align: center; padding: 80px 0;">
                    <div style="display:flex; flex-direction:column; align-items:center; justify-content:center; gap:12px;">
                        <div style="width:40px; height:40px; border:4px solid #f3f3f3; border-top:4px solid #4f46e5; border-radius:50%; animation:spin 1s linear infinite;"></div>
                        <p style="font-weight:700; color:#4f46e5; font-size:14px; letter-spacing:0.3px;">Compiling lecture schedules...</p>
                    </div>
                </div>

                <!-- Realtime Injected Report Layout Targets -->
                <div id="reportContent" style="display: none;"></div>
            </div>

        </div>
    </div>

    <!-- Static Component Libraries -->
    <script src="Javascript/ClassTTBaseV2.js?v=46" type="text/javascript"></script>
    <script src="Javascript/StdWiseReportController.js?v=2" type="text/javascript"></script>

    <style>
        @keyframes spin { 0% { transform: rotate(0deg); } 100% { transform: rotate(360deg); } }
    </style>
</asp:Content>
