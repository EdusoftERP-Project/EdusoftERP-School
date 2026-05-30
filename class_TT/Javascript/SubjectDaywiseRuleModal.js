class SubjectDaywiseRuleModal {
    constructor(options = {}) {
        this.service = options.service;
        this.onSave = options.onSave || null;
        this.modalId = 'subjectDaywiseRuleModal';
        this.modalEl = null;
        this.subjectsData = []; 
        this.weeklyLimits = {};
        this.periodLimits = { 1: 0, 2: 0, 3: 0, 4: 0, 5: 0, 6: 0 };
        this.init();
    }

    init() {
        if (document.getElementById(this.modalId)) {
            document.getElementById(this.modalId).remove();
        }

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        
        const days = [
            { id: 1, name: 'Mon' },
            { id: 2, name: 'Tue' },
            { id: 3, name: 'Wed' },
            { id: 4, name: 'Thu' },
            { id: 5, name: 'Fri' },
            { id: 6, name: 'Sat' }
        ];

        let dayHeaders = days.map(d => `<th style="text-align:center; padding: 10px 4px; font-weight: 700; color: #475569; width: 60px;">${d.name}</th>`).join('');

        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 800px; width: 95%;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-calendar-alt"></i> Subject Daywise Lecture Rule</h3>
                    <button type="button" class="tt-modal-close" id="jsDaywiseModalCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body">
                    
                    <div style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 16px; margin-bottom: 24px; padding-bottom: 16px; border-bottom: 1px solid #e2e8f0;">
                        <div id="jsDaywiseBatchWrapper">
                            <label class="tt-form-label">BATCH CODE</label>
                            <div class="form-control-wrapper">
                                <select id="ddlbatch" class="form-control" style="padding-left: 36px;">
                                    <option value="">-- SELECT BATCH --</option>
                                </select>
                                <i class="fas fa-graduation-cap"></i>
                            </div>
                        </div>
                        <div id="jsDaywiseBatchText" style="display: none;">
                            <label class="tt-form-label">BATCH CODE</label>
                            <div style="font-weight: 600; color: #1e293b; padding: 8px 0;"></div>
                        </div>

                        <div id="jsDaywiseClassWrapper">
                            <label class="tt-form-label">CLASS NAME</label>
                            <div class="form-control-wrapper">
                                <select id="ddlclass" class="form-control" style="padding-left: 36px;">
                                    <option value="">-- SELECT CLASS --</option>
                                </select>
                                <i class="fas fa-school"></i>
                            </div>
                        </div>
                        <div id="jsDaywiseClassText" style="display: none;">
                            <label class="tt-form-label">CLASS NAME</label>
                            <div style="font-weight: 600; color: #1e293b; padding: 8px 0;"></div>
                        </div>

                        <div id="jsDaywiseDivWrapper">
                            <label class="tt-form-label">DIVISION</label>
                            <div class="form-control-wrapper">
                                <select id="ddldivision" class="form-control" style="padding-left: 36px;">
                                    <option value="">-- SELECT DIV --</option>
                                </select>
                                <i class="fas fa-layer-group"></i>
                            </div>
                        </div>
                        <div id="jsDaywiseDivText" style="display: none;">
                            <label class="tt-form-label">DIVISION</label>
                            <div style="font-weight: 600; color: #1e293b; padding: 8px 0;"></div>
                        </div>
                    </div>

                    <!-- Bulk apply row -->
                    <div id="jsDaywiseGlobalSection" style="display: none; background: #f0fdf4; border: 1px solid #bbf7d0; padding: 12px 16px; border-radius: 8px; margin-bottom: 16px;">
                        <div style="display: flex; justify-content: space-between; align-items: center; gap: 10px;">
                            <div style="font-size: 13px; color: #166534; font-weight: 600;"><i class="fas fa-magic" style="margin-right: 6px;"></i> Intelligent Auto-Distribution</div>
                            <div style="display: flex; gap: 8px; align-items: center;">
                                <span style="font-size: 11px; color: #15803d; margin-right: 8px;">Calculates optimal spread based on Weekly Limits and Daily Configs.</span>
                                <button type="button" id="jsAutoDistributeBtn" class="btn-tt btn-update" style="padding: 6px 12px; font-size: 11px; margin: 0; color: white; border: none; font-weight: 700; border-radius: 6px;">Auto Distribute</button>
                            </div>
                        </div>
                    </div>

                    <!-- Main Grid -->
                    <div id="jsDaywiseGridSection" style="display: none;">
                        <div class="table-responsive" style="border: 1px solid #e2e8f0; border-radius: 8px; overflow: hidden;">
                            <table style="width: 100%; border-collapse: collapse; font-size: 13px; text-align: left; background: white;">
                                <thead style="background: #f1f5f9; border-bottom: 2px solid #cbd5e1;">
                                    <tr>
                                        <th style="padding: 10px 14px; font-weight: 700; color: #334155;">Subject Name</th>
                                        ${dayHeaders}
                                        <th style="text-align:center; padding: 10px 14px; font-weight: 700; color: #0f172a; width: 70px; background: #e2e8f0;">Total</th>
                                    </tr>
                                </thead>
                                <tbody id="jsDaywiseSubjectsContainer">
                                    <!-- Rows rendered dynamically -->
                                </tbody>
                                <tfoot id="jsDaywiseFooterContainer" style="background: #f8fafc; border-top: 2px solid #cbd5e1;">
                                    <!-- Footer for daily limits -->
                                </tfoot>
                            </table>
                        </div>
                    </div>

                    <div id="jsDaywiseLoader" style="display: none; flex-direction: column; align-items: center; padding: 30px 10px; gap: 10px;">
                        <div class="spinner" style="border: 3px solid #f3f3f3; border-top: 3px solid #0ea5e9; border-radius: 50%; width: 28px; height: 28px; animation: spin 1s linear infinite;"></div>
                        <span style="font-size: 13px; color: #64748b; font-weight: 500;">Loading subject rules...</span>
                    </div>

                    <div id="jsDaywiseEmptySection" style="display: none; text-align: center; padding: 30px 10px; color: #64748b; font-size: 13px;">
                        <i class="fas fa-folder-open" style="font-size: 24px; color: #cbd5e1; margin-bottom: 8px; display: block;"></i>
                        No subjects found for this division mapping.
                    </div>

                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsDaywiseCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top: 0;">Cancel</button>
                    <button type="button" id="jsDaywiseSaveBtn" class="btn-tt btn-tt-primary" style="margin-top: 0;">Save Rules</button>
                </div>
            </div>
        `;

        document.body.appendChild(overlay);
        this.modalEl = overlay;

        this.bindEvents();
    }

    bindEvents() {
        const closeBtn = this.modalEl.querySelector('#jsDaywiseModalCloseBtn');
        const cancelBtn = this.modalEl.querySelector('#jsDaywiseCancelBtn');
        const saveBtn = this.modalEl.querySelector('#jsDaywiseSaveBtn');
        const autoBtn = this.modalEl.querySelector('#jsAutoDistributeBtn');
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');

        if (closeBtn) closeBtn.addEventListener('click', () => this.close());
        if (cancelBtn) cancelBtn.addEventListener('click', () => this.close());
        if (saveBtn) saveBtn.addEventListener('click', () => this.handleSave());

        if (autoBtn) {
            autoBtn.addEventListener('click', () => {
                this.autoDistribute();
            });
        }

        if (ddlBatch) {
            ddlBatch.addEventListener('change', () => {
                const selectedBatch = ddlBatch.value;
                this.hideGrids();
                const ddlDiv = this.modalEl.querySelector('#ddldivision');
                ddlDiv.innerHTML = '<option value="">-- Select Div --</option>';

                if (typeof fngetStd === 'function') fngetStd(selectedBatch, `#${this.modalId} #ddlclass`);
            });
        }

        if (ddlClass) {
            ddlClass.addEventListener('change', () => {
                this.hideGrids();
                if (typeof fngetDivison === 'function') fngetDivison(ddlBatch.value, ddlClass.value);
            });

            const observer = new MutationObserver(() => {
                observer.disconnect();
                const seen = new Set();
                const options = Array.from(ddlClass.options);
                ddlClass.innerHTML = '';
                options.forEach(opt => {
                    const key = `${opt.value.trim().toLowerCase()}||${opt.text.trim().toLowerCase()}`;
                    if (!seen.has(key)) { seen.add(key); ddlClass.appendChild(opt); }
                });
                observer.observe(ddlClass, { childList: true });
            });
            observer.observe(ddlClass, { childList: true });
        }

        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        if (ddlDiv) {
            ddlDiv.addEventListener('change', () => {
                this.loadGrid();
            });
        }
    }

    hideGrids() {
        this.modalEl.querySelector('#jsDaywiseGlobalSection').style.display = 'none';
        this.modalEl.querySelector('#jsDaywiseGridSection').style.display = 'none';
        this.modalEl.querySelector('#jsDaywiseEmptySection').style.display = 'none';
    }

    async loadGrid() {
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');
        const ddlDiv = this.modalEl.querySelector('#ddldivision');

        const batch = ddlBatch.value;
        const className = ddlClass.value;
        const division = (ddlDiv && ddlDiv.value !== "0" && ddlDiv.selectedIndex >= 0) ? ddlDiv.options[ddlDiv.selectedIndex].text : "";

        if (!batch || !className || !division || ddlDiv.value === "0") {
            this.hideGrids();
            return;
        }

        this.hideGrids();
        this.modalEl.querySelector('#jsDaywiseLoader').style.display = 'flex';

        try {
            // Fetch the daywise rules
            const response = await this.service.getSubjectDaywiseRules(batch, className, division);
            const data = (response && response.Success) ? (response.Data || []) : [];

            // Fetch weekly limits
            const wlResp = await this.service.getSubjectWeeklyLimits(batch, className, division);
            this.weeklyLimits = {};
            if (wlResp && wlResp.Success && wlResp.Data) {
                wlResp.Data.forEach(wl => {
                    this.weeklyLimits[wl.SubjectID] = wl.MaxLecturesPerWeek;
                });
            }

            // Fetch period configs to get daily max
            const pcResp = await this.service.getPeriodConfigs();
            this.periodLimits = { 1: 0, 2: 0, 3: 0, 4: 0, 5: 0, 6: 0 };
            const dayMap = { "Monday": 1, "Tuesday": 2, "Wednesday": 3, "Thursday": 4, "Friday": 5, "Saturday": 6 };
            if (pcResp && pcResp.Success && pcResp.Data) {
                pcResp.Data.forEach(pc => {
                    if (pc.BatchCode === batch && pc.ClassName === className && pc.Division === division) {
                        const dId = dayMap[pc.DayName];
                        if (dId) this.periodLimits[dId] = pc.PeriodCount || 0;
                    }
                });
            }

            // Group by SubjectID
            const groups = {};
            data.forEach(item => {
                if (!groups[item.SubjectID]) {
                    groups[item.SubjectID] = {
                        SubjectID: item.SubjectID,
                        SubjectName: item.SubjectName,
                        Days: { 1:0, 2:0, 3:0, 4:0, 5:0, 6:0 }
                    };
                }
                if (item.DayID >= 1 && item.DayID <= 6) {
                    groups[item.SubjectID].Days[item.DayID] = item.LectureCount;
                }
            });

            this.subjectsData = Object.values(groups);

            if (this.subjectsData.length === 0) {
                this.modalEl.querySelector('#jsDaywiseLoader').style.display = 'none';
                this.modalEl.querySelector('#jsDaywiseEmptySection').style.display = 'block';
                return;
            }

            let totalExisting = 0;
            this.subjectsData.forEach(sub => {
                for(let d=1; d<=6; d++) totalExisting += sub.Days[d];
            });

            const tbody = this.modalEl.querySelector('#jsDaywiseSubjectsContainer');
            tbody.innerHTML = this.subjectsData.map((sub, i) => {
                const bg = i % 2 === 0 ? 'background: #ffffff;' : 'background: #f8fafc;';
                const wl = this.weeklyLimits[sub.SubjectID] || 0;
                
                let inputs = '';
                let total = 0;
                for (let d = 1; d <= 6; d++) {
                    const val = sub.Days[d];
                    total += val;
                    inputs += `<td style="padding: 6px 4px; text-align:center;">
                        <input type="number" class="form-control js-day-input" data-sub="${sub.SubjectID}" data-day="${d}" min="0" max="10" value="${val}" style="width: 50px; height: 32px !important; text-align: center; padding: 0; font-weight: 600; margin: 0 auto; color: #334155; border-color: #cbd5e1;" />
                    </td>`;
                }

                const errColor = total > wl ? 'color: #ef4444;' : 'color: #0ea5e9;';

                return `
                    <tr style="border-bottom: 1px solid #e2e8f0; ${bg}">
                        <td style="padding: 10px 14px; font-weight: 600; color: #1e293b;">${sub.SubjectName}</td>
                        ${inputs}
                        <td style="padding: 10px 14px; text-align:center; background: #f1f5f9; border-left: 1px solid #cbd5e1; display: flex; align-items: center; justify-content: center; gap: 4px; height: 45px;">
                            <span class="js-row-total" id="total-${sub.SubjectID}" style="font-weight: 800; ${errColor} font-size: 15px;">${total}</span>
                            <small style="color: #64748b; font-weight: 600;">/ ${wl}</small>
                        </td>
                    </tr>
                `;
            }).join('');

            // Footer for daily totals
            let tfootCells = '';
            for (let d = 1; d <= 6; d++) {
                const limit = this.periodLimits[d] || 0;
                tfootCells += `<td style="padding: 10px 4px; text-align:center; font-weight: 700;">
                    <div style="display:flex; flex-direction:column; align-items:center; line-height: 1.2;">
                        <span class="js-col-total" id="col-total-${d}" style="font-size: 15px; color: #10b981;">0</span>
                        <small style="color: #64748b; font-size: 10px;">Max ${limit}</small>
                    </div>
                </td>`;
            }
            this.modalEl.querySelector('#jsDaywiseFooterContainer').innerHTML = `
                <tr>
                    <td style="padding: 10px 14px; font-weight: 700; color: #334155; text-align: right;">Total Lectures Assigned:</td>
                    ${tfootCells}
                    <td style="padding: 10px 14px; background: #e2e8f0;"></td>
                </tr>
            `;

            this.modalEl.querySelector('#jsDaywiseLoader').style.display = 'none';
            this.modalEl.querySelector('#jsDaywiseGlobalSection').style.display = 'block';
            this.modalEl.querySelector('#jsDaywiseGridSection').style.display = 'block';

            // Attach input change events
            this.modalEl.querySelectorAll('.js-day-input').forEach(inp => {
                inp.addEventListener('input', () => {
                    const subId = inp.getAttribute('data-sub');
                    const dayId = inp.getAttribute('data-day');
                    this.updateRowTotal(subId);
                    this.updateColTotal(dayId);
                });
            });

            if (totalExisting === 0) {
                // First time setup: compute distribution automatically
                this.autoDistribute();
            } else {
                this.updateAllTotals();
            }

        } catch (error) {
            console.error(error);
            this.modalEl.querySelector('#jsDaywiseLoader').style.display = 'none';
            this.modalEl.querySelector('#jsDaywiseEmptySection').style.display = 'block';
        }
    }

    updateRowTotal(subId) {
        let t = 0;
        this.modalEl.querySelectorAll(`.js-day-input[data-sub="${subId}"]`).forEach(inp => {
            t += (parseInt(inp.value, 10) || 0);
        });
        const wl = this.weeklyLimits[subId] || 0;
        const sp = this.modalEl.querySelector(`#total-${subId}`);
        if (sp) {
            sp.innerHTML = t;
            sp.style.color = (t > wl) ? '#ef4444' : '#0ea5e9';
        }
    }

    updateColTotal(dayId) {
        let t = 0;
        this.modalEl.querySelectorAll(`.js-day-input[data-day="${dayId}"]`).forEach(inp => {
            t += (parseInt(inp.value, 10) || 0);
        });
        const pl = this.periodLimits[dayId] || 0;
        const sp = this.modalEl.querySelector(`#col-total-${dayId}`);
        if (sp) {
            sp.innerHTML = t;
            sp.style.color = (t > pl) ? '#ef4444' : '#10b981';
        }
    }

    updateAllTotals() {
        this.subjectsData.forEach(sub => {
            this.updateRowTotal(sub.SubjectID);
        });
        for (let d = 1; d <= 6; d++) {
            this.updateColTotal(d);
        }
    }

    autoDistribute() {
        // Build state
        const dayCaps = { 1: this.periodLimits[1], 2: this.periodLimits[2], 3: this.periodLimits[3], 4: this.periodLimits[4], 5: this.periodLimits[5], 6: this.periodLimits[6] };
        
        const colTotals = { 1: 0, 2: 0, 3: 0, 4: 0, 5: 0, 6: 0 };
        const subTargets = {};
        const subAllocations = {};

        // Initialize targets and allocations
        this.subjectsData.forEach(sub => {
            subTargets[sub.SubjectID] = this.weeklyLimits[sub.SubjectID] || 0;
            subAllocations[sub.SubjectID] = { 1: 0, 2: 0, 3: 0, 4: 0, 5: 0, 6: 0 };
        });

        const sortedSubs = this.subjectsData.map(s => s.SubjectID);

        let madeProgress = true;
        while (madeProgress) {
            madeProgress = false;
            
            // Prioritize subjects with highest remaining targets
            sortedSubs.sort((a, b) => subTargets[b] - subTargets[a]);
            
            for (let i = 0; i < sortedSubs.length; i++) {
                const sId = sortedSubs[i];
                if (subTargets[sId] <= 0) continue; 
                
                let bestDay = -1;
                let minSubDayAlloc = 999;
                let maxDayCapRemaining = -999;
                
                for (let d = 1; d <= 6; d++) {
                    const capRem = dayCaps[d] - colTotals[d];
                    if (capRem > 0) {
                        const curAlloc = subAllocations[sId][d];
                        // We want to minimize curAlloc first (to spread evenly across days)
                        if (curAlloc < minSubDayAlloc) {
                            minSubDayAlloc = curAlloc;
                            maxDayCapRemaining = capRem;
                            bestDay = d;
                        } else if (curAlloc === minSubDayAlloc) {
                            // Break ties by picking the day with the most remaining total capacity
                            if (capRem > maxDayCapRemaining) {
                                maxDayCapRemaining = capRem;
                                bestDay = d;
                            }
                        }
                    }
                }
                
                if (bestDay !== -1) {
                    subAllocations[sId][bestDay]++;
                    colTotals[bestDay]++;
                    subTargets[sId]--;
                    madeProgress = true;
                    break; // break to re-sort subjects and round-robin again
                }
            }
        }

        // Apply calculated allocations to the DOM inputs
        this.subjectsData.forEach(sub => {
            for (let d = 1; d <= 6; d++) {
                const inp = this.modalEl.querySelector(`.js-day-input[data-sub="${sub.SubjectID}"][data-day="${d}"]`);
                if (inp) {
                    inp.value = subAllocations[sub.SubjectID][d];
                }
            }
        });

        this.updateAllTotals();
        this.service.showToast("Optimal calculation applied successfully!", "success");
    }

    open() {
        this.deactivateExternalDropdowns();

        this.modalEl.querySelector('#ddlbatch').value = '';
        this.modalEl.querySelector('#ddlclass').value = '';
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        if (ddlDiv) {
            ddlDiv.innerHTML = '<option value="">-- Select Div --</option>';
            ddlDiv.disabled = false;
        }
        
        this.hideGrids();

        this.modalEl.querySelector('#jsDaywiseBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDaywiseClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDaywiseDivWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDaywiseBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsDaywiseClassText').style.display = 'none';
        this.modalEl.querySelector('#jsDaywiseDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-calendar-alt"></i> Subject Daywise Lecture Rule';
        this.modalEl.querySelector('#jsDaywiseSaveBtn').style.display = 'block';

        if (typeof fngetbatchcode === 'function') fngetbatchcode(1);

        this.modalEl.classList.add('show');
    }

    async edit(item) {
        this.deactivateExternalDropdowns();

        this.modalEl.querySelector('#jsDaywiseBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDaywiseClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDaywiseDivWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDaywiseBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsDaywiseClassText').style.display = 'none';
        this.modalEl.querySelector('#jsDaywiseDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        if (ddlDiv) ddlDiv.disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-edit"></i> Edit Daywise Rules';
        this.modalEl.querySelector('#jsDaywiseSaveBtn').style.display = 'block';

        if (typeof fngetbatchcode === 'function') {
            fngetbatchcode(1);
            setTimeout(() => {
                this.modalEl.querySelector('#ddlbatch').value = item.BatchCode;

                if (typeof fngetStd === 'function') {
                    fngetStd(item.BatchCode, `#${this.modalId} #ddlclass`);
                    setTimeout(() => {
                        this.modalEl.querySelector('#ddlclass').value = item.ClassName;
                        if (typeof fngetDivison === 'function') {
                            fngetDivison(item.BatchCode, item.ClassName);
                        }
                        
                        setTimeout(() => {
                            const ddlDiv = this.modalEl.querySelector('#ddldivision');
                            if (ddlDiv) {
                                Array.from(ddlDiv.options).forEach(opt => {
                                    if (opt.text === item.Division) ddlDiv.value = opt.value;
                                });
                            }
                            this.loadGrid();
                        }, 400);

                    }, 400);
                }
            }, 400);
        }

        this.modalEl.classList.add('show');
    }

    deactivateExternalDropdowns() {
        document.querySelectorAll('select[id="ddlbatch"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlbatch_inactive';
        });
        document.querySelectorAll('select[id="ddlclass"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlclass_inactive';
        });
        document.querySelectorAll('select[id="ddldivision"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddldivision_inactive';
        });
    }

    close() {
        this.modalEl.classList.remove('show');
        document.querySelectorAll('select[id="ddlbatch_inactive"]').forEach(select => select.id = 'ddlbatch');
        document.querySelectorAll('select[id="ddlclass_inactive"]').forEach(select => select.id = 'ddlclass');
        document.querySelectorAll('select[id="ddldivision_inactive"]').forEach(select => select.id = 'ddldivision');
    }

    async handleSave() {
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');
        const ddlDiv = this.modalEl.querySelector('#ddldivision');

        const batch = ddlBatch.value;
        const className = ddlClass.value;
        const division = (ddlDiv && ddlDiv.value !== "0" && ddlDiv.selectedIndex >= 0) ? ddlDiv.options[ddlDiv.selectedIndex].text : "";

        if (!batch) { this.service.showToast("Select a Batch.", "error"); return; }
        if (!className) { this.service.showToast("Select a Class.", "error"); return; }
        if (!division || ddlDiv.value === "0") { this.service.showToast("Select a Division.", "error"); return; }

        // Step A: Process and prepare Daywise data
        const models = [];
        let valid = true;

        this.modalEl.querySelectorAll('.js-day-input').forEach(inp => {
            const subId = parseInt(inp.getAttribute('data-sub'), 10);
            const dayId = parseInt(inp.getAttribute('data-day'), 10);
            const val = parseInt(inp.value, 10);

            if (isNaN(val) || val < 0) {
                valid = false;
                inp.style.borderColor = '#ef4444';
            } else {
                inp.style.borderColor = '#cbd5e1';
                models.push({
                    ID: 0,
                    BatchCode: batch,
                    ClassName: className,
                    Division: division,
                    SubjectID: subId,
                    DayID: dayId,
                    LectureCount: val
                });
            }
        });

        if (!valid) {
            this.service.showToast("Please ensure all inputs are valid numbers.", "error");
            return;
        }

        // Validate Period Configuration Limits (Strict constraint for daily capacities)
        for (let d = 1; d <= 6; d++) {
            const pl = this.periodLimits[d] || 0;
            const colSp = this.modalEl.querySelector(`#col-total-${d}`);
            const colT = parseInt(colSp ? colSp.innerHTML : 0, 10);
            if (colT > pl) {
                const dayName = ["", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"][d];
                this.service.showToast(`Total assigned lectures on ${dayName} exceeds configured periods (${pl}).`, "error");
                return;
            }
        }

        const saveBtn = this.modalEl.querySelector('#jsDaywiseSaveBtn');
        saveBtn.disabled = true;
        saveBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Saving...';

        try {
            if (this.onSave) {
                await this.onSave(models);
                this.close();
            }
        } catch (error) {
            console.error(error);
        } finally {
            saveBtn.disabled = false;
            saveBtn.innerHTML = 'Save Rules';
        }
    }
}

window.SubjectDaywiseRuleModal = SubjectDaywiseRuleModal;
