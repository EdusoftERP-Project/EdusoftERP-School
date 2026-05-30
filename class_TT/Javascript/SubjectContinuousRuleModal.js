class SubjectContinuousRuleModal {
    constructor(options = {}) {
        this.service = options.service;
        this.onSave = options.onSave || null;
        this.modalId = 'subjectContinuousRuleModal';
        this.modalEl = null;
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
            <div class="tt-modal-container" style="max-width: 650px; width: 90%;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-link"></i> Continuous Lecture Rule</h3>
                    <button type="button" class="tt-modal-close" id="jsContCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body">
                    <!-- Context Selector row identical to others -->
                    <div style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 16px; margin-bottom: 24px; padding-bottom: 16px; border-bottom: 1px solid #e2e8f0;">
                        <div id="jsContBatchWrapper">
                            <label class="tt-form-label">BATCH</label>
                            <div class="form-control-wrapper">
                                <select id="ddlbatch" class="form-control" style="padding-left: 36px;"><option value="">-- SELECT --</option></select>
                                <i class="fas fa-graduation-cap"></i>
                            </div>
                        </div>
                        <div id="jsContClassWrapper">
                            <label class="tt-form-label">CLASS</label>
                            <div class="form-control-wrapper">
                                <select id="ddlclass" class="form-control" style="padding-left: 36px;"><option value="">-- SELECT --</option></select>
                                <i class="fas fa-school"></i>
                            </div>
                        </div>
                        <div id="jsContDivWrapper">
                            <label class="tt-form-label">DIVISION</label>
                            <div class="form-control-wrapper">
                                <select id="ddldivision" class="form-control" style="padding-left: 36px;"><option value="">-- SELECT --</option></select>
                                <i class="fas fa-layer-group"></i>
                            </div>
                        </div>
                    </div>

                    <div id="jsContHint" style="background: #eff6ff; border: 1px solid #bfdbfe; color: #1e40af; padding: 10px; border-radius: 6px; font-size: 12px; margin-bottom: 16px; display: none; display: flex; align-items: start; gap: 8px;">
                        <i class="fas fa-info-circle" style="margin-top: 2px;"></i>
                        <div>Only subjects having more than 1 lecture in a day (configured in Daywise tab) will appear here.</div>
                    </div>

                    <div id="jsContGrid" style="display: none;">
                         <div class="table-responsive" style="border: 1px solid #e2e8f0; border-radius: 8px; overflow: hidden;">
                            <table style="width: 100%; border-collapse: collapse; font-size: 13px;">
                                <thead style="background: #f8fafc; border-bottom: 2px solid #e2e8f0; text-align: left;">
                                    <tr>
                                        <th style="padding: 12px 16px; font-weight: 700; color: #475569;">Subject Name</th>
                                        <th style="padding: 12px 16px; font-weight: 700; color: #475569; width: 220px;">Lecture Rule</th>
                                    </tr>
                                </thead>
                                <tbody id="jsContTbody"></tbody>
                            </table>
                        </div>
                    </div>

                    <div id="jsContLoader" style="display: none; flex-direction: column; align-items: center; padding: 30px 10px; gap: 10px;">
                        <div class="spinner" style="border: 3px solid #f3f3f3; border-top: 3px solid #4f46e5; border-radius: 50%; width: 28px; height: 28px; animation: spin 1s linear infinite;"></div>
                        <span style="font-size: 13px; color: #64748b;">Loading applicable subjects...</span>
                    </div>

                    <div id="jsContEmpty" style="display: none; text-align: center; padding: 30px 10px; color: #64748b; font-size: 13px; background: #f8fafc; border-radius: 8px;">
                        <i class="fas fa-folder-open" style="font-size: 24px; color: #cbd5e1; margin-bottom: 8px; display: block;"></i>
                        No multi-lecture subjects found for this division yet.
                    </div>
                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsContCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top: 0;">Cancel</button>
                    <button type="button" id="jsContSaveBtn" class="btn-tt btn-tt-primary" style="margin-top: 0; background: #4f46e5;">Save Rules</button>
                </div>
            </div>
        `;

        document.body.appendChild(overlay);
        this.modalEl = overlay;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsContCloseBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsContCancelBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsContSaveBtn').addEventListener('click', () => this.handleSave());

        const ddlB = this.modalEl.querySelector('#ddlbatch');
        const ddlC = this.modalEl.querySelector('#ddlclass');
        const ddlD = this.modalEl.querySelector('#ddldivision');

        ddlB.addEventListener('change', () => {
            ddlD.innerHTML = '<option value="">-- SELECT --</option>';
            this.hideGrid();
            if (typeof fngetStd === 'function') fngetStd(ddlB.value, `#${this.modalId} #ddlclass`);
        });

        ddlC.addEventListener('change', () => {
            this.hideGrid();
            if (typeof fngetDivison === 'function') fngetDivison(ddlB.value, ddlC.value);
        });

        ddlD.addEventListener('change', () => this.loadRules());

        // Deduplicate observer for dynamic classes
        const observer = new MutationObserver(() => {
            observer.disconnect();
            const seen = new Set();
            const opts = Array.from(ddlC.options);
            ddlC.innerHTML = '';
            opts.forEach(o => {
                const key = `${o.value}||${o.text}`;
                if (!seen.has(key)) { seen.add(key); ddlC.appendChild(o); }
            });
            observer.observe(ddlC, { childList: true });
        });
        observer.observe(ddlC, { childList: true });
    }

    hideGrid() {
        this.modalEl.querySelector('#jsContGrid').style.display = 'none';
        this.modalEl.querySelector('#jsContEmpty').style.display = 'none';
        this.modalEl.querySelector('#jsContHint').style.display = 'none';
    }

    async loadRules() {
        const b = this.modalEl.querySelector('#ddlbatch').value;
        const c = this.modalEl.querySelector('#ddlclass').value;
        const selD = this.modalEl.querySelector('#ddldivision');
        const d = (selD && selD.value !== "0" && selD.selectedIndex >= 0) ? selD.options[selD.selectedIndex].text : "";

        if (!b || !c || !d || selD.value === "0") { this.hideGrid(); return; }

        this.hideGrid();
        this.modalEl.querySelector('#jsContLoader').style.display = 'flex';

        try {
            const r = await this.service.getSubjectContinuousRules(b, c, d);
            const list = (r && r.Success) ? (r.Data || []) : [];

            this.modalEl.querySelector('#jsContLoader').style.display = 'none';

            if (!list.length) {
                this.modalEl.querySelector('#jsContEmpty').style.display = 'block';
                return;
            }

            const tbody = this.modalEl.querySelector('#jsContTbody');
            tbody.innerHTML = list.map((item, i) => {
                const bg = i % 2 === 0 ? '#ffffff' : '#f9fafb';
                return `
                    <tr style="background: ${bg}; border-bottom: 1px solid #f1f5f9;" data-subid="${item.SubjectId}">
                        <td style="padding: 12px 16px; font-weight: 600; color: #1e293b;">
                            ${item.SubjectName}
                        </td>
                        <td style="padding: 8px 16px;">
                            <select class="form-control js-rule-select" style="height: 36px !important; border-color: #d1d5db; font-size: 12px; font-weight: 600; border-radius: 6px;">
                                <option value="1" ${item.ContinuousLectureCount == 1 ? 'selected' : ''} style="color: #64748b;">Part</option>
                                <option value="2" ${item.ContinuousLectureCount >= 2 ? 'selected' : ''} style="color: #16a34a; font-weight:bold;">Continuous</option>
                            </select>
                        </td>
                    </tr>
                `;
            }).join('');

            this.modalEl.querySelector('#jsContGrid').style.display = 'block';
            this.modalEl.querySelector('#jsContHint').style.display = 'flex';

        } catch (err) {
            console.error(err);
            this.modalEl.querySelector('#jsContLoader').style.display = 'none';
        }
    }

    async handleSave() {
        const b = this.modalEl.querySelector('#ddlbatch').value;
        const c = this.modalEl.querySelector('#ddlclass').value;
        const selD = this.modalEl.querySelector('#ddldivision');
        const d = (selD && selD.value !== "0" && selD.selectedIndex >= 0) ? selD.options[selD.selectedIndex].text : "";

        if (!b || !c || !d || selD.value === "0") { this.service.showToast("Complete class selection first.", "error"); return; }

        const rows = this.modalEl.querySelectorAll('#jsContTbody tr');
        const models = [];
        rows.forEach(row => {
            const subId = parseInt(row.getAttribute('data-subid'), 10);
            const count = parseInt(row.querySelector('.js-rule-select').value, 10);
            models.push({
                BatchCode: b,
                ClassName: c,
                Division: d,
                SubjectId: subId,
                ContinuousLectureCount: count
            });
        });

        if (!models.length) { this.service.showToast("Nothing to save.", "error"); return; }

        const btn = this.modalEl.querySelector('#jsContSaveBtn');
        btn.disabled = true;
        btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Saving...';

        try {
            if (this.onSave) {
                await this.onSave(models);
                this.close();
            }
        } catch (ex) { console.error(ex); } 
        finally {
            btn.disabled = false;
            btn.innerHTML = 'Save Rules';
        }
    }

    open() {
        this.deactivateExternal();
        this.modalEl.querySelector('#ddlbatch').value = '';
        this.modalEl.querySelector('#ddlclass').value = '';
        this.modalEl.querySelector('#ddldivision').innerHTML = '<option value="">-- SELECT --</option>';
        this.hideGrid();
        if (typeof fngetbatchcode === 'function') fngetbatchcode(1);
        this.modalEl.classList.add('show');
    }

    edit(item) {
        this.deactivateExternal();
        this.hideGrid();
        this.modalEl.classList.add('show');
        if (typeof fngetbatchcode === 'function') {
            fngetbatchcode(1);
            setTimeout(() => {
                this.modalEl.querySelector('#ddlbatch').value = item.BatchCode;
                if (typeof fngetStd === 'function') {
                    fngetStd(item.BatchCode, `#${this.modalId} #ddlclass`);
                    setTimeout(() => {
                        this.modalEl.querySelector('#ddlclass').value = item.ClassName;
                        if (typeof fngetDivison === 'function') fngetDivison(item.BatchCode, item.ClassName);
                        setTimeout(() => {
                            const dd = this.modalEl.querySelector('#ddldivision');
                            if (dd) {
                                Array.from(dd.options).forEach(opt => {
                                    if (opt.text === item.Division) dd.value = opt.value;
                                });
                            }
                            this.loadRules();
                        }, 300);
                    }, 300);
                }
            }, 300);
        }
    }

    deactivateExternal() {
        document.querySelectorAll('select[id="ddlbatch"]').forEach(s => { if (s.closest('.tt-modal-overlay') !== this.modalEl) s.id = 'ddlbatch_inactive'; });
        document.querySelectorAll('select[id="ddlclass"]').forEach(s => { if (s.closest('.tt-modal-overlay') !== this.modalEl) s.id = 'ddlclass_inactive'; });
        document.querySelectorAll('select[id="ddldivision"]').forEach(s => { if (s.closest('.tt-modal-overlay') !== this.modalEl) s.id = 'ddldivision_inactive'; });
    }

    close() {
        this.modalEl.classList.remove('show');
        document.querySelectorAll('select[id="ddlbatch_inactive"]').forEach(s => s.id = 'ddlbatch');
        document.querySelectorAll('select[id="ddlclass_inactive"]').forEach(s => s.id = 'ddlclass');
        document.querySelectorAll('select[id="ddldivision_inactive"]').forEach(s => s.id = 'ddldivision');
    }
}
window.SubjectContinuousRuleModal = SubjectContinuousRuleModal;
