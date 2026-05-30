/**
 * PeriodConfigModal - Manages Day Wise Period Count and Start Time popup modal.
 */
class PeriodConfigModal {
    constructor(options = {}) {
        this.modalId = 'periodConfigModal';
        this.service = options.service || null;
        this.onSave = options.onSave || null;
        this.existingConfigs = [];
        this.modalEl = null;

        this.days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];

        this.injectMarkup();
    }

    injectMarkup() {
      
        const existing = document.getElementById(this.modalId);
        if (existing) {
            existing.remove();
        }

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 600px; width: 95%;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-clock"></i> Day Wise Period Configuration</h3>
                    <button type="button" class="tt-modal-close" id="jsPeriodModalCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body" style="padding-top: 15px; max-height: 70vh; overflow-y: auto;">
                    
                    <div class="tt-modal-row-grid" style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 12px; margin-bottom: 20px;">
                        <div class="form-group">
                            <label for="ddlbatch">Batch Code</label>
                            <div class="form-control-wrapper" id="jsPeriodBatchWrapper">
                                <select id="ddlbatch" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Batch --</option>
                                </select>
                                <i class="fas fa-graduation-cap"></i>
                            </div>
                            <div id="jsPeriodBatchText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px; font-size: 14px;"></div>
                        </div>

                        <div class="form-group">
                            <label for="ddlclass">Class Name</label>
                            <div class="form-control-wrapper" id="jsPeriodClassWrapper">
                                <select id="ddlclass" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Class --</option>
                                </select>
                                <i class="fas fa-school"></i>
                            </div>
                            <div id="jsPeriodClassText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px; font-size: 14px;"></div>
                        </div>

                        <div class="form-group">
                            <label for="ddldivision">DIVISION</label>
                            <div class="form-control-wrapper" id="jsPeriodDivWrapper">
                                <select id="ddldivision" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Div --</option>
                                </select>
                                <i class="fas fa-layer-group"></i>
                            </div>
                            <div id="jsPeriodDivText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px; font-size: 14px;"></div>
                        </div>
                    </div>

                    <!-- Dynamic Period Rows Grid -->
                    <div id="jsPeriodGridSection" style="display: none;">
                        <div style="border-bottom: 2px solid #e2e8f0; padding-bottom: 8px; margin-bottom: 15px; display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px;">
                            <span style="font-weight: 700; color: #1e293b; font-size: 14px;">
                                <i class="fas fa-calendar-day" style="color: #6366f1; margin-right: 6px;"></i> Days Configuration
                            </span>
                            <button type="button" id="jsCopyMondayBtn" class="btn-tt btn-tt-secondary" style="margin: 0; padding: 4px 10px; font-size: 11px; font-weight: 700; background: #f0fdf4; color: #16a34a; border-color: #bbf7d0;">
                                <i class="fas fa-copy"></i> Apply Monday to All Days
                            </button>
                        </div>

                        <!-- Grid Table Header -->
                        <div style="display: grid; grid-template-columns: 0.6fr 1.2fr 1fr 1fr; gap: 12px; padding: 10px 14px; background: #f1f5f9; border-radius: 6px; font-weight: 700; font-size: 11px; color: #475569; text-transform: uppercase; margin-bottom: 8px;">
                            <div>Day No</div>
                            <div>Day Name</div>
                            <div>Period Count</div>
                            <div>School Start Time</div>
                        </div>

                        <!-- Days Inputs Container -->
                        <div id="jsPeriodDaysContainer" style="display: flex; flex-direction: column; gap: 8px;">
                            ${this.days.map((day, idx) => `
                                <div class="period-day-row" data-day="${day}" style="display: grid; grid-template-columns: 0.6fr 1.2fr 1fr 1fr; gap: 12px; align-items: center; background: #f8fafc; border: 1px solid #e2e8f0; padding: 8px 12px; border-radius: 8px;">
                                    <div style="font-weight: 700; color: #64748b; font-size: 13px;">
                                        ${idx + 1}
                                    </div>
                                    <div style="font-weight: 700; color: #334155; font-size: 13px;">
                                        ${day}
                                    </div>
                                    <div class="form-control-wrapper" style="margin-bottom: 0;">
                                        <input type="number" id="txtPeriods-${idx}" class="form-control js-period-count" min="0" max="15" value="${day === 'Sunday' ? 0 : 8}" style="padding-left: 36px; height: 36px !important; line-height: 36px !important;" />
                                        <i class="fas fa-list-ol" style="left: 12px; top: 12px; font-size: 12px; color: #64748b;"></i>
                                    </div>
                                    <div class="form-control-wrapper" style="margin-bottom: 0;">
                                        <input type="text" id="txtStartTime-${idx}" class="form-control js-period-start" value="${day === 'Sunday' ? '00:00' : '07:30'}" placeholder="e.g. 07:30" style="padding-left: 36px; height: 36px !important; line-height: 36px !important;" />
                                        <i class="far fa-clock" style="left: 12px; top: 12px; font-size: 12px; color: #64748b;"></i>
                                    </div>
                                </div>
                            `).join('')}
                        </div>
                    </div>

                    <!-- Loader -->
                    <div id="jsPeriodLoader" style="display: none; flex-direction: column; align-items: center; justify-content: center; padding: 30px 10px; gap: 10px;">
                        <div class="spinner" style="border: 3px solid #f3f3f3; border-top: 3px solid #6366f1; border-radius: 50%; width: 28px; height: 28px; animation: spin 1s linear infinite;"></div>
                        <span style="font-size: 13px; color: #64748b; font-weight: 500;">Loading period configurations...</span>
                    </div>

                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsPeriodCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top: 0;">Cancel</button>
                    <button type="button" id="jsPeriodSaveBtn" class="btn-tt btn-tt-primary" style="margin-top: 0;">Save Configurations</button>
                </div>
            </div>
        `;

        document.body.appendChild(overlay);
        this.modalEl = overlay;

        this.bindEvents();
    }

    bindEvents() {
      
        const closeBtn = this.modalEl.querySelector('#jsPeriodModalCloseBtn');
        const cancelBtn = this.modalEl.querySelector('#jsPeriodCancelBtn');
        const saveBtn = this.modalEl.querySelector('#jsPeriodSaveBtn');
        const copyBtn = this.modalEl.querySelector('#jsCopyMondayBtn');
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');

        if (closeBtn) closeBtn.addEventListener('click', () => this.close());
        if (cancelBtn) cancelBtn.addEventListener('click', () => this.close());
        if (saveBtn) saveBtn.addEventListener('click', () => this.handleSave());

        if (copyBtn) {
            copyBtn.addEventListener('click', () => {
                const mondayPeriods = this.modalEl.querySelector('#txtPeriods-0').value;
                const mondayStartTime = this.modalEl.querySelector('#txtStartTime-0').value;

                for (let i = 1; i < 6; i++) {
                    this.modalEl.querySelector(`#txtPeriods-${i}`).value = mondayPeriods;
                    this.modalEl.querySelector(`#txtStartTime-${i}`).value = mondayStartTime;
                }
                this.service.showToast("Applied Monday's values to all weekdays!", "success");
            });
        }

        if (ddlBatch) {
            ddlBatch.addEventListener('change', () => {
                const selectedBatch = ddlBatch.value;
                this.modalEl.querySelector('#jsPeriodGridSection').style.display = 'none';
                
                // Clear div drop
                const ddlDiv = this.modalEl.querySelector('#ddldivision');
                ddlDiv.innerHTML = '<option value="">-- Select Div --</option>';

                if (typeof fngetStd === 'function') {
                    fngetStd(selectedBatch, `#${this.modalId} #ddlclass`);
                }
            });
        }

        if (ddlClass) {
            ddlClass.addEventListener('change', () => {
                this.modalEl.querySelector('#jsPeriodGridSection').style.display = 'none';
                if (typeof fngetDivison === 'function') {
                    fngetDivison(ddlBatch.value, ddlClass.value);
                }
            });

            // Clean duplicate classes
            const observer = new MutationObserver(() => {
                observer.disconnect();
                const seen = new Set();
                const options = Array.from(ddlClass.options);
                ddlClass.innerHTML = '';
                options.forEach(opt => {
                    const key = `${opt.value.trim().toLowerCase()}||${opt.text.trim().toLowerCase()}`;
                    if (!seen.has(key)) {
                        seen.add(key);
                        ddlClass.appendChild(opt);
                    }
                });
                observer.observe(ddlClass, { childList: true });
            });
            observer.observe(ddlClass, { childList: true });
        }

        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        if (ddlDiv) {
            ddlDiv.addEventListener('change', () => {
                this.loadPeriodData();
            });
        }
    }



    async loadPeriodData() {
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        const gridSection = this.modalEl.querySelector('#jsPeriodGridSection');
        const loader = this.modalEl.querySelector('#jsPeriodLoader');

        const batch = ddlBatch.value;
        const className = ddlClass.value;
        const division = (ddlDiv && ddlDiv.value !== "0" && ddlDiv.selectedIndex >= 0) ? ddlDiv.options[ddlDiv.selectedIndex].text : "";

        if (!batch || !className || !division || ddlDiv.value === "0") {
            gridSection.style.display = 'none';
            return;
        }

        gridSection.style.display = 'none';
        loader.style.display = 'flex';

        try {
            const response = await this.service.getPeriodConfigs();
            const allConfigs = (response && response.Success) ? (response.Data || []) : [];

            // Filter existing configs for selected batch, class, and division
            this.existingConfigs = allConfigs.filter(c => 
                c.BatchCode.toLowerCase() === batch.toLowerCase() && 
                c.ClassName.toLowerCase() === className.toLowerCase() &&
                c.Division.toLowerCase() === division.toLowerCase()
            );

            // Populate form fields with saved values or fallbacks
            const hasConfig = this.existingConfigs.length > 0;
            this.days.forEach((day, idx) => {
                const saved = this.existingConfigs.find(c => c.DayName.toLowerCase() === day.toLowerCase());
                
                this.modalEl.querySelector(`#txtPeriods-${idx}`).value = saved ? saved.PeriodCount : (hasConfig ? 0 : (day === 'Sunday' ? 0 : 8));
                this.modalEl.querySelector(`#txtStartTime-${idx}`).value = saved ? saved.SchoolStartTime : (hasConfig ? "00:00" : (day === 'Sunday' ? "00:00" : "07:30"));
            });

            loader.style.display = 'none';
            gridSection.style.display = 'block';

        } catch (error) {
            console.error(error);
            loader.style.display = 'none';
            gridSection.style.display = 'block';
        }
    }

    open() {
        // Deactivate all ddlbatch and ddlclass dropdowns except the one inside this modal
        document.querySelectorAll('select[id="ddlbatch"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) {
                select.id = 'ddlbatch_inactive';
            }
        });
        document.querySelectorAll('select[id="ddlclass"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) {
                select.id = 'ddlclass_inactive';
            }
        });
        document.querySelectorAll('select[id="ddldivision"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) {
                select.id = 'ddldivision_inactive';
            }
        });

        this.modalEl.querySelector('#ddlbatch').value = '';
        this.modalEl.querySelector('#ddlclass').value = '';
        this.modalEl.querySelector('#jsPeriodGridSection').style.display = 'none';

        // Reset inputs
        this.days.forEach((day, idx) => {
            this.modalEl.querySelector(`#txtPeriods-${idx}`).value = day === 'Sunday' ? 0 : 8;
            this.modalEl.querySelector(`#txtStartTime-${idx}`).value = day === 'Sunday' ? "00:00" : "07:30";
            this.modalEl.querySelector(`#txtPeriods-${idx}`).disabled = false;
            this.modalEl.querySelector(`#txtStartTime-${idx}`).disabled = false;
        });

        // Reset display states
        this.modalEl.querySelector('#jsPeriodBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsPeriodClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsPeriodDivWrapper').style.display = 'block';
        
        this.modalEl.querySelector('#jsPeriodBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsPeriodClassText').style.display = 'none';
        this.modalEl.querySelector('#jsPeriodDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;
        this.modalEl.querySelector('#ddldivision').disabled = false;
        
        this.modalEl.querySelector('#ddldivision').innerHTML = '<option value="">-- Select Div --</option>';
        this.modalEl.querySelector('#jsPeriodGridSection').style.display = 'none';

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-clock"></i> Day Wise Period Configuration';
        this.modalEl.querySelector('#jsPeriodSaveBtn').style.display = 'block';
        this.modalEl.querySelector('#jsCopyMondayBtn').style.display = 'block';

        if (typeof fngetbatchcode === 'function') {
            fngetbatchcode(1, `#${this.modalId} #ddlbatch`);
        }

        this.modalEl.classList.add('show');
    }

    async edit(item) {
        // Deactivate all ddlbatch and ddlclass dropdowns except the one inside this modal
      
        document.querySelectorAll('select[id="ddlbatch"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) {
                select.id = 'ddlbatch_inactive';
            }
        });
        document.querySelectorAll('select[id="ddlclass"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) {
                select.id = 'ddlclass_inactive';
            }
        });
        document.querySelectorAll('select[id="ddldivision"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) {
                select.id = 'ddldivision_inactive';
            }
        });

        this.modalEl.querySelector('#jsPeriodBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsPeriodClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsPeriodDivWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsPeriodBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsPeriodClassText').style.display = 'none';
        this.modalEl.querySelector('#jsPeriodDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;
        this.modalEl.querySelector('#ddldivision').disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-edit"></i> Edit Period Configuration';
        this.modalEl.querySelector('#jsPeriodSaveBtn').style.display = 'block';
        this.modalEl.querySelector('#jsCopyMondayBtn').style.display = 'block';

        this.days.forEach((day, idx) => {
            this.modalEl.querySelector(`#txtPeriods-${idx}`).disabled = false;
            this.modalEl.querySelector(`#txtStartTime-${idx}`).disabled = false;
        });

        if (typeof fngetbatchcode === 'function') {
            fngetbatchcode(1, `#${this.modalId} #ddlbatch`);
          
            setTimeout(() => {
              
                this.modalEl.querySelector('#ddlbatch').value = item.BatchCode;

                if (typeof fngetStd === 'function') {
                  
                    fngetStd(item.BatchCode, `#${this.modalId} #ddlclass`);
                    setTimeout(() => {
                      
                        this.modalEl.querySelector('#ddlclass').value = item.ClassName;
                        if (typeof fngetDivison === 'function') {
                            fngetDivison(item.BatchCode, item.ClassName, `#${this.modalId} #ddldivision`);
                        }
                        
                        setTimeout(() => {
                          
                            const ddlDiv = this.modalEl.querySelector('#ddldivision');
                            if (ddlDiv && item.Division) {
                                const targetDiv = (item.Division || '').toString().trim().toLowerCase();
                                Array.from(ddlDiv.options).forEach(opt => {
                                    if (opt.text.trim().toLowerCase() === targetDiv) {
                                        ddlDiv.value = opt.value;
                                    }
                                });
                            }
                            this.loadPeriodData();
                        }, 400);

                    }, 400);
                }
            }, 400);
        }

        this.modalEl.classList.add('show');
    }

    async view(item) {
        // Populate static text elements
        this.modalEl.querySelector('#jsPeriodBatchText').innerHTML = item.BatchCode;
        this.modalEl.querySelector('#jsPeriodClassText').innerHTML = item.ClassName;
        this.modalEl.querySelector('#jsPeriodDivText').innerHTML = item.Division;

        // Hide select wrappers and show text labels
        this.modalEl.querySelector('#jsPeriodBatchWrapper').style.display = 'none';
        this.modalEl.querySelector('#jsPeriodClassWrapper').style.display = 'none';
        this.modalEl.querySelector('#jsPeriodDivWrapper').style.display = 'none';

        this.modalEl.querySelector('#jsPeriodBatchText').style.display = 'block';
        this.modalEl.querySelector('#jsPeriodClassText').style.display = 'block';
        this.modalEl.querySelector('#jsPeriodDivText').style.display = 'block';

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-eye"></i> View Period Configuration';
        this.modalEl.querySelector('#jsPeriodSaveBtn').style.display = 'none';
        this.modalEl.querySelector('#jsCopyMondayBtn').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').value = item.BatchCode;
        this.modalEl.querySelector('#ddlclass').value = item.ClassName;
        const ddlD = this.modalEl.querySelector('#ddldivision');
        ddlD.innerHTML = `<option value="${item.Division}">${item.Division}</option>`;
        ddlD.value = item.Division;

        this.loadPeriodData();

        // Disable inputs inside view mode
        setTimeout(() => {
            this.days.forEach((day, idx) => {
                this.modalEl.querySelector(`#txtPeriods-${idx}`).disabled = true;
                this.modalEl.querySelector(`#txtStartTime-${idx}`).disabled = true;
            });
        }, 1000);

        this.modalEl.classList.add('show');
    }

    close() {
        this.modalEl.classList.remove('show');

        // Globally restore all inactive dropdown IDs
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
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');
        const ddlDiv = this.modalEl.querySelector('#ddldivision');

        const batch = ddlBatch.value;
        const className = ddlClass.value;
        const division = (ddlDiv && ddlDiv.value !== "0" && ddlDiv.selectedIndex >= 0) ? ddlDiv.options[ddlDiv.selectedIndex].text : "";

        if (!batch) {
            this.service.showToast("Please select a Batch Code.", "error");
            return;
        }
        if (!className) {
            this.service.showToast("Please select a Class Name.", "error");
            return;
        }
        if (!division || ddlDiv.value === "0") {
            this.service.showToast("Please select a Division.", "error");
            return;
        }

        const models = [];
        let hasError = false;

        // Regex for 24-hour HH:MM format
        const timeRegex = /^([01]?\d|2[0-3]):([0-5]\d)$/;

        this.days.forEach((day, idx) => {
            if (hasError) return;

            const periods = parseInt(this.modalEl.querySelector(`#txtPeriods-${idx}`).value, 10);
            const startTimeInput = this.modalEl.querySelector(`#txtStartTime-${idx}`);
            const startTime = startTimeInput.value ? startTimeInput.value.trim() : "";

            // Validate start time if periods count is greater than 0
            if (!isNaN(periods) && periods > 0) {
                if (!startTime) {
                    this.service.showToast(`Please enter School Start Time for ${day}.`, "error");
                    startTimeInput.focus();
                    hasError = true;
                    return;
                }
                if (!timeRegex.test(startTime)) {
                    this.service.showToast(`Invalid start time format for ${day}. Please use 24-hour HH:MM format (e.g., 07:30, 14:45).`, "error");
                    startTimeInput.focus();
                    hasError = true;
                    return;
                }
            } else {
                // If period count is 0, start time can be 00:00 or empty, but if provided it must be in valid HH:MM format
                if (startTime && !timeRegex.test(startTime)) {
                    this.service.showToast(`Invalid start time format for ${day}. Please use 24-hour HH:MM format (e.g., 00:00).`, "error");
                    startTimeInput.focus();
                    hasError = true;
                    return;
                }
            }

            models.push({
                ID: 0,
                BatchCode: batch,
                ClassName: className,
                Division: division,
                DayNo: idx + 1,
                DayName: day,
                PeriodCount: isNaN(periods) ? (day === 'Sunday' ? 0 : 8) : periods,
                SchoolStartTime: startTime || "00:00"
            });
        });

        if (hasError) return;

        const saveBtn = this.modalEl.querySelector('#jsPeriodSaveBtn');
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
            saveBtn.innerHTML = 'Save Configurations';
        }
    }
}

window.PeriodConfigModal = PeriodConfigModal;
