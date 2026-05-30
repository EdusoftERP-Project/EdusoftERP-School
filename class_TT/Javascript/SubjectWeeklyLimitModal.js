class SubjectWeeklyLimitModal {
    constructor(options = {}) {
        this.service = options.service;
        this.onSave = options.onSave || null;
        this.modalId = 'subjectWeeklyLimitModal';
        this.modalEl = null;
        this.subjects = [];
        this.existingConfigs = [];
        this.init();
    }

    init() {
        if (document.getElementById(this.modalId)) {
            document.getElementById(this.modalId).remove();
        }

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 650px;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-list-ol"></i> Subject Weekly Lecture Limit</h3>
                    <button type="button" class="tt-modal-close" id="jsLimitModalCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body">
                    
                    <!-- Context Selection Header -->
                    <div style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 16px; margin-bottom: 24px; padding-bottom: 16px; border-bottom: 1px solid #e2e8f0;">
                        
                        <div id="jsLimitBatchWrapper">
                            <label class="tt-form-label">BATCH CODE</label>
                            <div class="form-control-wrapper">
                                <select id="ddlbatch" class="form-control" style="padding-left: 36px;">
                                    <option value="">-- SELECT BATCH --</option>
                                </select>
                                <i class="fas fa-graduation-cap"></i>
                            </div>
                        </div>
                        <div id="jsLimitBatchText" style="display: none;">
                            <label class="tt-form-label">BATCH CODE</label>
                            <div style="font-weight: 600; color: #1e293b; padding: 8px 0;"></div>
                        </div>

                        <div id="jsLimitClassWrapper">
                            <label class="tt-form-label">CLASS NAME</label>
                            <div class="form-control-wrapper">
                                <select id="ddlclass" class="form-control" style="padding-left: 36px;">
                                    <option value="">-- SELECT CLASS --</option>
                                </select>
                                <i class="fas fa-school"></i>
                            </div>
                        </div>
                        <div id="jsLimitClassText" style="display: none;">
                            <label class="tt-form-label">CLASS NAME</label>
                            <div style="font-weight: 600; color: #1e293b; padding: 8px 0;"></div>
                        </div>

                        <div id="jsLimitDivWrapper">
                            <label class="tt-form-label">DIVISION</label>
                            <div class="form-control-wrapper">
                                <select id="ddldivision" class="form-control" style="padding-left: 36px;">
                                    <option value="">-- SELECT DIV --</option>
                                </select>
                                <i class="fas fa-layer-group"></i>
                            </div>
                        </div>
                        <div id="jsLimitDivText" style="display: none;">
                            <label class="tt-form-label">DIVISION</label>
                            <div style="font-weight: 600; color: #1e293b; padding: 8px 0;"></div>
                        </div>
                    </div>

                    <!-- Global Limit Level Setup -->
                    <div id="jsGlobalLimitSection" style="display: none; background: #e0e7ff; border: 1px solid #c7d2fe; padding: 12px 16px; border-radius: 8px; margin-bottom: 20px;">
                        <div style="display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px;">
                            <div>
                                <h4 style="margin: 0; color: #312e81; font-weight: 700; font-size: 13px;">Default Weekly Lecture Limit</h4>
                                <p style="margin: 3px 0 0 0; color: #4338ca; font-size: 11px;">Applies base limit automatically to all subjects unless customized.</p>
                            </div>
                            <div style="display: flex; gap: 8px; align-items: center;">
                                <div class="form-control-wrapper" style="margin-bottom: 0; width: 85px;">
                                    <input type="number" id="txtDefaultLimit" class="form-control" min="1" max="50" value="5" style="padding-left: 32px; height: 36px !important; line-height: 36px !important; font-weight: 700; color: #312e81;" />
                                    <i class="fas fa-hashtag" style="left: 10px; top: 12px; font-size: 11px; color: #4338ca;"></i>
                                </div>
                                <button type="button" id="jsApplyAllLimitBtn" class="btn-tt btn-tt-primary" style="margin: 0; padding: 8px 12px; font-size: 11px; font-weight: 700; background: #4f46e5;">
                                    <i class="fas fa-copy"></i> Apply to All
                                </button>
                            </div>
                        </div>
                    </div>

                    <!-- Limits Grid -->
                    <div id="jsLimitGridSection" style="display: none;">
                        <div style="border-bottom: 2px solid #e2e8f0; padding-bottom: 8px; margin-bottom: 15px;">
                            <span style="font-weight: 700; color: #1e293b; font-size: 14px;">
                                <i class="fas fa-cubes" style="color: #6366f1; margin-right: 6px;"></i> Subject Wise Limits
                            </span>
                        </div>

                        <!-- Grid Header -->
                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px; padding: 10px 14px; background: #f1f5f9; border-radius: 6px; font-weight: 700; font-size: 11px; color: #475569; text-transform: uppercase; margin-bottom: 8px;">
                            <div>Subject Name</div>
                            <div>Max Lectures / Week</div>
                        </div>

                        <!-- Subjects Inputs Container -->
                        <div id="jsLimitSubjectsContainer" style="display: flex; flex-direction: column; gap: 8px;">
                            <!-- Dynamically loaded -->
                        </div>
                    </div>

                    <!-- Loader -->
                    <div id="jsLimitLoader" style="display: none; flex-direction: column; align-items: center; justify-content: center; padding: 30px 10px; gap: 10px;">
                        <div class="spinner" style="border: 3px solid #f3f3f3; border-top: 3px solid #6366f1; border-radius: 50%; width: 28px; height: 28px; animation: spin 1s linear infinite;"></div>
                        <span style="font-size: 13px; color: #64748b; font-weight: 500;">Loading subject data...</span>
                    </div>

                    <!-- Empty State -->
                    <div id="jsLimitEmptySection" style="display: none; text-align: center; padding: 30px 10px; color: #64748b; font-size: 13px;">
                        <i class="fas fa-folder-open" style="font-size: 24px; color: #cbd5e1; margin-bottom: 8px; display: block;"></i>
                        No subjects mapped to this class. Please register subjects first.
                    </div>

                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsLimitCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top: 0;">Cancel</button>
                    <button type="button" id="jsLimitSaveBtn" class="btn-tt btn-tt-primary" style="margin-top: 0;">Save Limits</button>
                </div>
            </div>
        `;

        document.body.appendChild(overlay);
        this.modalEl = overlay;

        this.bindEvents();
    }

    bindEvents() {
        const closeBtn = this.modalEl.querySelector('#jsLimitModalCloseBtn');
        const cancelBtn = this.modalEl.querySelector('#jsLimitCancelBtn');
        const saveBtn = this.modalEl.querySelector('#jsLimitSaveBtn');
        const applyAllBtn = this.modalEl.querySelector('#jsApplyAllLimitBtn');
        const ddlBatch = this.modalEl.querySelector('#ddlbatch');
        const ddlClass = this.modalEl.querySelector('#ddlclass');

        if (closeBtn) closeBtn.addEventListener('click', () => this.close());
        if (cancelBtn) cancelBtn.addEventListener('click', () => this.close());
        if (saveBtn) saveBtn.addEventListener('click', () => this.handleSave());

        if (applyAllBtn) {
            applyAllBtn.addEventListener('click', () => {
                const defaultVal = parseInt(this.modalEl.querySelector('#txtDefaultLimit').value, 10) || 5;
                this.modalEl.querySelectorAll('.js-subject-limit-input').forEach(input => {
                    input.value = defaultVal;
                });
                this.service.showToast(`Applied ${defaultVal} maximum lectures to all subjects!`, "success");
            });
        }

        if (ddlBatch) {
            ddlBatch.addEventListener('change', () => {
                const selectedBatch = ddlBatch.value;
                this.modalEl.querySelector('#jsGlobalLimitSection').style.display = 'none';
                this.modalEl.querySelector('#jsLimitGridSection').style.display = 'none';
                this.modalEl.querySelector('#jsLimitEmptySection').style.display = 'none';
                
                const ddlDiv = this.modalEl.querySelector('#ddldivision');
                ddlDiv.innerHTML = '<option value="">-- Select Div --</option>';

                if (typeof fngetStd === 'function') {
                    fngetStd(selectedBatch, `#${this.modalId} #ddlclass`);
                }
            });
        }

        if (ddlClass) {
            ddlClass.addEventListener('change', () => {
                this.modalEl.querySelector('#jsGlobalLimitSection').style.display = 'none';
                this.modalEl.querySelector('#jsLimitGridSection').style.display = 'none';
                this.modalEl.querySelector('#jsLimitEmptySection').style.display = 'none';
                if (typeof fngetDivison === 'function') {
                    fngetDivison(ddlBatch.value, ddlClass.value);
                }
            });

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

        const globalSection = this.modalEl.querySelector('#jsGlobalLimitSection');
        const gridSection = this.modalEl.querySelector('#jsLimitGridSection');
        const emptySection = this.modalEl.querySelector('#jsLimitEmptySection');
        const loader = this.modalEl.querySelector('#jsLimitLoader');
        const container = this.modalEl.querySelector('#jsLimitSubjectsContainer');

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
            // Load limits for class dynamically from back-end aggregation
            const subResponse = await this.service.getSubjectWeeklyLimits(batch, className, division);
            this.subjects = (subResponse && subResponse.Success) ? (subResponse.Data || []) : [];

            if (this.subjects.length === 0) {
                loader.style.display = 'none';
                emptySection.style.display = 'block';
                return;
            }

            // Render subjects grid
            container.innerHTML = this.subjects.map(sub => {
                const val = sub.MaxLecturesPerWeek > 0 ? sub.MaxLecturesPerWeek : 5;
                return `
                    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px; align-items: center; background: #f8fafc; border: 1px solid #e2e8f0; padding: 8px 12px; border-radius: 8px;">
                        <span style="font-weight: 700; color: #334155; font-size: 13px;">${sub.SubjectName}</span>
                        <div class="form-control-wrapper" style="margin-bottom: 0;">
                            <input type="number" id="txtLimit-${sub.SubjectID}" class="form-control js-subject-limit-input" data-subject-id="${sub.SubjectID}" min="1" max="50" value="${val}" style="padding-left: 36px; height: 36px !important; line-height: 36px !important;" />
                            <i class="fas fa-list-ol" style="left: 12px; top: 12px; font-size: 12px; color: #64748b;"></i>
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
        // Deactivate all ddlbatch, ddlclass, ddldivision dropdowns except the one inside this modal
        document.querySelectorAll('select[id="ddlbatch"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlbatch_inactive';
        });
        document.querySelectorAll('select[id="ddlclass"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlclass_inactive';
        });
        document.querySelectorAll('select[id="ddldivision"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddldivision_inactive';
        });

        this.modalEl.querySelector('#ddlbatch').value = '';
        this.modalEl.querySelector('#ddlclass').value = '';
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        if (ddlDiv) {
            ddlDiv.innerHTML = '<option value="">-- Select Div --</option>';
            ddlDiv.disabled = false;
        }
        
        this.modalEl.querySelector('#jsGlobalLimitSection').style.display = 'none';
        this.modalEl.querySelector('#jsLimitGridSection').style.display = 'none';
        this.modalEl.querySelector('#jsLimitEmptySection').style.display = 'none';

        this.modalEl.querySelector('#jsLimitBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsLimitClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsLimitDivWrapper').style.display = 'block';
        
        this.modalEl.querySelector('#jsLimitBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsLimitClassText').style.display = 'none';
        this.modalEl.querySelector('#jsLimitDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-list-ol"></i> Subject Weekly Lecture Limit';
        this.modalEl.querySelector('#jsLimitSaveBtn').style.display = 'block';
        this.modalEl.querySelector('#jsGlobalLimitSection').style.display = 'none';

        if (typeof fngetbatchcode === 'function') {
            fngetbatchcode(1);
        }

        this.modalEl.classList.add('show');
    }

    async edit(item) {
        document.querySelectorAll('select[id="ddlbatch"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlbatch_inactive';
        });
        document.querySelectorAll('select[id="ddlclass"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddlclass_inactive';
        });
        document.querySelectorAll('select[id="ddldivision"]').forEach(select => {
            if (select.closest('.tt-modal-overlay') !== this.modalEl) select.id = 'ddldivision_inactive';
        });

        this.modalEl.querySelector('#jsLimitBatchWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsLimitClassWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsLimitDivWrapper').style.display = 'block';
        this.modalEl.querySelector('#jsLimitBatchText').style.display = 'none';
        this.modalEl.querySelector('#jsLimitClassText').style.display = 'none';
        this.modalEl.querySelector('#jsLimitDivText').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').disabled = false;
        this.modalEl.querySelector('#ddlclass').disabled = false;
        const ddlDiv = this.modalEl.querySelector('#ddldivision');
        if (ddlDiv) ddlDiv.disabled = false;

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-edit"></i> Edit Weekly Limits';
        this.modalEl.querySelector('#jsLimitSaveBtn').style.display = 'block';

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
        this.modalEl.querySelector('#jsLimitBatchText').innerHTML = item.BatchCode;
        this.modalEl.querySelector('#jsLimitClassText').innerHTML = item.ClassName;
        this.modalEl.querySelector('#jsLimitDivText').innerHTML = item.Division;

        this.modalEl.querySelector('#jsLimitBatchWrapper').style.display = 'none';
        this.modalEl.querySelector('#jsLimitClassWrapper').style.display = 'none';
        this.modalEl.querySelector('#jsLimitDivWrapper').style.display = 'none';

        this.modalEl.querySelector('#jsLimitBatchText').style.display = 'block';
        this.modalEl.querySelector('#jsLimitClassText').style.display = 'block';
        this.modalEl.querySelector('#jsLimitDivText').style.display = 'block';

        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-eye"></i> View Weekly Limits';
        this.modalEl.querySelector('#jsLimitSaveBtn').style.display = 'none';

        this.modalEl.querySelector('#ddlbatch').value = item.BatchCode;
        this.modalEl.querySelector('#ddlclass').value = item.ClassName;
        const ddlD = this.modalEl.querySelector('#ddldivision');
        if (ddlD) {
            ddlD.innerHTML = `<option value="${item.Division}">${item.Division}</option>`;
            ddlD.value = item.Division;
        }
        this.loadSubjectGrid();

        setTimeout(() => {
            this.modalEl.querySelectorAll('.js-subject-limit-input').forEach(input => {
                input.disabled = true;
            });
            this.modalEl.querySelector('#txtDefaultLimit').disabled = true;
            this.modalEl.querySelector('#jsApplyAllLimitBtn').disabled = true;
        }, 1000);

        this.modalEl.classList.add('show');
    }

    close() {
        this.modalEl.classList.remove('show');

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
            const input = this.modalEl.querySelector(`#txtLimit-${sub.SubjectID}`);
            if (!input) return;

            const limit = parseInt(input.value, 10);
            if (isNaN(limit) || limit <= 0) {
                valid = false;
                this.service.showToast(`Please enter a valid weekly limit for ${sub.SubjectName}.`, "error");
                return;
            }

            models.push({
                ID: 0,
                BatchCode: batch,
                ClassName: className,
                Division: division,
                SubjectID: sub.SubjectID,
                MaxLecturesPerWeek: limit
            });
        });

        if (!valid) return;

        const saveBtn = this.modalEl.querySelector('#jsLimitSaveBtn');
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
            saveBtn.innerHTML = 'Save Limits';
        }
    }
}

window.SubjectWeeklyLimitModal = SubjectWeeklyLimitModal;
