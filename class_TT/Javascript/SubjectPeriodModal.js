/**
 * SubjectPeriodModal - Manages Class Subject Wise Period Duration configuration.
 */
class SubjectPeriodModal {
    constructor(options = {}) {
        this.modalId = 'subjectPeriodModal';
        this.service = options.service || null;
        this.onSave = options.onSave || null;
        this.subjects = [];
        this.existingConfigs = [];
        this.modalEl = null;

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
                    <h3><i class="fas fa-hourglass-half"></i> Subject Wise Period Durations</h3>
                    <button type="button" class="tt-modal-close" id="jsDurationModalCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body" style="padding-top: 15px; max-height: 70vh; overflow-y: auto;">
                    
                    <div class="tt-modal-row-grid" style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 12px; margin-bottom: 20px;">
                        <div class="form-group">
                            <label for="ddlbatch">Batch Code</label>
                            <div class="form-control-wrapper" id="jsDurationBatchWrapper">
                                <select id="ddlbatch" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Batch --</option>
                                </select>
                                <i class="fas fa-graduation-cap"></i>
                            </div>
                            <div id="jsDurationBatchText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px; font-size: 14px;"></div>
                        </div>

                        <div class="form-group">
                            <label for="ddlclass">Class Name</label>
                            <div class="form-control-wrapper" id="jsDurationClassWrapper">
                                <select id="ddlclass" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Class --</option>
                                </select>
                                <i class="fas fa-school"></i>
                            </div>
                            <div id="jsDurationClassText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px; font-size: 14px;"></div>
                        </div>

                        <div class="form-group">
                            <label for="ddldivision">DIVISION</label>
                            <div class="form-control-wrapper" id="jsDurationDivWrapper">
                                <select id="ddldivision" class="form-control" required style="padding-left: 42px;">
                                    <option value="">-- Select Div --</option>
                                </select>
                                <i class="fas fa-layer-group"></i>
                            </div>
                            <div id="jsDurationDivText" style="display: none; font-weight: 600; color: #1e293b; padding-top: 6px; font-size: 14px;"></div>
                        </div>
                    </div>

                    <!-- Global Duration Level Setup -->
                    <div id="jsGlobalDurationSection" style="display: none; background: #e0e7ff; border: 1px solid #c7d2fe; padding: 12px 16px; border-radius: 8px; margin-bottom: 20px;">
                        <div style="display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px;">
                            <div>
                                <h4 style="margin: 0; color: #312e81; font-weight: 700; font-size: 13px;">Default Period Duration (Header Level)</h4>
                                <p style="margin: 3px 0 0 0; color: #4338ca; font-size: 11px;">Applies base rule automatically to all subjects unless customized.</p>
                            </div>
                            <div style="display: flex; gap: 8px; align-items: center;">
                                <div class="form-control-wrapper" style="margin-bottom: 0; width: 85px;">
                                    <input type="number" id="txtDefaultDuration" class="form-control" min="5" max="300" value="40" style="padding-left: 32px; height: 36px !important; line-height: 36px !important; font-weight: 700; color: #312e81;" />
                                    <i class="fas fa-clock" style="left: 10px; top: 12px; font-size: 11px; color: #4338ca;"></i>
                                </div>
                                <button type="button" id="jsApplyAllDurationBtn" class="btn-tt btn-tt-primary" style="margin: 0; padding: 8px 12px; font-size: 11px; font-weight: 700; background: #4f46e5;">
                                    <i class="fas fa-copy"></i> Apply to All
                                </button>
                            </div>
                        </div>
                    </div>

                    <!-- Subject Durations Grid -->
                    <div id="jsDurationGridSection" style="display: none;">
                        <div style="border-bottom: 2px solid #e2e8f0; padding-bottom: 8px; margin-bottom: 15px;">
                            <span style="font-weight: 700; color: #1e293b; font-size: 14px;">
                                <i class="fas fa-cubes" style="color: #6366f1; margin-right: 6px;"></i> Subject Wise Overrides
                            </span>
                        </div>

                        <!-- Grid Header -->
                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px; padding: 10px 14px; background: #f1f5f9; border-radius: 6px; font-weight: 700; font-size: 11px; color: #475569; text-transform: uppercase; margin-bottom: 8px;">
                            <div>Subject Name</div>
                            <div>Duration (Minutes)</div>
                        </div>

                        <!-- Subjects Inputs Container -->
                        <div id="jsDurationSubjectsContainer" style="display: flex; flex-direction: column; gap: 8px;">
                            <!-- Dynamically loaded -->
                        </div>
                    </div>

                    <!-- Loader -->
                    <div id="jsDurationLoader" style="display: none; flex-direction: column; align-items: center; justify-content: center; padding: 30px 10px; gap: 10px;">
                        <div class="spinner" style="border: 3px solid #f3f3f3; border-top: 3px solid #6366f1; border-radius: 50%; width: 28px; height: 28px; animation: spin 1s linear infinite;"></div>
                        <span style="font-size: 13px; color: #64748b; font-weight: 500;">Loading subject data...</span>
                    </div>

                    <!-- Empty State -->
                    <div id="jsDurationEmptySection" style="display: none; text-align: center; padding: 30px 10px; color: #64748b; font-size: 13px;">
                        <i class="fas fa-folder-open" style="font-size: 24px; color: #cbd5e1; margin-bottom: 8px; display: block;"></i>
                        No subjects mapped to this class. Please register subjects first.
                    </div>

                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsDurationCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top: 0;">Cancel</button>
                    <button type="button" id="jsDurationSaveBtn" class="btn-tt btn-tt-primary" style="margin-top: 0;">Save Durations</button>
                </div>
            </div>
        `;

        document.body.appendChild(overlay);
        this.modalEl = overlay;

        this.bindEvents();
    }

    bindEvents() {
        const closeBtn = this.modalEl.querySelector('#jsDurationModalCloseBtn');
        const cancelBtn = this.modalEl.querySelector('#jsDurationCancelBtn');
        const saveBtn = this.modalEl.querySelector('#jsDurationSaveBtn');
        const applyAllBtn = this.modalEl.querySelector('#jsApplyAllDurationBtn');
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');

        if (closeBtn) closeBtn.addEventListener('click', () => this.close());
        if (cancelBtn) cancelBtn.addEventListener('click', () => this.close());
        if (saveBtn) saveBtn.addEventListener('click', () => this.handleSave());

        if (applyAllBtn) {
            applyAllBtn.addEventListener('click', () => {
                const defaultVal = parseInt(this.modalEl.querySelector('#txtDefaultDuration').value, 10) || 40;
                this.modalEl.querySelectorAll('.js-subject-duration-input').forEach(input => {
                    input.value = defaultVal;
                });
                this.service.showToast(`Applied ${defaultVal} minutes base duration to all subjects!`, "success");
            });
        }

        if (ddlBatch) {
            ddlBatch.addEventListener('change', () => {
                const selectedBatch = ddlBatch.value;
                this.modalEl.querySelector('#jsGlobalDurationSection').style.display = 'none';
                this.modalEl.querySelector('#jsDurationGridSection').style.display = 'none';
                this.modalEl.querySelector('#jsDurationEmptySection').style.display = 'none';
                
                const ddlDiv = this.modalEl.querySelector('#ddldivision');
                ddlDiv.innerHTML = '<option value="">-- Select Div --</option>';

                if (typeof fngetStd === 'function') {
                    fngetStd(selectedBatch, `#${this.modalId} #ddlclass`);
                }
            });
        }

        if (ddlClass) {
            ddlClass.addEventListener('change', () => {
                this.modalEl.querySelector('#jsGlobalDurationSection').style.display = 'none';
                this.modalEl.querySelector('#jsDurationGridSection').style.display = 'none';
                this.modalEl.querySelector('#jsDurationEmptySection').style.display = 'none';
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
                this.loadSubjectGrid();
            });
        }
    }



    async loadSubjectGrid() {
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');
        const ddlDiv = this.modalEl.querySelector('#ddldivision');

        const globalSection = this.modalEl.querySelector('#jsGlobalDurationSection');
        const gridSection = this.modalEl.querySelector('#jsDurationGridSection');
        const emptySection = this.modalEl.querySelector('#jsDurationEmptySection');
        const loader = this.modalEl.querySelector('#jsDurationLoader');
        const container = this.modalEl.querySelector('#jsDurationSubjectsContainer');

        const batch = ddlBatch.value;
        const className = ddlClass.value;
        const division = (ddlDiv && ddlDiv.value !== "0" && ddlDiv.selectedIndex >= 0) ? ddlDiv.options[ddlDiv.selectedIndex].text : "";

        if (!batch || !className || !division || ddlDiv.value === "0") {
            globalSection.style.display = 'none';
            gridSection.style.display = 'none';
            emptySection.style.display = 'none';
            return;
        }

        globalSection.style.display = 'none';
        gridSection.style.display = 'none';
        emptySection.style.display = 'none';
        loader.style.display = 'flex';

        try {
            // Load strictly mapped subjects dynamically from back-end aggregation using the correct Division
            const subResponse = await this.service.getMappedSubjectsForClass(batch, className, division);
            this.subjects = (subResponse && subResponse.Success) ? (subResponse.Data || []) : [];

            if (this.subjects.length === 0) {
                loader.style.display = 'none';
                emptySection.style.display = 'block';
                return;
            }

            // Load existing configurations
            const durationResponse = await this.service.getSubjectPeriods();
            const allDurations = (durationResponse && durationResponse.Success) ? (durationResponse.Data || []) : [];
            this.existingConfigs = allDurations.filter(p => 
                p.BatchCode.toLowerCase() === batch.toLowerCase() && 
                p.ClassName.toLowerCase() === className.toLowerCase() &&
                p.Division.toLowerCase() === division.toLowerCase()
            );

            // Render subjects grid
            container.innerHTML = this.subjects.map(sub => {
                const saved = this.existingConfigs.find(c => c.SubjectID === sub.ID);
                const val = saved ? saved.PeriodDuration : 40;
                return `
                    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px; align-items: center; background: #f8fafc; border: 1px solid #e2e8f0; padding: 8px 12px; border-radius: 8px;">
                        <span style="font-weight: 700; color: #334155; font-size: 13px;">${sub.SubjectName}</span>
                        <div class="form-control-wrapper" style="margin-bottom: 0;">
                            <input type="number" id="txtDuration-${sub.ID}" class="form-control js-subject-duration-input" data-subject-id="${sub.ID}" min="5" max="300" value="${val}" style="padding-left: 36px; height: 36px !important; line-height: 36px !important;" />
                            <i class="fas fa-hourglass-half" style="left: 12px; top: 12px; font-size: 12px; color: #64748b;"></i>
                        </div>
                    </div>
                `;
            }).join('');

            loader.style.display = 'none';
            globalSection.style.display = 'block';
            gridSection.style.display = 'block';

        } catch (error) {
            console.error(error);
            loader.style.display = 'none';
            emptySection.style.display = 'block';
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
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        if (ddlDiv) {
            ddlDiv.innerHTML = '<option value="">-- Select Div --</option>';
            ddlDiv.disabled = false;
        }
        
        this.modalEl.querySelector('#jsGlobalDurationSection').style.display = 'none';
        this.modalEl.querySelector('#jsDurationGridSection').style.display = 'none';
        this.modalEl.querySelector('#jsDurationEmptySection').style.display = 'none';

        this.modalEl.querySelector('#jsDurationBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDurationClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDurationDivWrapper').style.display = 'block';
        
        this.modalEl.querySelector('#jsDurationBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsDurationClassText').style.display = 'none';
        this.modalEl.querySelector('#jsDurationDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-hourglass-half"></i> Subject Wise Period Durations';
        this.modalEl.querySelector('#jsDurationSaveBtn').style.display = 'block';
        this.modalEl.querySelector('#jsGlobalDurationSection').style.display = 'none';

        if (typeof fngetbatchcode === 'function') {
            fngetbatchcode(1);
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

        this.modalEl.querySelector('#jsDurationBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDurationClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDurationDivWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsDurationBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsDurationClassText').style.display = 'none';
        this.modalEl.querySelector('#jsDurationDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        if (ddlDiv) ddlDiv.disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-edit"></i> Edit Subject Durations';
        this.modalEl.querySelector('#jsDurationSaveBtn').style.display = 'block';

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
                            this.loadSubjectGrid();
                        }, 400);

                    }, 400);
                }
            }, 400);
        }

        this.modalEl.classList.add('show');
    }

    async view(item) {
        // Populate static text elements
        this.modalEl.querySelector('#jsDurationBatchText').innerHTML = item.BatchCode;
        this.modalEl.querySelector('#jsDurationClassText').innerHTML = item.ClassName;
        this.modalEl.querySelector('#jsDurationDivText').innerHTML = item.Division;

        // Hide select wrappers and show text labels
        this.modalEl.querySelector('#jsDurationBatchWrapper').style.display = 'none';
        this.modalEl.querySelector('#jsDurationClassWrapper').style.display = 'none';
        this.modalEl.querySelector('#jsDurationDivWrapper').style.display = 'none';

        this.modalEl.querySelector('#jsDurationBatchText').style.display = 'block';
        this.modalEl.querySelector('#jsDurationClassText').style.display = 'block';
        this.modalEl.querySelector('#jsDurationDivText').style.display = 'block';

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-eye"></i> View Subject Durations';
        this.modalEl.querySelector('#jsDurationSaveBtn').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').value = item.BatchCode;
        this.modalEl.querySelector('#ddlclass').value = item.ClassName;
        const ddlD = this.modalEl.querySelector('#ddldivision');
        if (ddlD) {
            ddlD.innerHTML = `<option value="${item.Division}">${item.Division}</option>`;
            ddlD.value = item.Division;
        }
        this.loadSubjectGrid();

        // Disable inputs inside view mode
        setTimeout(() => {
            this.modalEl.querySelectorAll('.js-subject-duration-input').forEach(input => {
                input.disabled = true;
            });
            this.modalEl.querySelector('#txtDefaultDuration').disabled = true;
            this.modalEl.querySelector('#jsApplyAllDurationBtn').disabled = true;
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
        let valid = true;

        this.subjects.forEach(sub => {
            const input = this.modalEl.querySelector(`#txtDuration-${sub.ID}`);
            if (!input) return;

            const duration = parseInt(input.value, 10);
            if (isNaN(duration) || duration <= 0) {
                valid = false;
                this.service.showToast(`Please enter a valid duration for ${sub.SubjectName}.`, "error");
                return;
            }

            models.push({
                ID: 0,
                BatchCode: batch,
                ClassName: className,
                Division: division,
                SubjectID: sub.ID,
                PeriodDuration: duration
            });
        });

        if (!valid) return;

        const saveBtn = this.modalEl.querySelector('#jsDurationSaveBtn');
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
            saveBtn.innerHTML = 'Save Durations';
        }
    }
}

window.SubjectPeriodModal = SubjectPeriodModal;
