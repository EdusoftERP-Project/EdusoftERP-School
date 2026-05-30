/**
 * StdWiseReportController.js
 * Orchestrates filtering and high-fidelity visualization for Standard-Wise Day/Monthly timetables.
 */
class StdWiseReportController {
    constructor() {
        this.svc = new ClassTTBase();
        this.page = "StdWiseLecturerReport.aspx";
        
        // Cache DOM Elements
        this.modeDay = document.getElementById('modeDay');
        this.modeMonthly = document.getElementById('modeMonthly');
        this.dayFilters = document.getElementById('dayFiltersContainer');
        this.monthFilters = document.getElementById('monthFiltersContainer');
        
        this.ddlBatch = document.getElementById('ddlbatch');
        this.ddlClass = document.getElementById('ddlclass');
        this.ddlDivision = document.getElementById('ddldivision');
        this.txtDay = document.getElementById('txtDay');
        this.txtMonth = document.getElementById('txtMonth');
        this.btnGenerate = document.getElementById('btnGenerate');
        
        this.emptyState = document.getElementById('emptyState');
        this.loader = document.getElementById('reportLoader');
        this.reportContent = document.getElementById('reportContent');

        this.init();
    }

    init() {
        // Default value: Today's Date
        const today = new Date();
        this.txtDay.value = this.formatDateISO(today);

        // Default Value: Current Month
        const currentMonthISO = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}`;
        this.txtMonth.value = currentMonthISO;

        // Bind Action Triggers
        this.modeDay.addEventListener('change', () => this.toggleMode());
        this.modeMonthly.addEventListener('change', () => this.toggleMode());
        this.ddlBatch.addEventListener('change', () => this.onBatchChange());
        this.ddlClass.addEventListener('change', () => this.onClassChange());
        this.btnGenerate.addEventListener('click', () => this.generateReport());

        // Fetch Starting Core Metrics
        this.loadBatches();
    }

    toggleMode() {
        if (this.modeDay.checked) {
            this.dayFilters.style.display = 'block';
            this.monthFilters.style.display = 'none';
        } else {
            this.dayFilters.style.display = 'none';
            this.monthFilters.style.display = 'block';
        }
    }

    formatDateISO(date) {
        const y = date.getFullYear();
        const m = String(date.getMonth() + 1).padStart(2, '0');
        const d = String(date.getDate()).padStart(2, '0');
        return `${y}-${m}-${d}`;
    }

    async loadBatches() {
        try {
            const res = await this.svc.post("GetBatchCodes", {}, this.page);
            if (res && res.Success) {
                this.ddlBatch.innerHTML = '<option value="">-- Select Batch --</option>';
                (res.Data || []).forEach(b => {
                    const opt = document.createElement('option');
                    opt.value = b; opt.innerText = b;
                    this.ddlBatch.appendChild(opt);
                });
            }
        } catch (err) {
            this.svc.showToast("Error loading batches", "error");
        }
    }

    async onBatchChange() {
        const batch = this.ddlBatch.value;
        this.ddlClass.innerHTML = '<option value="">-- Select Class --</option>';
        this.ddlClass.disabled = true;
        this.ddlDivision.innerHTML = '<option value="">-- Select Div --</option>';
        this.ddlDivision.disabled = true;

        if (!batch) return;

        try {
            const res = await this.svc.post("GetClassNames", { batchCode: batch }, this.page);
            if (res && res.Success) {
                this.ddlClass.disabled = false;
                this.ddlClass.innerHTML = '<option value="">-- Select Class --</option>';
                (res.Data || []).forEach(c => {
                    const opt = document.createElement('option');
                    opt.value = c; opt.innerText = c;
                    this.ddlClass.appendChild(opt);
                });
            }
        } catch (err) {
            this.svc.showToast("Error fetching standard lists", "error");
        }
    }

    async onClassChange() {
        const batch = this.ddlBatch.value;
        const cls = this.ddlClass.value;
        this.ddlDivision.innerHTML = '<option value="">-- Select Div --</option>';
        this.ddlDivision.disabled = true;

        if (!batch || !cls) return;

        try {
            const res = await this.svc.post("GetDivisions", { batchCode: batch, className: cls }, this.page);
            if (res && res.Success) {
                this.ddlDivision.disabled = false;
                this.ddlDivision.innerHTML = '<option value="">-- Select Div --</option>';
                (res.Data || []).forEach(d => {
                    const opt = document.createElement('option');
                    opt.value = d; opt.innerText = d;
                    this.ddlDivision.appendChild(opt);
                });
            }
        } catch (err) {
            this.svc.showToast("Error fetching divisions", "error");
        }
    }

    async generateReport() {
        const batch = this.ddlBatch.value;
        const cls = this.ddlClass.value;
        const div = this.ddlDivision.value;

        if (!batch || !cls || !div) {
            this.svc.showToast("Please select Batch, Standard, and Division.", "error");
            return;
        }

        const isDayMode = this.modeDay.checked;
        let dFrom = null, dTo = null;

        if (isDayMode) {
            const dayVal = this.txtDay.value;
            if (!dayVal) {
                this.svc.showToast("Please select a Date.", "error");
                return;
            }
            // Set bounds to the exact same day for a singular Day-Wise breakdown
            dFrom = new Date(dayVal);
            dTo = new Date(dayVal);
        } else {
            const val = this.txtMonth.value;
            if (!val) {
                this.svc.showToast("Please select Month and Year.", "error");
                return;
            }
            const parts = val.split('-');
            const y = parseInt(parts[0]);
            const m = parseInt(parts[1]) - 1; // JS Month is 0-indexed
            
            dFrom = new Date(y, m, 1);
            dTo = new Date(y, m + 1, 0); // Final day of selected month
        }

        // Activating Loader Sequence
        this.emptyState.style.display = 'none';
        this.reportContent.style.display = 'none';
        this.loader.style.display = 'block';

        try {
            const res = await this.svc.post("GetTimetableConfigPackage", { batch, cls, div }, this.page);
            if (res && res.Success) {
                const config = res.Data;
                
                // Ensure placements exist
                if (!config.ExistingPlacements || config.ExistingPlacements.length === 0) {
                    this.showNoDataFound();
                    return;
                }

                // Leverage list framework for both single date and multi-date scenarios
                this.renderListingReport(batch, cls, div, config, dFrom, dTo, isDayMode);
            } else {
                this.showNoDataFound(res.Message || "Timetable profile was not loaded correctly.");
            }
        } catch (err) {
            console.error(err);
            this.showNoDataFound("A system interruption occurred while loading data grids.");
        } finally {
            this.loader.style.display = 'none';
        }
    }

    showNoDataFound(msg) {
        this.loader.style.display = 'none';
        this.reportContent.style.display = 'none';
        this.emptyState.style.display = 'block';
        this.emptyState.innerHTML = `
            <div style="text-align: center; padding: 80px 0;">
                <div style="width: 90px; height: 90px; background: #fff1f2; border-radius: 50%; display: flex; align-items: center; justify-content: center; margin: 0 auto 20px auto; border: 2px solid #fecaca;">
                    <i class="fas fa-exclamation-triangle" style="font-size: 36px; color: #f43f5e;"></i>
                </div>
                <h3 style="font-size: 19px; font-weight: 800; color: #1e293b; margin-bottom: 8px;">No Timetable Data Found</h3>
                <p style="color: #64748b; font-size: 13.5px; max-width: 400px; margin: 0 auto; line-height: 1.5;">
                    ${msg || 'The configuration matrix for the selected class selection could not be matched to any active schedules.'}
                </p>
            </div>
        `;
    }

    renderListingReport(batch, cls, div, config, fromDate, toDate, isSingleDayMode) {
        const placements = config.ExistingPlacements || [];
        const recessCfgs = config.RecessConfigs || [];
        const resourceMappings = config.ResourceMappings || [];
        
        const dayLabels = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

        // Configure Labeling and header dynamics based on chosen execution mode
        let mainTitle = "Monthly Lecture Schedule";
        let subTitleHtml = "";

        if (isSingleDayMode) {
            mainTitle = "Daily Lecture Schedule";
            const dateLabelStr = fromDate.toLocaleDateString('en-GB', {day:'2-digit', month:'short', year:'numeric'});
            subTitleHtml = `<i class="far fa-calendar-alt"></i> Selected Date: <strong>${dateLabelStr}</strong>`;
        } else {
            mainTitle = "Monthly Lecture Schedule";
            const monthLabelStr = fromDate.toLocaleDateString('en-US', { month: 'long', year: 'numeric' });
            subTitleHtml = `<i class="far fa-calendar-check"></i> Academic Month: <strong>${monthLabelStr}</strong>`;
        }

        let listHtml = `
            <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom: 25px; border-bottom: 1.5px dashed #e2e8f0; padding-bottom: 20px;">
                <div>
                    <h3 style="font-size:18px; font-weight:800; color:#1e293b; margin:0 0 4px 0;">${mainTitle}</h3>
                    <p style="margin:0; font-size:13px; color:#64748b; font-weight:600;">
                        ${subTitleHtml} &nbsp;&bull;&nbsp; Class: ${cls} (${div})
                    </p>
                </div>
                <button id="btnListPrint" class="btn-tt" style="background:#4f46e5; color:white; border-radius:6px; padding:8px 14px; font-size:12px; border:none; cursor:pointer; font-weight:700; flex:none !important; width:auto !important;"><i class="fas fa-print"></i> Print Report</button>
            </div>
            <div class="date-blocks-scroller">
        `;

        // Iterate dates boundary loop
        let currentDate = new Date(fromDate);
        let renderedBlocks = 0;

        while (currentDate <= toDate) {
            const jsDayId = currentDate.getDay(); // Sun=0, Mon=1...
            const dbDayId = jsDayId === 0 ? 7 : jsDayId; // Sun=7...
            
            const currentDayName = dayLabels[jsDayId];
            const formattedDateStr = currentDate.toLocaleDateString('en-GB', {
                weekday: 'long', year: 'numeric', month: 'long', day: 'numeric'
            });

            // Placements bound directly to evaluated weekday ID
            const dayPlacements = placements.filter(x => x.DayId == dbDayId).sort((a, b) => a.PeriodNo - b.PeriodNo);
            const dayRecesses = recessCfgs.filter(r => r.DayId == dbDayId);
            
            if (dayPlacements.length > 0) {
                renderedBlocks++;
                const maxPeriod = Math.max(...dayPlacements.map(x => x.PeriodNo), ...dayRecesses.map(x => x.PeriodNo), 0);
                
                let dayInnerList = '';
                for (let p = 1; p <= maxPeriod; p++) {
                    const lec = dayPlacements.find(x => x.PeriodNo == p);
                    const rec = dayRecesses.find(x => x.PeriodNo == p);

                    if (lec) {
                        const map = resourceMappings.find(x => x.SubjectId == lec.SubjectId);
                        const room = lec.ResourceName || (map ? map.ResourceName : "") || "N/A";
                        
                        let displayTeacher = lec.TeacherName || 'Not Assigned';
                        let subBadge = '';
                        
                        const y = currentDate.getFullYear();
                        const m = String(currentDate.getMonth() + 1).padStart(2, '0');
                        const d = String(currentDate.getDate()).padStart(2, '0');
                        const currentDateIso = `${y}-${m}-${d}`;
                        const dayReplacements = (config.Replacements || []).filter(r => r.AbsentDate && r.AbsentDate.startsWith(currentDateIso) && r.DayId == dbDayId);
                        
                        const sub = dayReplacements.find(r => r.PeriodNo == lec.PeriodNo && r.OriginalSubjectId == lec.SubjectId);
                        if (sub) {
                            if (sub.Status === 'Accepted' || sub.Status === 'Approved' || sub.Status === 'Assigned') {
                                displayTeacher = sub.AcceptedTeacherName || sub.SuggestedTeacherName || 'Substitute';
                                subBadge = `<span style="font-size: 10px; background: #fef3c7; color: #d97706; padding: 2px 6px; border-radius: 4px; margin-left: 6px; font-weight: 700; border: 1px solid #fde68a;">SUBSTITUTE</span>
                                            <div style="font-size: 11px; color: #94a3b8; margin-top: 2px;"><i class="fas fa-user-slash"></i> Original: ${lec.TeacherName} (Absent)</div>`;
                            } else {
                                subBadge = `<div style="font-size: 11px; color: #ef4444; margin-top: 2px; font-weight: 600;"><i class="fas fa-exclamation-circle"></i> Teacher Absent (Sub Pending)</div>`;
                            }
                        }
                        
                        dayInnerList += `
                            <div class="lecture-row-item">
                                <div class="lect-time">
                                    <span class="lect-period-badge">Period ${lec.PeriodNo}</span>
                                    <div>${lec.LectureTime || '--:--'}</div>
                                </div>
                                <div class="lect-subject">${lec.SubjectName}</div>
                                <div class="lect-teacher">
                                    <i class="far fa-user-circle" style="color:#6366f1;"></i> <strong>${displayTeacher}</strong>
                                    ${subBadge}
                                </div>
                                <div class="lect-room"><i class="fas fa-map-marker-alt"></i> ${room}</div>
                            </div>
                        `;
                    }

                    if (rec) {
                        const hasLectureAfter = dayPlacements.some(x => x.PeriodNo > p);
                        if (hasLectureAfter) {
                            dayInnerList += `
                                <div class="recess-row-item">
                                    <div class="recess-label-box">
                                        <i class="fas fa-utensils"></i> RECESS
                                    </div>
                                    <div class="recess-time-box">
                                        ${rec.RecessTime ? `Duration: <strong>${rec.RecessTime}</strong>` : 'Break Period'}
                                    </div>
                                </div>
                            `;
                        }
                    }
                }

                listHtml += `
                    <div class="date-report-day-block">
                        <div class="date-report-day-header">
                            <div class="date-report-day-title">
                                <i class="far fa-calendar-check" style="color:#4f46e5;"></i> ${formattedDateStr}
                            </div>
                            <span class="date-report-day-badge">${currentDayName}</span>
                        </div>
                        <div class="lectures-list-wrapper">
                            ${dayInnerList}
                        </div>
                    </div>
                `;
            } else {
                // Output descriptive placeholders for empty institutional operational days
                if (dbDayId === 7) {
                    listHtml += `
                        <div class="date-report-day-block" style="border-style: dashed; background:#fafafa; opacity:0.8;">
                            <div class="date-report-day-header" style="background:#f8fafc;">
                                <div class="date-report-day-title" style="color:#94a3b8;">
                                    <i class="fas fa-bed"></i> ${formattedDateStr}
                                </div>
                                <span class="date-report-day-badge" style="background:#f1f5f9; color:#94a3b8;">Weekend</span>
                            </div>
                            <div style="padding: 15px 24px; font-size: 13px; color: #94a3b8; font-style: italic;">No institutional lectures configured for Sunday.</div>
                        </div>
                    `;
                }
            }

            // Step incremental bounds
            currentDate.setDate(currentDate.getDate() + 1);
        }

        listHtml += `</div>`;

        if (renderedBlocks === 0) {
            this.showNoDataFound("No active lecture placements exist in the master dataset for the selected timeframe.");
            return;
        }

        this.reportContent.innerHTML = listHtml;
        this.reportContent.style.display = 'block';

        // Bind Physicall Integrated Print Viewer
        document.getElementById('btnListPrint').onclick = () => {
            const printWin = window.open('', '_blank');
            printWin.document.write(`
                <html>
                <head>
                    <title>${cls} - Division ${div} ${mainTitle}</title>
                    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet" />
                    <style>
                        body { font-family: 'Segoe UI', system-ui, sans-serif; padding: 30px; color: #334155; }
                        .date-report-day-block { margin-bottom: 30px; border: 1px solid #e2e8f0; border-radius: 8px; overflow: hidden; page-break-inside: avoid; }
                        .date-report-day-header { padding: 12px 20px; background: #f8fafc; border-bottom: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items:center; font-weight: bold; }
                        .lecture-row-item { display: grid; grid-template-columns: 150px 2fr 1.5fr 1fr; padding: 12px 20px; border-bottom: 1px solid #f1f5f9; font-size:13px; }
                        .recess-row-item { background:#fffbeb; display: grid; grid-template-columns: 150px 1fr; padding: 10px 20px; border-bottom: 1px solid #fde68a; font-size: 13px; color:#b45309; font-weight: bold; }
                        .lect-period-badge { font-size: 10px; font-weight:bold; background:#eff6ff; padding: 2px 6px; border-radius:4px; border: 1px solid #bfdbfe; color:#2563eb; }
                        h1, h2 { text-align: center; color: #1e3a8a; margin-bottom:5px; }
                        h3 { text-align: center; color:#64748b; margin-top:0; margin-bottom:30px; }
                    </style>
                </head>
                <body>
                    <h2>${config.SchoolName || 'Academic Institution'}</h2>
                    <h1>${mainTitle}</h1>
                    <h3>Class: ${cls} (Div: ${div}) &nbsp;&bull;&nbsp; Batch: ${batch}</h3>
                    ${document.querySelector('.date-blocks-scroller').outerHTML}
                    <script>window.onload = function() { window.print(); };</script>
                </body>
                </html>
            `);
            printWin.document.close();
        };
    }
}

// Mount implementation globally on document mount cycle
document.addEventListener("DOMContentLoaded", () => {
    window.stdReportCtrl = new StdWiseReportController();
});
