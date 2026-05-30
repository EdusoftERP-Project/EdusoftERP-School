class TimeTableBuilder {
    constructor(options = {}) {
        this.containerId = options.containerId || 'ttListContainer';
        this.service = options.service;
        this.data = options.data || null; // Contains batch, className, division, config
        this.currentGridData = [];
        
        // Injected configuration workflow components
        this.divSubModal = options.divSubModal || null;
        this.divTeacherModal = options.divTeacherModal || null;
        this.periodConfigModal = options.periodConfigModal || null;
        this.subjectLimitModal = options.subjectLimitModal || null;
        
        this.init();
    }

    init() {
        debugger;
        this.currentGridData = this.data.config.ExistingPlacements || [];
        this.render();
    }

    render() {
        const container = document.getElementById(this.containerId);
        if (!container) return;

        const layout = this.data.config.Layout || [];
        const requirements = this.data.config.Requirements || [];

        const hasSubjectsAssigned = requirements.length > 0;
        const hasTeachersAssigned = hasSubjectsAssigned && requirements.some(r => r.TeacherId > 0 && r.TeacherName && r.TeacherName.toLowerCase() !== 'n/a');
        const hasLayoutConfigured = layout.length > 0;
        const hasLimitsConfigured = hasSubjectsAssigned && requirements.every(r => r.TotalLecturesRequired > 0);

        const isAllVerified = hasSubjectsAssigned && hasTeachersAssigned && hasLayoutConfigured && hasLimitsConfigured;

        if (!isAllVerified) {
            container.innerHTML = `
                <style>
                    .wizard-container {
                        max-width: 600px;
                        margin: 40px auto;
                        background: #ffffff;
                        border-radius: 20px;
                        box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.05), 0 10px 10px -5px rgba(0, 0, 0, 0.01);
                        border: 1px solid #e2e8f0;
                        overflow: hidden;
                        animation: slideDown 0.4s cubic-bezier(0.4, 0, 0.2, 1);
                    }
                    .wizard-header {
                        padding: 30px 30px 20px;
                        text-align: center;
                        background: linear-gradient(to bottom, #faf5ff, #ffffff);
                        border-bottom: 1px solid #f1f5f9;
                    }
                    .wizard-body {
                        padding: 24px 30px 30px;
                        display: flex;
                        flex-direction: column;
                        gap: 16px;
                    }
                    .wizard-step {
                        display: flex;
                        align-items: center;
                        gap: 18px;
                        padding: 20px;
                        border-radius: 14px;
                        border: 1px solid #e2e8f0;
                        background: #f8fafc;
                        transition: all 0.25s ease;
                    }
                    .wizard-step.done {
                        background: #f0fdf4;
                        border-color: #bbf7d0;
                    }
                    .wizard-step.pending {
                        background: #ffffff;
                        border-color: #e2e8f0;
                        box-shadow: 0 1px 3px rgba(0,0,0,0.02);
                    }
                    .wizard-step.disabled {
                        opacity: 0.55;
                        background: #f8fafc;
                    }
                    .step-icon-circle {
                        width: 36px;
                        height: 36px;
                        border-radius: 50%;
                        display: flex;
                        align-items: center;
                        justify-content: center;
                        font-size: 18px;
                    }
                    .wizard-step.done .step-icon-circle {
                        background: #dcfce7;
                        color: #16a34a;
                    }
                    .wizard-step.pending .step-icon-circle {
                        background: #eef2ff;
                        color: #4f46e5;
                    }
                    .wizard-step.disabled .step-icon-circle {
                        background: #f1f5f9;
                        color: #94a3b8;
                    }
                    .step-content { flex-grow: 1; }
                    .step-title {
                        margin: 0;
                        font-size: 15px;
                        font-weight: 700;
                        color: #1e293b;
                    }
                    .wizard-step.done .step-title { color: #14532d; }
                    .step-desc {
                        margin: 2px 0 0 0;
                        font-size: 12.5px;
                        color: #64748b;
                    }
                    .wizard-step.done .step-desc { color: #15803d; }
                    .btn-step-action {
                        padding: 8px 16px;
                        font-size: 13px;
                        font-weight: 700;
                        border-radius: 8px;
                        border: none;
                        cursor: pointer;
                        text-decoration: none;
                        display: inline-flex;
                        align-items: center;
                        gap: 6px;
                        transition: transform 0.15s ease;
                    }
                    .btn-step-action:hover { transform: translateY(-1px); }
                    .btn-step-primary {
                        background: #4f46e5;
                        color: #ffffff;
                        box-shadow: 0 4px 6px -1px rgba(79, 70, 229, 0.2);
                    }
                    .btn-step-primary:hover { background: #4338ca; color: #fff; }
                    .badge-done {
                        background: #dcfce7;
                        color: #15803d;
                        padding: 6px 14px;
                        border-radius: 20px;
                        font-size: 12px;
                        font-weight: 750;
                        display: flex;
                        align-items: center;
                        gap: 5px;
                        border: 1px solid #bbf7d0;
                    }
                </style>
                <div class="wizard-container">
                    <div class="wizard-header">
                        <div style="background: #f3e8ff; width: 56px; height: 56px; border-radius: 16px; display:flex; align-items:center; justify-content:center; margin: 0 auto 15px; color:#7c3aed;">
                            <i class="fas fa-tasks-alt" style="font-size: 24px;"><i class="fas fa-clipboard-list"></i></i>
                        </div>
                        <h2 style="font-size: 20px; font-weight: 800; color:#0f172a; margin:0;">Logical Setup Flow Check</h2>
                        <p style="font-size: 13.5px; color:#64748b; margin:6px 0 0 0;">Verify configuration checklist for <strong>${this.data.className} - ${this.data.division}</strong></p>
                    </div>
                    <div class="wizard-body">
                        <!-- Step 1: Division Subject Assignment -->
                        <div class="wizard-step ${hasSubjectsAssigned ? 'done' : 'pending'}">
                            <div class="step-icon-circle">
                                <i class="fas ${hasSubjectsAssigned ? 'fa-check-circle' : 'fa-layer-group'}"></i>
                            </div>
                            <div class="step-content">
                                <h4 class="step-title">1. Division Subject Assignment</h4>
                                <p class="step-desc">Assign required subjects to this specific division.</p>
                            </div>
                            <div class="step-action">
                                ${hasSubjectsAssigned 
                                    ? '<div class="badge-done"><i class="fas fa-check"></i> Verified</div>' 
                                    : '<button type="button" id="jsBtnOpenDivSub" class="btn-step-action btn-step-primary"><i class="fas fa-plus"></i> Assign Now</button>'}
                            </div>
                        </div>

                        <!-- Step 2: Division Teacher Assignment -->
                        <div class="wizard-step ${!hasSubjectsAssigned ? 'disabled' : (hasTeachersAssigned ? 'done' : 'pending')}">
                            <div class="step-icon-circle">
                                <i class="fas ${hasTeachersAssigned ? 'fa-check-circle' : 'fa-user-tie'}"></i>
                            </div>
                            <div class="step-content">
                                <h4 class="step-title">2. Division Teacher Assignment</h4>
                                <p class="step-desc">Map qualified teachers to assigned division subjects.</p>
                            </div>
                            <div class="step-action">
                                ${!hasSubjectsAssigned 
                                    ? '<div style="font-size:12px; color:#94a3b8; font-weight:600;">Blocked</div>'
                                    : (hasTeachersAssigned 
                                        ? '<div class="badge-done"><i class="fas fa-check"></i> Verified</div>' 
                                        : '<button type="button" id="jsBtnOpenDivTeacher" class="btn-step-action btn-step-primary"><i class="fas fa-user-check"></i> Map Teachers</button>')}
                            </div>
                        </div>

                        <!-- Step 3: Period Layout Setup -->
                        <div class="wizard-step ${(!hasSubjectsAssigned || !hasTeachersAssigned) ? 'disabled' : (hasLayoutConfigured ? 'done' : 'pending')}">
                            <div class="step-icon-circle">
                                <i class="fas ${hasLayoutConfigured ? 'fa-check-circle' : 'fa-clock'}"></i>
                            </div>
                            <div class="step-content">
                                <h4 class="step-title">3. Day-Wise Period Setup</h4>
                                <p class="step-desc">Setup lecture counts and school start times.</p>
                            </div>
                            <div class="step-action">
                                ${(!hasSubjectsAssigned || !hasTeachersAssigned)
                                    ? '<div style="font-size:12px; color:#94a3b8; font-weight:600;">Blocked</div>'
                                    : (hasLayoutConfigured 
                                        ? '<div class="badge-done"><i class="fas fa-check"></i> Verified</div>' 
                                        : '<button type="button" id="jsBtnAutoInitPeriods" class="btn-step-action btn-step-primary"><i class="fas fa-magic"></i> Setup Layout</button>')}
                            </div>
                        </div>

                        <!-- Step 4: Subject Weekly Limits -->
                        <div class="wizard-step ${(!hasSubjectsAssigned || !hasTeachersAssigned || !hasLayoutConfigured) ? 'disabled' : (hasLimitsConfigured ? 'done' : 'pending')}">
                            <div class="step-icon-circle">
                                <i class="fas ${hasLimitsConfigured ? 'fa-check-circle' : 'fa-list-ol'}"></i>
                            </div>
                            <div class="step-content">
                                <h4 class="step-title">4. Subject Weekly Lecture Limits</h4>
                                <p class="step-desc">Set exact weekly teaching limits per subject.</p>
                            </div>
                            <div class="step-action">
                                ${(!hasSubjectsAssigned || !hasTeachersAssigned || !hasLayoutConfigured)
                                    ? '<div style="font-size:12px; color:#94a3b8; font-weight:600;">Blocked</div>'
                                    : (hasLimitsConfigured 
                                        ? '<div class="badge-done"><i class="fas fa-check"></i> Verified</div>' 
                                        : '<button type="button" id="jsBtnOpenWeeklyLimits" class="btn-step-action btn-step-primary"><i class="fas fa-edit"></i> Set Limits</button>')}
                            </div>
                        </div>

                        <div style="display:flex; justify-content:center; margin-top: 12px;">
                            <button type="button" onclick="window.location.reload();" class="btn-tt btn-tt-secondary" style="margin:0;"><i class="fas fa-arrow-left"></i> Back to Dashboard</button>
                        </div>
                    </div>
                </div>
            `;

            const btnOpenDivSub = document.getElementById('jsBtnOpenDivSub');
            if (btnOpenDivSub && this.divSubModal) {
                btnOpenDivSub.onclick = () => {
                    this.divSubModal.edit({
                        BatchCode: this.data.batch,
                        ClassName: this.data.className,
                        Division: this.data.division
                    });
                };
            }

            const btnOpenDivTeacher = document.getElementById('jsBtnOpenDivTeacher');
            if (btnOpenDivTeacher && this.divTeacherModal) {
                btnOpenDivTeacher.onclick = () => {
                    this.divTeacherModal.edit(this.data.batch, this.data.className, this.data.division);
                };
            }

            const btnSetupLayout = document.getElementById('jsBtnAutoInitPeriods');
            if (btnSetupLayout && this.periodConfigModal) {
                btnSetupLayout.onclick = () => {
                    this.periodConfigModal.edit({
                        BatchCode: this.data.batch,
                        ClassName: this.data.className,
                        Division: this.data.division
                    });
                };
            }

            const btnOpenWeeklyLimits = document.getElementById('jsBtnOpenWeeklyLimits');
            if (btnOpenWeeklyLimits && this.subjectLimitModal) {
                btnOpenWeeklyLimits.onclick = () => {
                    this.subjectLimitModal.edit({
                        BatchCode: this.data.batch,
                        ClassName: this.data.className,
                        Division: this.data.division
                    });
                };
            }
            return;
        }

        // Find max periods across all days to determine column headers
        const maxPeriods = Math.max(...layout.map(l => l.PeriodCount));
        debugger;
        const dayLabels = ["", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

        let html = `
            <style>
                .js-tt-cell .tt-cell-editable:hover {
                    transform: translateY(-2px);
                    box-shadow: 0 4px 12px rgba(79, 70, 229, 0.15);
                    border-color: #4f46e5 !important;
                    cursor: pointer;
                }
                .js-tt-cell:hover div {
                    border-color: #a5b4fc !important;
                }
                .tt-tooltip {
                    position: relative !important;
                }
                .tt-tooltip::after {
                    content: attr(data-tip);
                    position: absolute;
                    bottom: 130%;
                    left: 50%;
                    transform: translateX(-50%) translateY(8px);
                    background: #0f172a;
                    color: #ffffff;
                    font-size: 10.5px;
                    font-weight: 600;
                    padding: 6px 10px;
                    border-radius: 6px;
                    white-space: nowrap;
                    box-shadow: 0 10px 15px -3px rgba(0,0,0,0.15), 0 4px 6px -2px rgba(0,0,0,0.1);
                    opacity: 0;
                    visibility: hidden;
                    transition: all 0.08s cubic-bezier(0.4, 0, 0.2, 1);
                    z-index: 99999 !important;
                    pointer-events: none;
                }
                .tt-tooltip::before {
                    content: '';
                    position: absolute;
                    bottom: 115%;
                    left: 50%;
                    transform: translateX(-50%) translateY(8px);
                    border: 5px solid transparent;
                    border-top-color: #0f172a;
                    opacity: 0;
                    visibility: hidden;
                    transition: all 0.08s cubic-bezier(0.4, 0, 0.2, 1);
                    z-index: 99999 !important;
                    pointer-events: none;
                }
                .tt-tooltip:hover::after, .tt-tooltip:hover::before {
                    opacity: 1;
                    visibility: visible;
                    transform: translateX(-50%) translateY(0);
                }
            </style>
            <div class="tt-builder-view" style="animation: fadeIn 0.4s ease-out;">
                <div class="tt-header-row" style="display:flex; justify-content:space-between; align-items:center; margin-bottom:20px;">
                    <div>
                        <h2 style="margin:0; font-weight:700; color:#1e293b; display:flex; align-items:center; gap:10px;">
                            <i class="fas fa-calendar-alt" style="color:#4f46e5;"></i>
                            ${this.data.className} - ${this.data.division} Weekly Timetable
                        </h2>
                        <p style="margin:5px 0 0 0; color:#64748b; font-size:14px;">Batch: ${this.data.batch} | Status: Workspace Active</p>
                        <small style="color:#6366f1; font-weight:600; margin-top:4px; display:block;"><i class="fas fa-info-circle"></i> Tip: Click any cell below to manually Edit or Add a subject.</small>
                    </div>
                    <div style="display:flex; gap:10px;">
                        <button type="button" id="jsTtBackBtn" class="btn-tt btn-tt-secondary"><i class="fas fa-arrow-left"></i> Back</button>
                        <button type="button" id="jsTtGenerateBtn" class="btn-tt btn-tt-success" style="background:#059669;"><i class="fas fa-wand-magic-sparkles"></i> Auto Generate</button>
                        <button type="button" id="jsTtSaveBtn" class="btn-tt btn-tt-primary"><i class="fas fa-save"></i> Commit & Save</button>
                    </div>
                </div>

                <div class="tt-grid-canvas" style="background:#fff; border-radius:12px; border:1px solid #e2e8f0; overflow-x:auto; box-shadow:0 4px 6px -1px rgba(0,0,0,0.05);">
                    <table class="tt-table-grid" style="width:100%; border-collapse:collapse; text-align:center;">
                        <thead style="background:#f8fafc; border-bottom:2px solid #e2e8f0;">
                            <tr>
                                <th style="padding:15px; font-weight:600; color:#475569; width:120px; text-align:center;">DAY</th>
                                ${Array.from({length: maxPeriods}, (_, i) => `<th style="padding:15px; font-weight:600; color:#475569; text-align:center;">L${i+1}</th>`).join('')}
                            </tr>
                        </thead>
                        <tbody>
        `;

        // Ensure sorting by DayNo
        layout.sort((a, b) => a.DayNo - b.DayNo).forEach(day => {
            debugger;
            html += `<tr style="border-bottom:1px solid #f1f5f9;">
                        <td style="padding:15px; background:#f8fafc; font-weight:700; color:#334155; border-right:1px solid #e2e8f0;">${day.DayName || dayLabels[day.DayNo]}</td>`;
            
            for (let p = 1; p <= maxPeriods; p++) {
                if (p > day.PeriodCount) {
                     html += `<td style="background:#f1f5f9; opacity:0.5;">N/A</td>`;
                     continue;
                }

                const cellData = this.currentGridData.find(x => x.DayId == day.DayNo && x.PeriodNo == p);
                const recessCfgs = this.data.config.RecessConfigs || [];
                let hasRecess = recessCfgs.find(r => r.DayId == day.DayNo && r.PeriodNo == p);
                
                if (hasRecess) {
                    const hasLectureAfter = this.currentGridData.some(x => x.DayId == day.DayNo && x.PeriodNo > p && x.PeriodNo <= day.PeriodCount);
                    if (!hasLectureAfter) {
                        hasRecess = null;
                    }
                }

                let cellInnerHtml = '';
                if (cellData) {
                    const mappings = this.data.config.ResourceMappings || [];
                    const mapping = mappings.find(x => x.SubjectId == cellData.SubjectId);
                    const locName = cellData.ResourceName || (mapping ? mapping.ResourceName : "");
                    
                    const displayLocName = locName.length > 12 ? (locName.substring(0, 10) + '...') : locName;
                    const locHtml = locName 
                        ? `<span class="tt-tooltip" data-tip="${locName}" style="font-size: 9px; color: #0d9488; background: #f0fdfa; border: 1px solid #ccfbf1; border-radius: 4px; padding: 2px 6px; font-weight: 700; display: inline-flex; align-items: center; gap: 4px; align-self: center; margin-top: 1px; cursor:help;"><i class="fas fa-map-marker-alt" style="font-size: 8px;"></i> ${displayLocName}</span>`
                        : '';

                    const rawTName = cellData.TeacherName || 'N/A';
                    const displayTName = rawTName.length > 12 ? (rawTName.substring(0, 10) + '...') : rawTName;

                    const rawSubName = cellData.SubjectName || '';
                    const displaySubName = rawSubName.length > 12 ? (rawSubName.substring(0, 10) + '...') : rawSubName;

                    cellInnerHtml = `
                        <div class="tt-cell-card tt-cell-editable" style="background:linear-gradient(135deg, #eff6ff 0%, #dbeafe 100%); border:1px solid #bfdbfe; border-radius:8px; padding:10px; min-height:80px; display:flex; flex-direction:column; justify-content:center; align-items:center; text-align:center; gap:4px; position:relative; transition: all 0.2s; flex-grow:1;">
                            <strong class="tt-tooltip" data-tip="${rawSubName}" style="color:#1d4ed8; font-size:13px; display:block; width:100%; cursor:help;">${displaySubName}</strong>
                            <span class="tt-tooltip" data-tip="${rawTName}" style="color:#64748b; font-size:11px; font-weight:500; width:100%; cursor:help;">${displayTName}</span>
                            ${locHtml}
                            <span style="font-size:10px; background:#fff; color:#3b82f6; border:1px solid #dbeafe; border-radius:4px; padding:2px 5px; margin-top:4px;">${cellData.LectureTime || '-'}</span>
                        </div>
                    `;
                } else {
                    cellInnerHtml = `
                        <div class="tt-cell-editable" style="border:2px dashed #e2e8f0; border-radius:8px; min-height:80px; display:flex; align-items:center; justify-content:center; color:#94a3b8; font-size:12px; cursor:pointer; transition: all 0.2s; flex-grow:1;">
                            <i class="fas fa-plus" style="margin-right:4px; font-size:10px;"></i> Empty
                        </div>
                    `;
                }

                if (hasRecess) {
                    html += `<td style="padding:10px;" class="js-tt-cell" data-day="${day.DayNo}" data-period="${p}">
                                <div style="display: flex; gap: 10px; align-items: stretch; min-height: 80px; width: 100%;">
                                    ${cellInnerHtml}
                                    <div style="width: 26px; background: #fff5f5; border: 1px solid #fee2e2; color: #dc2626; display: flex; flex-direction: column; align-items: center; justify-content: center; border-radius: 6px; font-weight: 900; padding: 6px 0;">
                                        <i class="fas fa-coffee" style="font-size: 11px; margin-bottom: 5px;"></i>
                                        <div style="display: flex; flex-direction: column; align-items: center; font-size: 9px; line-height: 1.1; text-transform: uppercase; letter-spacing: 0; margin: 2px 0;">
                                            <span>B</span><span>R</span><span>E</span><span>A</span><span>K</span>
                                        </div>
                                        <div style="font-size: 8px; margin-top: 6px; background: #dc2626; color: white; border-radius: 3px; padding: 2px 4px; font-weight: 700; line-height: 1; text-align: center; min-width: 20px;">${hasRecess.RecessMinutes}m</div>
                                    </div>
                                </div>
                             </td>`;
                } else {
                    html += `<td style="padding:10px;" class="js-tt-cell" data-day="${day.DayNo}" data-period="${p}">
                                <div style="display: flex; min-height: 80px; width: 100%;">
                                    ${cellInnerHtml}
                                </div>
                             </td>`;
                }
            }
            html += `</tr>`;
        });

        html += `
                        </tbody>
                    </table>
                </div>
            </div>
        `;

        container.innerHTML = html;
        this.bindEvents();
    }

    bindEvents() {
        document.getElementById('jsTtBackBtn').onclick = () => {
            // Reload standard workflow to original view
            window.location.reload();
        };

        document.getElementById('jsTtGenerateBtn').onclick = () => this.runGenerator();
        document.getElementById('jsTtSaveBtn').onclick = () => this.commitTimetable();

        // Interactive Cell Click wiring for manual edit capabilities
        const cells = document.querySelectorAll('.js-tt-cell');
        cells.forEach(cell => {
            cell.onclick = () => {
                const d = cell.getAttribute('data-day');
                const p = cell.getAttribute('data-period');
                this.openCellEditor(d, p);
            };
        });
    }

    openCellEditor(dayNo, periodNo) {
        const dayLabels = ["", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
        const layout = this.data.config.Layout || [];
        const dayObj = layout.find(x => x.DayNo == dayNo);
        const dayName = dayObj ? (dayObj.DayName || dayLabels[dayNo]) : dayLabels[dayNo];
        
        const cellData = this.currentGridData.find(x => x.DayId == dayNo && x.PeriodNo == periodNo);
        
        const modalId = 'ttCellEditModal';
        let m = document.getElementById(modalId);
        if(m) m.remove();
        
        m = document.createElement('div');
        m.id = modalId;
        m.className = 'tt-modal-overlay show';
        
        // Get class mapped requirements/subjects
        const requirements = this.data.config.Requirements || [];
        let optionsHtml = '<option value="">-- Empty / Clear Slot --</option>';
        requirements.forEach(r => {
            const selected = cellData && cellData.SubjectId == r.SubjectId ? 'selected' : '';
            optionsHtml += `<option value="${r.SubjectId}" ${selected}>${r.SubjectName} (Staff: ${r.TeacherName})</option>`;
        });
        
        m.innerHTML = `
            <div class="tt-modal-container" style="max-width: 400px; animation: slideDown 0.3s cubic-bezier(0.4, 0, 0.2, 1);">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-edit"></i> Edit Slot: ${dayName} - L${periodNo}</h3>
                    <button type="button" class="tt-modal-close" id="jsCloseCellEdit">&times;</button>
                </div>
                <div class="tt-modal-body">
                    <div class="form-group" style="margin:0;">
                        <label class="tt-form-label">SELECT SUBJECT ALLOCATION</label>
                        <div class="form-control-wrapper">
                            <select id="ddlCellSubject" class="form-control" style="font-size:14px;">
                                ${optionsHtml}
                            </select>
                            <i class="fas fa-chalkboard-teacher"></i>
                        </div>
                    </div>
                </div>
                <div class="tt-modal-footer" style="padding-top:15px;">
                    <button type="button" id="jsCancelCellEdit" class="btn-tt btn-tt-secondary" style="margin:0;">Cancel</button>
                    <button type="button" id="jsSaveCellEdit" class="btn-tt btn-tt-primary" style="margin:0;"><i class="fas fa-check"></i> Apply Changes</button>
                </div>
            </div>
        `;
        document.body.appendChild(m);
        
        document.getElementById('jsCloseCellEdit').onclick = () => m.remove();
        document.getElementById('jsCancelCellEdit').onclick = () => m.remove();
        
        document.getElementById('jsSaveCellEdit').onclick = () => {
            const subId = document.getElementById('ddlCellSubject').value;
            
            if (subId) {
                const req = requirements.find(x => x.SubjectId == subId);
                if (req) {
                    // CONFLICT DETECTOR: Scan global allocations for other classes
                    const globalPlacements = this.data.config.GlobalPlacements || [];
                    const conflict = globalPlacements.find(g => g.TeacherId == req.TeacherId && g.DayId == dayNo && g.PeriodNo == periodNo);
                    
                    if (conflict) {
                        const msg = `Teacher <strong>"${req.TeacherName}"</strong> is already allocated to class <strong>"${conflict.ClassName} - ${conflict.Division}"</strong> on this exact slot (${dayName}, L${periodNo}).<br/><br/>Applying this change will <strong>permanently remove</strong> their old assignment in other classes upon saving.`;
                        this.showCustomConfirm({
                            title: "Confirm Teacher Transfer",
                            message: msg,
                            onConfirm: () => {
                                this.applyCellAssignment(dayNo, periodNo, req, dayName);
                                m.remove();
                            }
                        });
                        return; // Execution handled by modal callback
                    }

                    // No conflict, apply directly
                    this.applyCellAssignment(dayNo, periodNo, req, dayName);
                }
            } else {
                // Clearing the slot
                this.applyCellAssignment(dayNo, periodNo, null, dayName);
            }
            
            m.remove();
        };
    }

    getPeriodDuration() {
        const withTime = this.currentGridData.find(x => x.LectureTime && x.LectureTime.includes('-'));
        if (withTime) {
            const parts = withTime.LectureTime.split(' - ');
            if (parts.length === 2) {
                const t1 = this.parseTime(parts[0]);
                const t2 = this.parseTime(parts[1]);
                if (t1 && t2) return (t2 - t1) / 60000;
            }
        }
        return 40; // Intelligent default standard for secondary schools
    }

    parseTime(timeStr) {
        const match = timeStr.match(/(\d+):(\d+)\s*(AM|PM)/i);
        if (!match) return null;
        let h = parseInt(match[1]);
        const m = parseInt(match[2]);
        const ampm = match[3].toUpperCase();
        if (ampm === 'PM' && h < 12) h += 12;
        if (ampm === 'AM' && h === 12) h = 0;
        const d = new Date();
        d.setHours(h, m, 0, 0);
        return d.getTime();
    }

    rehydrateLectureTimes() {
        const duration = this.getPeriodDuration();
        const layout = this.data.config.Layout || [];
        
        this.currentGridData.forEach(item => {
            if (item.LectureTime && item.LectureTime.trim() !== "") return;
            
            const dayLayout = layout.find(x => x.DayNo == item.DayId);
            const startTimeStr = dayLayout && dayLayout.SchoolStartTime ? dayLayout.SchoolStartTime : "08:00";
            
            const [sh, sm] = startTimeStr.split(':').map(Number);
            const base = new Date();
            base.setHours(sh || 8, sm || 0, 0, 0);
            
            const recessCfgs = this.data.config.RecessConfigs || [];
            let priorRecessMins = 0;
            recessCfgs.forEach(r => {
                if (r.DayId == item.DayId && r.PeriodNo < item.PeriodNo) {
                    priorRecessMins += (parseInt(r.RecessMinutes, 10) || 0);
                }
            });

            const start = new Date(base.getTime() + (item.PeriodNo - 1) * duration * 60000 + priorRecessMins * 60000);
            const end = new Date(start.getTime() + duration * 60000);
            
            const fmt = (d) => {
                let h = d.getHours();
                const m = String(d.getMinutes()).padStart(2, '0');
                const ampm = h >= 12 ? 'PM' : 'AM';
                h = h % 12;
                h = h ? h : 12;
                return `${String(h).padStart(2, '0')}:${m} ${ampm}`;
            };
            
            item.LectureTime = `${fmt(start)} - ${fmt(end)}`;
        });
    }

    async runGenerator() {
        debugger;
        const btn = document.getElementById('jsTtGenerateBtn');
        const originalText = btn.innerHTML;
        btn.disabled = true;
        btn.innerHTML = `<i class="fas fa-circle-notch fa-spin"></i> Solving Matrix...`;

        try {
            const res = await this.service.autoGenerate(this.data.batch, this.data.className, this.data.division);
            if (res && res.Success) {
                this.service.showToast(res.Message || "Timetable successfully solved!", "success");
                this.currentGridData = res.Data || [];
                this.render(); // Re-render with fresh generator data
            } else {
                this.service.showToast(res.Message || "Generator encountered conflict.", "error");
            }
        } catch(e) {
            console.error(e);
            this.service.showToast(e.message || "Generation engine fault.", "error");
        } finally {
            btn.disabled = false;
            btn.innerHTML = originalText;
        }
    }

    async commitTimetable() {
        if (this.currentGridData.length === 0) {
            this.service.showToast("Grid is empty, nothing to save.", "error");
            return;
        }

        const btn = document.getElementById('jsTtSaveBtn');
        btn.disabled = true;
        btn.innerHTML = `<i class="fas fa-spinner fa-spin"></i> Saving...`;

        try {
            const res = await this.service.saveGenerated(this.currentGridData, this.data.batch, this.data.className, this.data.division);
            if (res && res.Success) {
                this.service.showToast("Timetable successfully saved to database master.", "success");
            } else {
                this.service.showToast(res.Message || "Failed to save.", "error");
            }
        } catch(e) {
            console.error(e);
            this.service.showToast(e.message || "Network fault committing timetable.", "error");
        } finally {
            btn.disabled = false;
            btn.innerHTML = `<i class="fas fa-save"></i> Commit & Save`;
        }
    }

    applyCellAssignment(dayNo, periodNo, req, dayName) {
        this.currentGridData = this.currentGridData.filter(x => !(x.DayId == dayNo && x.PeriodNo == periodNo));
        
        if (req) {
            const mappings = this.data.config.ResourceMappings || [];
            const mapping = mappings.find(x => x.SubjectId == req.SubjectId);
            
            this.currentGridData.push({
                DayId: parseInt(dayNo),
                DayName: dayName,
                PeriodNo: parseInt(periodNo),
                SubjectId: req.SubjectId,
                SubjectName: req.SubjectName,
                TeacherId: req.TeacherId,
                TeacherName: req.TeacherName,
                ResourceId: mapping ? mapping.ResourceId : null,
                ResourceName: mapping ? mapping.ResourceName : "",
                LectureTime: ""
            });
        }

        this.rehydrateLectureTimes();
        this.render();
        this.service.showToast("Slot updated. Click 'Commit & Save' to commit changes to database.", "info");
    }

    showCustomConfirm({ title, message, onConfirm }) {
        const id = 'tt-custom-confirm-modal';
        let m = document.getElementById(id);
        if(m) m.remove();

        m = document.createElement('div');
        m.id = id;
        m.className = 'tt-modal-overlay show';
        m.style.zIndex = '100005';
        
        m.innerHTML = `
            <div class="tt-modal-container" style="max-width: 420px; padding: 28px; text-align: center; border-radius:18px; animation: slideDown 0.25s cubic-bezier(0.4, 0, 0.2, 1);">
                <div style="background: #fef2f2; width: 60px; height: 60px; border-radius: 50%; display:flex; align-items:center; justify-content:center; margin: 0 auto 18px; color:#dc2626; border: 1px solid #fee2e2;">
                    <i class="fas fa-exclamation-circle" style="font-size: 28px;"></i>
                </div>
                <h3 style="font-size:18px; font-weight:800; color:#111827; margin:0 0 10px 0; font-family:inherit;">${title}</h3>
                <p style="font-size:13.5px; color:#4b5563; line-height:1.55; margin:0 0 24px 0;">${message}</p>
                <div style="display:flex; gap:12px; justify-content:center;">
                    <button type="button" id="jsBtnConfirmCancel" class="btn-tt btn-tt-secondary" style="margin:0; flex: 1; padding: 10px 0; border-radius:10px; font-size:13px; font-weight:600;"><i class="fas fa-times" style="margin-right:4px;"></i> Keep Previous</button>
                    <button type="button" id="jsBtnConfirmOk" class="btn-tt btn-tt-primary" style="background:#dc2626; border-color:#dc2626; color:#fff; margin:0; flex: 1; padding: 10px 0; border-radius:10px; font-size:13px; font-weight:700; box-shadow: 0 4px 10px rgba(220, 38, 38, 0.15);"><i class="fas fa-check-circle" style="margin-right:4px;"></i> Yes, Overwrite</button>
                </div>
            </div>
        `;
        document.body.appendChild(m);

        document.getElementById('jsBtnConfirmCancel').onclick = () => m.remove();

        document.getElementById('jsBtnConfirmOk').onclick = () => {
            m.remove();
            if (onConfirm) onConfirm();
        };
    }
}
window.TimeTableBuilder = TimeTableBuilder;
