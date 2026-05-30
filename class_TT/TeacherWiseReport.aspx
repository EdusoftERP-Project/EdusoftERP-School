<%@ Page Title="Teacher-Wise Timetable Report" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="TeacherWiseReport.aspx.cs" Inherits="class_TT_TeacherWiseReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Premium Visual Identity Assets & Font Foundations -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="Style/ClassTTCommon.css?v=45" rel="stylesheet" type="text/css" />

    <style>
        body { font-family: 'Plus Jakarta Sans', sans-serif !important; background: #f8fafc; }
        
        /* Custom overrides for the Horizontal Filter Bar adapted for 6 items */
        .horizontal-filter-bar {
            display: flex;
            flex-wrap: wrap;
            gap: 16px;
            align-items: flex-end;
            background: rgba(255, 255, 255, 0.6);
            border-radius: 12px;
            padding: 18px;
            border: 1px solid #f1f5f9;
            margin-bottom: 20px;
        }
        
        .h-filter-item {
            flex: 1;
            min-width: 160px;
        }
        .h-filter-item-lg {
            flex: 1.2;
            min-width: 200px;
        }
        .h-filter-item-sm {
            flex: 0.8;
            min-width: 120px;
        }

        /* Premium Toggle Group */
        .report-toggle-group {
            display: flex;
            background: #f1f5f9;
            padding: 4px;
            border-radius: 10px;
            height: 44px;
            align-items: center;
        }
        .report-toggle-option {
            flex: 1;
            position: relative;
            height: 100%;
        }
        .report-toggle-option input[type="radio"] {
            opacity: 0;
            position: absolute;
            width: 100%;
            height: 100%;
            cursor: pointer;
            z-index: 2;
        }
        .report-toggle-option label {
            position: absolute;
            top: 0; left: 0; right: 0; bottom: 0;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 12px;
            font-weight: 700;
            color: #64748b;
            border-radius: 8px;
            transition: all 0.2s ease;
            z-index: 1;
            margin: 0;
            gap: 6px;
        }
        .report-toggle-option input[type="radio"]:checked + label {
            background: #ffffff;
            color: #4f46e5;
            box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
        }

        /* Chronological Blocks Layout Definitions */
        .date-blocks-scroller {
            display: flex;
            flex-direction: column;
            gap: 20px;
            margin-top: 25px;
        }
        .date-report-day-block {
            border: 1.5px solid #e2e8f0;
            border-radius: 14px;
            background: #ffffff;
            overflow: hidden;
            transition: transform 0.2s ease, box-shadow 0.2s ease;
            box-shadow: 0 1px 2px rgba(0,0,0,0.02);
        }
        .date-report-day-block:hover {
            transform: translateY(-2px);
            box-shadow: 0 10px 20px -5px rgba(0, 0, 0, 0.05);
        }
        .date-report-day-header {
            background: #f8fafc;
            border-bottom: 1.5px solid #e2e8f0;
            padding: 14px 24px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        .date-report-day-title {
            font-size: 15px;
            font-weight: 800;
            color: #1e293b;
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .date-report-day-badge {
            background: #eff6ff;
            color: #3b82f6;
            padding: 4px 10px;
            border-radius: 20px;
            font-size: 11.5px;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            border: 1px solid #dbeafe;
        }
        .lectures-list-wrapper {
            display: flex;
            flex-direction: column;
        }
        
        /* Customized row configuration for teacher dashboard - displays class and subject */
        .lecture-row-item {
            grid-template-columns: 150px 1fr 1.2fr 1fr;
            display: grid;
            padding: 18px 24px;
            align-items: center;
            border-bottom: 1px solid #f1f5f9;
            transition: background 0.15s;
            gap: 16px;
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
            display: flex;
            flex-direction: column;
            gap: 3px;
        }
        .lect-class-badge {
            display: inline-flex;
            align-items: center;
            gap: 4px;
            font-size: 13px;
            font-weight: 600;
            color: #6366f1;
            background: #eef2ff;
            padding: 3px 8px;
            border-radius: 6px;
            border: 1px solid #e0e7ff;
            width: fit-content;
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
                    <input type="radio" name="rpt_module" value="teacher_wise" checked="checked" onclick="window.open('TeacherWiseReport.aspx','_self');" /> Teacher-Wise Timetable
                </label>
                <label class="tt-feature-radio" style="margin-left:15px;">
                    <input type="radio" name="rpt_module" value="std_wise" onclick="window.open('StdWiseLecturerReport.aspx','_self');" /> Standard-Wise Report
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
                <h1>Teacher-Wise Timetable Report</h1>
                <p>Display comprehensive, optimized schedules structured directly around teaching staff allocations.</p>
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
                <div class="h-filter-item-lg" style="min-width: 180px;">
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

                <!-- 2. Teacher Selector -->
                <div class="h-filter-item-lg">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Teacher / Lecturer</label>
                        <div class="form-control-wrapper">
                            <i class="fas fa-chalkboard-teacher" style="font-size:13px; left:12px;"></i>
                            <select id="ddlTeacher" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; font-weight:600; border-radius:10px;">
                                <option value="">-- Select Teacher --</option>
                            </select>
                        </div>
                    </div>
                </div>

                <!-- 3. Academic Batch Selector (Dynamic Cascade) -->
                <div class="h-filter-item">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Filter: Academic Batch</label>
                        <div class="form-control-wrapper">
                            <i class="fas fa-graduation-cap" style="font-size:13px; left:12px;"></i>
                            <select id="ddlBatch" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; font-weight:600; border-radius:10px;">
                                <option value="">-- All Batches --</option>
                            </select>
                        </div>
                    </div>
                </div>

                <!-- 4. Class Selector (Dynamic Cascade) -->
                <div class="h-filter-item">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Filter: Standard / Class</label>
                        <div class="form-control-wrapper">
                            <i class="fas fa-university" style="font-size:13px; left:12px;"></i>
                            <select id="ddlClass" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; font-weight:600; border-radius:10px;">
                                <option value="">-- All Classes --</option>
                            </select>
                        </div>
                    </div>
                </div>

                <!-- 5. Division Selector (Dynamic Cascade) -->
                <div class="h-filter-item-sm">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Filter: Division</label>
                        <div class="form-control-wrapper">
                            <i class="fas fa-users" style="font-size:13px; left:12px;"></i>
                            <select id="ddlDivision" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; font-weight:600; border-radius:10px;">
                                <option value="">-- All Divs --</option>
                            </select>
                        </div>
                    </div>
                </div>

                <!-- 6. Date Constraints Container (Dynamic Day/Month Input) -->
                <div class="h-filter-item-lg" style="min-width: 180px;">
                    
                    <!-- Mode 1: Single Day Input Selector -->
                    <div id="dayFiltersContainer" class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Select Specific Date</label>
                        <div class="form-control-wrapper">
                            <i class="far fa-calendar-check" style="font-size:13px; left:12px; color:#4f46e5;"></i>
                            <input type="date" id="txtDayDate" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; border-radius:10px; font-weight:600;" />
                        </div>
                    </div>

                    <!-- Mode 2: Month/Year Selection Selector -->
                    <div id="monthFiltersContainer" class="form-group" style="display: none;">
                        <label style="font-size:11px; margin-bottom:5px;">Select Month & Year</label>
                        <div class="form-control-wrapper">
                            <i class="far fa-calendar-alt" style="font-size:13px; left:12px; color:#0ea5e9;"></i>
                            <input type="month" id="txtMonthPeriod" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; border-radius:10px; font-weight:600;" />
                        </div>
                    </div>

                </div>

                <!-- 7. Generative Analytics Catalyst (Submit) -->
                <div class="h-filter-item-sm" style="min-width: 120px;">
                    <button type="button" id="btnSubmitFilter" class="btn-tt" style="height:42px; border-radius:10px; justify-content:center; background:linear-gradient(135deg, #4f46e5, #6366f1); font-weight:800; font-size:13px; box-shadow:0 4px 12px rgba(79, 70, 229, 0.2);">
                        <i class="fas fa-play"></i> View Report
                    </button>
                </div>

            </div>

            <!-- Real-Time Hydration Loader State Container -->
            <div id="reportLoader" style="display:none; padding: 100px 0; text-align: center;">
                <div class="tt-spinner" style="width: 50px; height: 50px; margin: 0 auto 20px auto; border-color: rgba(79, 70, 229, 0.1); border-top-color: #4f46e5;"></div>
                <h4 style="color: #1e293b; font-weight: 700; margin-bottom: 6px; font-size:16px;">Generating Chronological Master Schedule...</h4>
                <p style="color: #64748b; font-size: 13px;">Processing time rules and merging placement matrix data</p>
            </div>

            <!-- Visual Zero-State Empty Indicator Container -->
            <div id="emptyStateContainer" style="padding: 60px 0; text-align: center;">
                <div style="width: 90px; height: 90px; background: #f1f5f9; border-radius: 50%; display: flex; align-items: center; justify-content: center; margin: 0 auto 20px auto;">
                    <i class="fas fa-file-signature" style="font-size: 34px; color: #94a3b8;"></i>
                </div>
                <h3 style="font-size: 18px; font-weight: 700; color: #334155; margin-bottom: 8px;">Awaiting Parameter Criteria</h3>
                <p style="color: #64748b; font-size: 13.5px; max-width: 360px; margin: 0 auto; line-height: 1.5;">
                    Please select a **Teacher** and configure filters above, then click <strong>View Report</strong> to dynamically load the comprehensive schedule profile.
                </p>
            </div>

            <!-- Interactive High-Fidelity Report Content Grid -->
            <div id="reportOutputGrid" style="display:none; animation: fadeIn 0.4s ease;">
                <!-- Replaced by JavaScript Execution Engine -->
            </div>

        </div>
    </div>

    <!-- System Level Base Architecture Scripts -->
    <script src="Javascript/ClassTTBaseV2.js?v=45" type="text/javascript"></script>
    
    <!-- Core Page Specific Behavioral Controller -->
    <script src="Javascript/TeacherWiseReportController.js?v=45" type="text/javascript"></script>
</asp:Content>
