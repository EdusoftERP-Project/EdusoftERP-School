/**
 * RecessConfigModal - Elite dynamic hierarchical break configurator.
 * Groups configurations per day, and natively supports multiple breaks on a single day.
 */
class RecessConfigModal {
    constructor(options = {}) {
        this.modalId = 'recessConfigModal';
        this.service = options.service || null;
        this.onSave = options.onSave || null;
        this.existingConfigs = [];
        this.modalEl = null;

        this.days = [
            { id: 1, name: 'Monday' },
            { id: 2, name: 'Tuesday' },
            { id: 3, name: 'Wednesday' },
            { id: 4, name: 'Thursday' },
            { id: 5, name: 'Friday' },
            { id: 6, name: 'Saturday' },
            { id: 7, name: 'Sunday' }
        ];

        this.injectMarkup();
    }

    injectMarkup() {
        const existing = document.getElementById(this.modalId);
        if (existing) existing.remove();

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 680px; width: 95%;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-coffee"></i> Recess Timing Configuration</h3>
                    <button type="button" class="tt-modal-close" id="jsRecessCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body" style="padding-top: 15px; max-height: 70vh; overflow-y: auto;">
                    
                    <!-- Batch, Class, Div Selector -->
                    <div class="tt-modal-row-grid" style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 12px; margin-bottom: 20px;">
                        <div class="form-group">
                            <label for="ddlbatch">Batch Code</label>
                            <div class="form-control-wrapper" id="jsRcBatchWrapper">
                                <select id="ddlbatch" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Batch --</option>
                                </select>
                                <i class="fas fa-graduation-cap"></i>
                            </div>
                            <div id="jsRcBatchText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px;"></div>
                        </div>

                        <div class="form-group">
                            <label for="ddlclass">Class Name</label>
                            <div class="form-control-wrapper" id="jsRcClassWrapper">
                                <select id="ddlclass" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Class --</option>
                                </select>
                                <i class="fas fa-school"></i>
                            </div>
                            <div id="jsRcClassText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px;"></div>
                        </div>

                        <div class="form-group">
                            <label for="ddldivision">Division</label>
                            <div class="form-control-wrapper" id="jsRcDivWrapper">
                                <select id="ddldivision" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Div --</option>
                                </select>
                                <i class="fas fa-layer-group"></i>
                            </div>
                            <div id="jsRcDivText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px;"></div>
                        </div>
                    </div>

                    <!-- Dynamic Nested Grid Layout -->
                    <div id="jsRcContainerSection" style="display: none; border-top: 1px solid #f1f5f9; padding-top: 15px;">
                        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px;">
                            <span style="font-weight: 700; color: #334155; font-size: 14px;">
                                <i class="fas fa-clock" style="color: #ef4444; margin-right: 6px;"></i> Configure Multi-Break Timings
                            </span>
                            <span style="font-size: 11px; color: #64748b; font-style: italic;">
                                Active days loaded from period counts
                            </span>
                        </div>

                        <!-- Quick Bulk Apply Tool -->
                        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 18px; background: #f0fdf4; padding: 10px 15px; border: 1px solid #bbf7d0; border-radius: 10px; box-shadow: 0 1px 3px rgba(0,0,0,0.02);">
                            <span style="font-weight: 700; color: #166534; font-size: 12px; display: flex; align-items: center; gap: 6px;">
                                <i class="fas fa-bolt" style="color: #10b981;"></i> Fast Apply (1st Break All Days):
                            </span>
                            <div style="display: flex; gap: 10px; align-items: center;">
                                <input type="number" id="jsRcBulkPeriod" class="form-control" placeholder="Period" style="width: 90px; height: 32px; font-size: 12px; text-align: center; border-color: #86efac;" />
                                <input type="number" id="jsRcBulkMin" class="form-control" placeholder="Mins" style="width: 80px; height: 32px; font-size: 12px; text-align: center; border-color: #86efac;" />
                                <button type="button" id="jsRcBtnBulkApply" class="btn-tt" style="background: #10b981; color: white; height: 32px; padding: 0 14px; font-size: 12px; margin: 0; font-weight: 700; border-radius: 6px; display: flex; align-items: center; gap: 4px;">
                                    <i class="fas fa-check"></i> Apply
                                </button>
                            </div>
                        </div>

                        <!-- Grouping Container -->
                        <div id="jsRcGroupWrapper" style="display: flex; flex-direction: column; gap: 16px;">
                            <!-- Day Group Elements Injected Dynamically -->
                        </div>

                        <!-- Warnings -->
                        <div id="jsRcEmptyState" style="display: none; text-align: center; padding: 30px; color: #b45309; background: #fffbeb; border-radius: 8px; border: 2px dashed #fcd34d; font-size: 13px; margin-top: 10px;">
                            <i class="fas fa-exclamation-triangle" style="font-size: 24px; margin-bottom: 8px; display: block; opacity: 0.7;"></i>
                            <span style="font-weight: 600;">No Period Configuration Loaded!</span>
                            <p style="margin: 5px 0 0 0; color: #d97706;">Ensure you set up active period counts in "Period Configuration" for this cohort first.</p>
                        </div>
                    </div>

                    <!-- Loading Mask -->
                    <div id="jsRcLoader" style="display: none; flex-direction: column; align-items: center; justify-content: center; padding: 30px; gap: 10px;">
                        <div class="spinner" style="border: 3px solid #f3f3f3; border-top: 3px solid #ef4444; border-radius: 50%; width: 28px; height: 28px; animation: spin 1s linear infinite;"></div>
                        <span style="font-size: 13px; color: #64748b; font-weight: 500;">Loading calendar layout...</span>
                    </div>

                </div>
                <div class="tt-modal-footer" style="margin-top: 15px;">
                    <button type="button" id="jsRcCancelBtn" class="btn-tt btn-tt-secondary" style="margin: 0;">Cancel</button>
                    <button type="button" id="jsRcSaveBtn" class="btn-tt btn-tt-primary" style="margin: 0; background: #ef4444; border-color: #ef4444;">Save Configurations</button>
                </div>
            </div>
        `;

        document.body.appendChild(overlay);
        this.modalEl = overlay;
        this.bindEvents();
    }

    bindEvents() {
        const closeBtn = this.modalEl.querySelector('#jsRecessCloseBtn');
        const cancelBtn = this.modalEl.querySelector('#jsRcCancelBtn');
        const saveBtn = this.modalEl.querySelector('#jsRcSaveBtn');
        
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');
        const ddlDiv = this.modalEl.querySelector('#ddldivision');

        if (closeBtn) closeBtn.addEventListener('click', () => this.close());
        if (cancelBtn) cancelBtn.addEventListener('click', () => this.close());
        if (saveBtn) saveBtn.addEventListener('click', () => this.handleSave());

        if (ddlBatch) {
            ddlBatch.addEventListener('change', () => {
                this.modalEl.querySelector('#jsRcContainerSection').style.display = 'none';
                ddlDiv.innerHTML = '<option value="">-- Select Div --</option>';
                if (typeof fngetStd === 'function') {
                    fngetStd(ddlBatch.value, `#${this.modalId} #ddlclass`);
                }
            });
        }

        if (ddlClass) {
            ddlClass.addEventListener('change', () => {
                this.modalEl.querySelector('#jsRcContainerSection').style.display = 'none';
                if (typeof fngetDivison === 'function') {
                    fngetDivison(ddlBatch.value, ddlClass.value);
                }
            });

            const observer = new MutationObserver(() => {
                observer.disconnect();
                const seen = new Set();
                const opts = Array.from(ddlClass.options);
                ddlClass.innerHTML = '';
                opts.forEach(o => {
                    const key = o.text.trim().toLowerCase();
                    if (!seen.has(key)) { seen.add(key); ddlClass.appendChild(o); }
                });
                observer.observe(ddlClass, { childList: true });
            });
            observer.observe(ddlClass, { childList: true });
        }

        if (ddlDiv) {
            ddlDiv.addEventListener('change', () => {
                this.loadRecessData();
            });
        }

        // Fast Apply Bulk Logic
        const bulkBtn = this.modalEl.querySelector('#jsRcBtnBulkApply');
        if (bulkBtn) {
            bulkBtn.addEventListener('click', () => {
                const periodVal = this.modalEl.querySelector('#jsRcBulkPeriod').value.trim();
                const minVal = this.modalEl.querySelector('#jsRcBulkMin').value.trim();
                
                if (periodVal === "" && minVal === "") {
                    this.service.showToast("Enter a Period or Minutes to apply.", "info");
                    return;
                }
                
                const groups = Array.from(this.modalEl.querySelectorAll('.rc-day-group'));
                if (groups.length === 0) {
                    this.service.showToast("No active calendar days found.", "error");
                    return;
                }
                
                groups.forEach(group => {
                    const maxP = parseInt(group.getAttribute('data-max-periods'), 10);
                    const rowsContainer = group.querySelector('.rc-day-subrows');
                    
                    // Fast apply updates the VERY FIRST slot row or generates it.
                    let firstRow = rowsContainer.querySelector('.rc-subrow-item');
                    if (!firstRow) {
                        this.renderSubRow(rowsContainer, maxP);
                        firstRow = rowsContainer.querySelector('.rc-subrow-item');
                    }
                    
                    if (firstRow) {
                        if (periodVal !== "") {
                            const parsedP = parseInt(periodVal, 10);
                            if (!isNaN(parsedP) && parsedP > 0) {
                                firstRow.querySelector('.js-period-no').value = (parsedP > maxP) ? maxP : parsedP;
                            }
                        }
                        if (minVal !== "") {
                            const parsedM = parseInt(minVal, 10);
                            if (!isNaN(parsedM)) {
                                firstRow.querySelector('.js-recess-min').value = parsedM;
                            }
                        }
                    }
                });
                
                this.service.showToast("Bulk applied values successfully to the first break slot of each day!", "success");
            });
        }
    }

    /**
     * Renders an indented sub-row for a specific break within a Day's Group
     */
    renderSubRow(container, maxPeriods, savedData = null) {
        const row = document.createElement('div');
        row.className = 'rc-subrow-item';
        row.style = 'display: grid; grid-template-columns: 1fr 1fr 40px; gap: 12px; align-items: center; animation: fadeIn 0.2s; margin-bottom: 2px;';
        
        const displayPeriod = savedData ? savedData.PeriodNo : '';
        const displayMins = savedData ? savedData.RecessMinutes : '';

        row.innerHTML = `
            <div>
                <div class="form-control-wrapper">
                    <input type="number" class="form-control js-period-no" min="1" max="${maxPeriods}" value="${displayPeriod}" placeholder="After Period No." style="text-align: center; font-weight: 700; height: 36px; border-color: #cbd5e1;" />
                </div>
            </div>
            <div>
                <div class="form-control-wrapper">
                    <input type="number" class="form-control js-recess-min" min="0" max="120" step="5" value="${displayMins}" placeholder="Duration (Mins)" style="text-align: center; font-weight: 800; color: #b91c1c; background: #fff5f5; border-color: #fee2e2; height: 36px;" />
                </div>
            </div>
            <div style="text-align: center;">
                <button type="button" class="btn-action btn-delete js-delete-subrow" title="Remove this break" style="height: 36px; width: 36px; padding: 0; justify-content: center; border-radius: 8px;"><i class="fas fa-trash-alt"></i></button>
            </div>
        `;

        // Smart boundary cap validation
        const periodInput = row.querySelector('.js-period-no');
        periodInput.addEventListener('change', () => {
            const val = parseInt(periodInput.value, 10);
            if (val > maxPeriods) {
                this.service.showToast(`Day limit is ${maxPeriods} periods. Resetting value.`, "info");
                periodInput.value = maxPeriods;
            }
        });

        // Trash interaction
        row.querySelector('.js-delete-subrow').addEventListener('click', () => {
            row.remove();
        });

        container.appendChild(row);
    }

    /**
     * Pre-builds the Day Group Block
     */
    renderDayGroup(dayName, dayId, maxPeriods, dayConfigs = []) {
        const wrapper = this.modalEl.querySelector('#jsRcGroupWrapper');
        
        const block = document.createElement('div');
        block.className = 'rc-day-group';
        block.setAttribute('data-day-id', dayId);
        block.setAttribute('data-day-name', dayName);
        block.setAttribute('data-max-periods', maxPeriods);
        block.style = 'background: white; border: 1px solid #e2e8f0; border-radius: 12px; box-shadow: 0 1px 3px rgba(0,0,0,0.02); overflow: hidden;';
        
        block.innerHTML = `
            <!-- Header Banner -->
            <div style="display: flex; justify-content: space-between; align-items: center; background: #f8fafc; padding: 10px 16px; border-bottom: 1px solid #e2e8f0;">
                <div style="display: flex; align-items: center; gap: 8px;">
                    <span style="font-weight: 700; color: #0f172a; font-size: 14px; display: flex; align-items: center; gap: 6px;">
                        <i class="far fa-calendar-alt" style="color: #64748b; font-size: 13px;"></i> ${dayName}
                    </span>
                    <span class="badge" style="font-size: 10px; background: #eef2ff; color: #4f46e5; padding: 3px 8px; border-radius: 12px; font-weight: 600;">
                        ${maxPeriods} Periods Configured
                    </span>
                </div>
                <button type="button" class="btn-tt js-add-break-slot" style="background: #eff6ff; color: #2563eb; border: 1px dashed #2563eb; border-radius: 6px; font-size: 11px; font-weight: 700; height: 26px; padding: 0 10px; margin: 0;">
                    <i class="fas fa-plus" style="font-size: 10px;"></i> Add Extra Break
                </button>
            </div>

            <!-- Dynamic Content Section -->
            <div style="padding: 12px 16px 12px 16px;">
                <!-- Miniature Sub-Header inside Card -->
                <div style="display: grid; grid-template-columns: 1fr 1fr 40px; gap: 12px; margin-bottom: 6px; font-size: 10px; font-weight: 700; color: #94a3b8; text-transform: uppercase; padding: 0 10px;">
                    <div style="text-align: center;">After Period No.</div>
                    <div style="text-align: center;">Duration (Mins)</div>
                    <div style="text-align: center;">Clear</div>
                </div>
                
                <!-- Recess Rows Nesting Container -->
                <div class="rc-day-subrows" style="display: flex; flex-direction: column; gap: 8px;">
                    <!-- Injected Sub-rows go here -->
                </div>
            </div>
        `;

        const subrowsContainer = block.querySelector('.rc-day-subrows');
        
        // 1. Attach saved configurations
        if (dayConfigs && dayConfigs.length > 0) {
            dayConfigs.forEach(conf => this.renderSubRow(subrowsContainer, maxPeriods, conf));
        } else {
            // Default populate exactly ONE slot for seamless speed-filling!
            this.renderSubRow(subrowsContainer, maxPeriods, null);
        }

        // 2. Attach row adder binding
        block.querySelector('.js-add-break-slot').addEventListener('click', () => {
            this.renderSubRow(subrowsContainer, maxPeriods, null);
        });

        wrapper.appendChild(block);
    }

    async loadRecessData() {
        const batch = this.modalEl.querySelector('#ddlbatch').value;
        const className = this.modalEl.querySelector('#ddlclass').value;
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        const division = (ddlDiv && ddlDiv.selectedIndex >= 0 && ddlDiv.value !== "0") ? ddlDiv.options[ddlDiv.selectedIndex].text : "";

        const containerSection = this.modalEl.querySelector('#jsRcContainerSection');
        const loader = this.modalEl.querySelector('#jsRcLoader');
        const wrapper = this.modalEl.querySelector('#jsRcGroupWrapper');
        const emptyState = this.modalEl.querySelector('#jsRcEmptyState');

        // Wipe stale fast-apply entries
        this.modalEl.querySelector('#jsRcBulkPeriod').value = '';
        this.modalEl.querySelector('#jsRcBulkMin').value = '';

        if (!batch || !className || !division) {
            containerSection.style.display = 'none';
            return;
        }

        containerSection.style.display = 'none';
        emptyState.style.display = 'none';
        loader.style.display = 'flex';
        wrapper.innerHTML = '';

        try {
            // Get Period Configurations and existing Recess timings
            const [periodRes, recessRes] = await Promise.all([
                this.service.getPeriodConfigs(),
                this.service.getRecessConfigs()
            ]);

            const allPeriods = (periodRes && periodRes.Success) ? (periodRes.Data || []) : [];
            const allRecesses = (recessRes && recessRes.Success) ? (recessRes.Data || []) : [];

            // Filters
            const myPeriods = allPeriods.filter(p => 
                p.BatchCode.toLowerCase() === batch.toLowerCase() &&
                p.ClassName.toLowerCase() === className.toLowerCase() &&
                p.Division.toLowerCase() === division.toLowerCase()
            );

            const myRecesses = allRecesses.filter(r => 
                r.BatchCode.toLowerCase() === batch.toLowerCase() &&
                r.ClassName.toLowerCase() === className.toLowerCase() &&
                r.Division.toLowerCase() === division.toLowerCase()
            );

            loader.style.display = 'none';
            containerSection.style.display = 'block';

            let activeDaysCount = 0;
            
            for (let day of this.days) {
                const periodCfg = myPeriods.find(p => p.DayNo === day.id);
                
                // Render group ONLY if daily period count is non-zero
                if (periodCfg && periodCfg.PeriodCount > 0) {
                    const matchConfigs = myRecesses.filter(r => r.DayId === day.id);
                    this.renderDayGroup(day.name, day.id, periodCfg.PeriodCount, matchConfigs);
                    activeDaysCount++;
                }
            }

            if (activeDaysCount === 0) {
                emptyState.style.display = 'block';
            }

        } catch (e) {
            console.error(e);
            loader.style.display = 'none';
            containerSection.style.display = 'block';
            emptyState.style.display = 'block';
        }
    }

    open() {
        // Deactivate external selectors
        document.querySelectorAll('select[id="ddlbatch"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlbatch_inactive';
        });
        document.querySelectorAll('select[id="ddlclass"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlclass_inactive';
        });
        document.querySelectorAll('select[id="ddldivision"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddldivision_inactive';
        });

        // Resets
        this.modalEl.querySelector('#ddlbatch').value = '';
        this.modalEl.querySelector('#ddlclass').value = '';
        this.modalEl.querySelector('#ddldivision').innerHTML = '<option value="">-- Select Div --</option>';
        this.modalEl.querySelector('#jsRcGroupWrapper').innerHTML = '';
        this.modalEl.querySelector('#jsRcContainerSection').style.display = 'none';
        this.modalEl.querySelector('#jsRcEmptyState').style.display = 'none';
        
        this.modalEl.querySelector('#jsRcBulkPeriod').value = '';
        this.modalEl.querySelector('#jsRcBulkMin').value = '';

        this.modalEl.querySelector('#jsRcBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsRcClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsRcDivWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsRcBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsRcClassText').style.display = 'none';
        this.modalEl.querySelector('#jsRcDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;
        this.modalEl.querySelector('#ddldivision').disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-coffee"></i> Recess Timing Configuration';
        this.modalEl.querySelector('#jsRcSaveBtn').style.display = 'block';

        if (typeof fngetbatchcode === 'function') {
            fngetbatchcode(1);
        }

        this.modalEl.classList.add('show');
    }

    async edit(item) {
        // Deactivate external selectors
        document.querySelectorAll('select[id="ddlbatch"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlbatch_inactive';
        });
        document.querySelectorAll('select[id="ddlclass"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlclass_inactive';
        });
        document.querySelectorAll('select[id="ddldivision"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddldivision_inactive';
        });

        // View Toggles
        this.modalEl.querySelector('#jsRcBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsRcClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsRcDivWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsRcBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsRcClassText').style.display = 'none';
        this.modalEl.querySelector('#jsRcDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;
        this.modalEl.querySelector('#ddldivision').disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-edit"></i> Edit Recess Timings';
        this.modalEl.querySelector('#jsRcSaveBtn').style.display = 'block';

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
                            const ddl = this.modalEl.querySelector('#ddldivision');
                            if (ddl) {
                                Array.from(ddl.options).forEach(o => {
                                    if (o.text === item.Division) ddl.value = o.value;
                                });
                            }
                            this.loadRecessData();
                        }, 400);
                    }, 400);
                }
            }, 400);
        }
        this.modalEl.classList.add('show');
    }

    close() {
        this.modalEl.classList.remove('show');
        
        // Reactivate standard ids
        document.querySelectorAll('select[id="ddlbatch_inactive"]').forEach(select => {
            select.id = 'ddlbatch';
        });
        document.querySelectorAll('select[id="ddlclass_inactive"]').forEach(select => {
            select.id = 'ddlclass';
        });
        document.querySelectorAll('select[id="ddldivision_inactive"]').forEach(select => {
            select.id = 'ddldivision';
        });
    }

    async handleSave() {
        const batch = this.modalEl.querySelector('#ddlbatch').value;
        const className = this.modalEl.querySelector('#ddlclass').value;
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        const division = (ddlDiv && ddlDiv.selectedIndex >= 0 && ddlDiv.value !== "0") ? ddlDiv.options[ddlDiv.selectedIndex].text : "";

        if (!batch) { this.service.showToast("Select a Batch Code.", "error"); return; }
        if (!className) { this.service.showToast("Select a Class.", "error"); return; }
        if (!division) { this.service.showToast("Select a Division.", "error"); return; }

        const groups = Array.from(this.modalEl.querySelectorAll('.rc-day-group'));
        const models = [];

        for (let grp of groups) {
            const dayId = parseInt(grp.getAttribute('data-day-id'), 10);
            const maxP = parseInt(grp.getAttribute('data-max-periods'), 10);
            const dayName = grp.getAttribute('data-day-name');
            
            const rows = Array.from(grp.querySelectorAll('.rc-subrow-item'));
            
            for (let row of rows) {
                const periodVal = row.querySelector('.js-period-no').value.trim();
                const minVal = row.querySelector('.js-recess-min').value.trim();

                if (periodVal === "" && minVal === "") continue;

                const periodNo = parseInt(periodVal, 10);
                const min = parseInt(minVal, 10);

                if (min > 0) {
                    if (isNaN(periodNo) || periodNo <= 0) {
                        this.service.showToast(`Please specify a period for the break on ${dayName}.`, "error");
                        return;
                    }
                    if (periodNo > maxP) {
                        this.service.showToast(`Period number cannot exceed ${maxP} on ${dayName}.`, "error");
                        return;
                    }

                    models.push({
                        Id: 0,
                        BatchCode: batch,
                        ClassName: className,
                        Division: division,
                        DayId: dayId,
                        PeriodNo: periodNo,
                        RecessMinutes: min
                    });
                }
            }
        }

        // Ensure clean delete trigger if all configured timings are deleted
        if (models.length === 0) {
            models.push({ Id: 0, BatchCode: batch, ClassName: className, Division: division, DayId: 0, PeriodNo: 0, RecessMinutes: 0 });
        }

        const saveBtn = this.modalEl.querySelector('#jsRcSaveBtn');
        saveBtn.disabled = true;
        saveBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Saving...';

        try {
            if (this.onSave) {
                await this.onSave(models);
                this.close();
            }
        } catch (e) {
            console.error(e);
        } finally {
            saveBtn.disabled = false;
            saveBtn.innerHTML = 'Save Configurations';
        }
    }
}

window.RecessConfigModal = RecessConfigModal;
