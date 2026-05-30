/**
 * SubjectTeacherCountModal - High efficiency bulk count manager.
 * Loads all subjects and allows setting individual count assignments in dynamic inline stream.
 */
class SubjectTeacherCountModal {
    constructor(options = {}) {
        this.onSave = options.onSave || null;
        this.service = options.service || null;
        this.modalId = 'teacherCountModal';
        this.modalEl = null;
        this.subjectCounts = [];
        this.injectMarkup();
    }

    injectMarkup() {
        const existing = document.getElementById(this.modalId);
        if (existing) existing.remove();

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 650px;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-users-cog"></i> Configure Teacher Counts</h3>
                    <button type="button" class="tt-modal-close" id="jsTCCloseX">&times;</button>
                </div>
                <div class="tt-modal-body">
                    <p style="color: #64748b; font-size: 13px; margin-bottom: 15px;">
                        Specify exactly how many teachers can concurrently handle each subject. This powers the dynamic dropdown generator.
                    </p>
                    
                    <div class="search-wrapper" style="margin-bottom: 15px;">
                        <input type="text" id="jsTCSearch" class="form-control" placeholder="Filter subjects..." style="border-radius: 8px; font-size: 13px;"/>
                    </div>

                    <div style="display: flex; gap: 10px; background: #f8fafc; padding: 10px 15px; font-weight: 600; color: #475569; font-size: 13px; border-radius: 8px; margin-bottom: 10px;">
                        <div style="flex: 1.8;">Subject Name</div>
                        <div style="flex: 1; text-align: center;">Max Teachers</div>
                    </div>

                    <div id="jsTCRowsContainer" style="max-height: 400px; overflow-y: auto; padding-right: 5px;">
                        <!-- Rows loaded dynamically -->
                    </div>
                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsTCCancelBtn" class="btn-tt btn-tt-secondary">Cancel</button>
                    <button type="button" id="jsTCSaveBtn" class="btn-tt btn-tt-primary">Apply Counts</button>
                </div>
            </div>
        `;
        document.body.appendChild(overlay);
        this.modalEl = overlay;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsTCCloseX').onclick = () => this.close();
        this.modalEl.querySelector('#jsTCCancelBtn').onclick = () => this.close();
        this.modalEl.querySelector('#jsTCSaveBtn').onclick = () => this.handleSave();
        
        const search = this.modalEl.querySelector('#jsTCSearch');
        search.addEventListener('input', (e) => {
            const q = e.target.value.toLowerCase();
            const rows = this.modalEl.querySelectorAll('.tc-row');
            rows.forEach(r => {
                r.style.display = r.dataset.name.includes(q) ? 'flex' : 'none';
            });
        });
    }

    async open(preFillSearchText = '') {
        const loader = this.modalEl.querySelector('#jsTCRowsContainer');
        const searchBox = this.modalEl.querySelector('#jsTCSearch');
        
        loader.innerHTML = '<div style="padding:20px; text-align:center; color:#64748b;"><i class="fas fa-spinner fa-spin"></i> Fetching latest datasets...</div>';
        searchBox.value = preFillSearchText || "";
        this.modalEl.classList.add('show');

        try {
            let svc = this.service || (window.ttController && window.ttController.service);
            if (!svc) throw new Error("Service unavailable");

            const res = await svc.getSubjectTeacherCounts();
            if (res.Success) {
                this.subjectCounts = res.Data || [];
                this.renderRows(this.subjectCounts);
                
                // Execute instant filtering if context was specified
                if (searchBox.value.trim()) {
                    const q = searchBox.value.toLowerCase().trim();
                    const rows = this.modalEl.querySelectorAll('.tc-row');
                    rows.forEach(r => { r.style.display = r.dataset.name.includes(q) ? 'flex' : 'none'; });
                }
            } else {
                loader.innerHTML = `<div style="color:#ef4444; text-align:center;">${res.Message}</div>`;
            }
        } catch (e) {
            console.error(e);
            loader.innerHTML = '<div style="color:#ef4444; text-align:center;">Critical failure loading counts.</div>';
        }
    }

    close() { this.modalEl.classList.remove('show'); }

    renderRows(list) {
        const c = this.modalEl.querySelector('#jsTCRowsContainer');
        c.innerHTML = '';

        if (!list.length) {
            c.innerHTML = '<div style="text-align:center; color:#94a3b8; padding:20px;">No registered subjects available. Setup subjects first.</div>';
            return;
        }

        list.forEach(item => {
            const row = document.createElement('div');
            row.className = 'tc-row';
            row.dataset.name = item.SubjectName.toLowerCase();
            row.style = 'display: flex; gap: 10px; align-items: center; padding: 12px 15px; border-bottom: 1px solid #f1f5f9;';

            row.innerHTML = `
                <div style="flex: 1.8; font-weight: 500; color: #334155;">
                    ${item.SubjectName}
                </div>
                <div style="flex: 1; display: flex; justify-content: center;">
                    <div style="display:flex; align-items:center; background:#f1f5f9; border-radius:6px; overflow:hidden;">
                        <button type="button" class="btn-minus" style="background:none; border:none; width:30px; padding:6px; color:#64748b; cursor:pointer;"><i class="fas fa-minus"></i></button>
                        <input type="number" class="js-tc-input" value="${item.TeacherCount}" min="1" max="10" style="width: 50px; text-align: center; border:none; background:none; font-weight:700; color:#1e293b; outline:none;"/>
                        <button type="button" class="btn-plus" style="background:none; border:none; width:30px; padding:6px; color:#64748b; cursor:pointer;"><i class="fas fa-plus"></i></button>
                    </div>
                </div>
            `;

            const inp = row.querySelector('.js-tc-input');
            row.querySelector('.btn-minus').onclick = () => { if (inp.value > 1) { inp.value--; inp.dispatchEvent(new Event('change')); } };
            row.querySelector('.btn-plus').onclick = () => { inp.value++; inp.dispatchEvent(new Event('change')); };
            
            inp.addEventListener('change', (e) => {
                let v = parseInt(e.target.value) || 1;
                if (v < 1) v = 1;
                e.target.value = v;
                item.TeacherCount = v;
            });

            c.appendChild(row);
        });
    }

    async handleSave() {
        const btn = this.modalEl.querySelector('#jsTCSaveBtn');
        const orig = btn.innerHTML;
        btn.disabled = true;
        btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Committing...';

        try {
            let svc = this.service || (window.ttController && window.ttController.service);
            const payload = this.subjectCounts.map(x => ({
                SubjectID: x.SubjectID,
                TeacherCount: x.TeacherCount
            }));

            const res = await svc.saveSubjectTeacherCounts(payload);
            if (res.Success) {
                if (this.onSave) await this.onSave();
                this.close();
            } else {
                alert("Failure: " + res.Message);
            }
        } catch (e) {
            console.error(e);
            alert("Exception during transmission!");
        } finally {
            btn.disabled = false;
            btn.innerHTML = orig;
        }
    }
}

window.SubjectTeacherCountModal = SubjectTeacherCountModal;
