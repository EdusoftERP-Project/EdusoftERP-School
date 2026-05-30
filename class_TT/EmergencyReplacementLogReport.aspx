<%@ Page Title="Emergency Replacement Log Report" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="EmergencyReplacementLogReport.aspx.cs" Inherits="class_TT_EmergencyReplacementLogReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Premium Visual Identity Assets & Font Foundations -->
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@300;400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
    <link href="Style/ClassTTCommon.css?v=46" rel="stylesheet" type="text/css" />

    <style>
        body { font-family: 'Plus Jakarta Sans', sans-serif !important; background: #f8fafc; }
        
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
        
        .h-filter-item-lg {
            flex: 1.2;
            min-width: 200px;
        }
        
        .h-filter-item-sm {
            flex: 0.8;
            min-width: 120px;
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

        /* Log Report Styles */
        .log-card {
            background: #ffffff;
            border-radius: 14px;
            border: 1px solid #e2e8f0;
            padding: 20px;
            margin-bottom: 16px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.02);
            transition: all 0.2s ease;
            display: flex;
            align-items: center;
            gap: 20px;
        }

        .log-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 10px 20px -5px rgba(0, 0, 0, 0.05);
            border-color: #cbd5e1;
        }

        .log-date-col {
            flex: 0 0 140px;
            text-align: center;
            padding-right: 20px;
            border-right: 1.5px dashed #e2e8f0;
        }
        
        .log-date-col .date-str {
            font-size: 15px;
            font-weight: 800;
            color: #1e293b;
        }
        
        .log-date-col .period-badge {
            background: #eff6ff;
            color: #3b82f6;
            padding: 4px 10px;
            border-radius: 20px;
            font-size: 11.5px;
            font-weight: 700;
            margin-top: 8px;
            display: inline-block;
            border: 1px solid #dbeafe;
        }

        .log-details-col {
            flex: 1;
        }
        
        .log-subject {
            font-size: 16px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 4px;
        }

        .log-class {
            font-size: 13px;
            color: #64748b;
            font-weight: 600;
        }

        .log-teacher-col {
            flex: 1.5;
            display: flex;
            align-items: center;
            gap: 16px;
        }

        .teacher-badge {
            display: flex;
            flex-direction: column;
            gap: 4px;
        }

        .teacher-badge span:first-child {
            font-size: 11px;
            text-transform: uppercase;
            font-weight: 700;
            letter-spacing: 0.5px;
            color: #94a3b8;
        }
        
        .teacher-badge span:last-child {
            font-size: 14px;
            font-weight: 700;
            color: #1e293b;
        }

        .exchange-icon {
            color: #94a3b8;
            font-size: 16px;
        }

        .log-status-col {
            flex: 0 0 120px;
            text-align: right;
        }

        .status-badge {
            padding: 6px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 700;
            display: inline-block;
        }

        .status-Assigned { background: #eff6ff; color: #3b82f6; border: 1px solid #bfdbfe; }
        .status-Pending { background: #fef9c3; color: #ca8a04; border: 1px solid #fef08a; }
        .status-Approved { background: #dcfce7; color: #16a34a; border: 1px solid #bbf7d0; }
        .status-Accepted { background: #dcfce7; color: #16a34a; border: 1px solid #bbf7d0; }
        .status-Rejected { background: #fee2e2; color: #dc2626; border: 1px solid #fecaca; }
        .status-Canceled { background: #f1f5f9; color: #64748b; border: 1px solid #e2e8f0; }

        .log-comments {
            margin-top: 8px;
            font-size: 12.5px;
            color: #64748b;
            background: #f8fafc;
            padding: 8px 12px;
            border-radius: 8px;
            border-left: 3px solid #cbd5e1;
            font-style: italic;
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
                    <input type="radio" name="rpt_module" value="std_wise" onclick="window.open('StdWiseLecturerReport.aspx','_self');" /> Standard-Wise Report
                </label>
                <label class="tt-feature-radio" style="margin-left:15px;">
                    <input type="radio" name="rpt_module" value="subject_wise" onclick="window.open('SubjectWiseReport.aspx','_self');" /> Subject-Wise Report
                </label>
                <label class="tt-feature-radio" style="margin-left:15px;">
                    <input type="radio" name="rpt_module" value="location_wise" onclick="window.open('LocationWiseReport.aspx','_self');" /> Location-Wise Report
                </label>
                <label class="tt-feature-radio" style="margin-left:15px;">
                    <input type="radio" name="rpt_module" value="replacement_log" checked="checked" onclick="window.open('EmergencyReplacementLogReport.aspx','_self');" /> Replacement Log
                </label>
            </div>
        </div>

        <!-- High-Fidelity Page Header -->
        <div class="tt-header">
            <div class="tt-title-group">
                <h1>Emergency Replacement Log Report</h1>
                <p>Track automated JIT assignments, substitutions, and their statuses across all dates.</p>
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
                
                <div class="h-filter-item-lg">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">From Date</label>
                        <div class="form-control-wrapper">
                            <i class="far fa-calendar-check" style="font-size:13px; left:12px; color:#4f46e5;"></i>
                            <input type="date" id="txtFromDate" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; border-radius:10px; font-weight:600;" />
                        </div>
                    </div>
                </div>

                <div class="h-filter-item-lg">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">To Date</label>
                        <div class="form-control-wrapper">
                            <i class="far fa-calendar-alt" style="font-size:13px; left:12px; color:#0ea5e9;"></i>
                            <input type="date" id="txtToDate" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; border-radius:10px; font-weight:600;" />
                        </div>
                    </div>
                </div>

                <div class="h-filter-item-lg">
                    <div class="form-group">
                        <label style="font-size:11px; margin-bottom:5px;">Status Filter</label>
                        <div class="form-control-wrapper">
                            <i class="fas fa-filter" style="font-size:13px; left:12px;"></i>
                            <select id="ddlStatus" class="form-control" style="height:42px; padding-left:38px; font-size:13.5px; font-weight:600; border-radius:10px;">
                                <option value="All">-- All Statuses --</option>
                                <option value="Assigned">Assigned (JIT)</option>
                                <option value="Pending">Pending</option>
                                <option value="Accepted">Accepted</option>
                                <option value="Approved">Approved</option>
                                <option value="Rejected">Rejected</option>
                                <option value="Canceled">Canceled</option>
                            </select>
                        </div>
                    </div>
                </div>

                <div class="h-filter-item-sm" style="min-width: 120px;">
                    <button type="button" id="btnSubmitFilter" class="btn-tt" style="height:42px; border-radius:10px; justify-content:center; background:linear-gradient(135deg, #4f46e5, #6366f1); font-weight:800; font-size:13px; box-shadow:0 4px 12px rgba(79, 70, 229, 0.2);">
                        <i class="fas fa-play"></i> View Logs
                    </button>
                </div>

            </div>

            <!-- Real-Time Hydration Loader State Container -->
            <div id="reportLoader" style="display:none; padding: 100px 0; text-align: center;">
                <div class="tt-spinner" style="width: 50px; height: 50px; margin: 0 auto 20px auto; border-color: rgba(79, 70, 229, 0.1); border-top-color: #4f46e5;"></div>
                <h4 style="color: #1e293b; font-weight: 700; margin-bottom: 6px; font-size:16px;">Extracting Log Analytics...</h4>
                <p style="color: #64748b; font-size: 13px;">Analyzing automated algorithms and overrides</p>
            </div>

            <!-- Visual Zero-State Empty Indicator Container -->
            <div id="emptyStateContainer" style="padding: 60px 0; text-align: center;">
                <div style="width: 90px; height: 90px; background: #f1f5f9; border-radius: 50%; display: flex; align-items: center; justify-content: center; margin: 0 auto 20px auto;">
                    <i class="fas fa-clipboard-list" style="font-size: 34px; color: #94a3b8;"></i>
                </div>
                <h3 style="font-size: 18px; font-weight: 700; color: #334155; margin-bottom: 8px;">Awaiting Query Parameters</h3>
                <p style="color: #64748b; font-size: 13.5px; max-width: 360px; margin: 0 auto; line-height: 1.5;">
                    Please select a date range and configure filters above, then click <strong>View Logs</strong> to instantly visualize the substitution log history.
                </p>
            </div>

            <!-- Interactive High-Fidelity Report Content Grid -->
            <div id="reportOutputGrid" style="display:none; animation: fadeIn 0.4s ease;">
                <!-- Replaced by JavaScript Execution Engine -->
            </div>

        </div>
    </div>

    <!-- System Level Base Architecture Scripts -->
    <script src="Javascript/ClassTTBaseV2.js?v=46" type="text/javascript"></script>
    
    <!-- Core Page Specific Behavioral Controller -->
    <script src="Javascript/EmergencyReplacementLogReportController.js?v=46" type="text/javascript"></script>
</asp:Content>
