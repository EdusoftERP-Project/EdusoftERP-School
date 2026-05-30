/**
 * SubjectAssignTeacherModal - Global Central Staff Allocation Engine.
 * Removed all Batch/Class dependencies to perfectly align with relational schema.
 */
class SubjectAssignTeacherModal {
    constructor(options = {}) {
        this.modalId = 'assignTeacherModal';
        this.service = options.service || null;
        this.onSave = options.onSave || null;
        this.teachers = [];
        this.subjects = [];
        this.teacherCounts = [];
        this.existingAssignments = [];
        this.modalEl = null;

        this.injectMarkup();
    }

    injectMarkup() {
        const existing = document.getElementById(this.modalId);
        if (existing) existing.remove();

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 750px; width: 95%;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-users-cog"></i> Global Subject Staff Matrix</h3>
                    <button type="button" class="tt-modal-close" id="jsAssignModalCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body" style="padding-top: 15px;">
                    
                    <p style="color: #64748b; font-size: 13px; margin-bottom: 15px; font-weight: 500;">
                        Configure which instructors globally manage each distinct educational unit across the entire institution.
                    </p>

                    <div id="jsAssignSearchWrapper" style="margin-bottom: 15px;">
                        <input type="text" id="jsAssignSearchBox" class="form-control" placeholder="Filter master subjects..." style="border-radius: 8px;"/>
                    </div>

                    <!-- Content Container -->
                    <div id="jsAssignRowsContainer" style="display: flex; flex-direction: column; gap: 12px; max-height: 450px; overflow-y: auto; padding-right: 5px;">
                        <!-- Populated dynamically -->
                    </div>

                    <!-- State Loader -->
                    <div id="jsAssignRowsLoader" style="display: none; flex-direction: column; align-items: center; justify-content: center; padding: 40px 10px; gap: 10px;">
                        <div class="spinner" style="border: 3px solid #f3f3f3; border-top: 3px solid #6366f1; border-radius: 50%; width: 28px; height: 28px; animation: spin 1s linear infinite;"></div>
                        <span style="font-size: 13px; color: #64748b;">Synchronizing Institutional Roster...</span>
                    </div>

                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsAssignCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top: 0;">Cancel</button>
                    <button type="button" id="jsAssignSaveBtn" class="btn-tt btn-tt-primary" style="margin-top: 0;">Deploy Matrix</button>
                </div>
            </div>
        `;
        document.body.appendChild(overlay);
        this.modalEl = overlay;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsAssignModalCloseBtn').onclick = () => this.close();
        this.modalEl.querySelector('#jsAssignCancelBtn').onclick = () => this.close();
        this.modalEl.querySelector('#jsAssignSaveBtn').onclick = () => this.handleSave();

        const box = this.modalEl.querySelector('#jsAssignSearchBox');
        box.addEventListener('input', (e) => {
            const q = e.target.value.toLowerCase();
            this.modalEl.querySelectorAll('.subject-matrix-block').forEach(b => {
                b.style.display = b.dataset.name.includes(q) ? 'block' : 'none';
            });
        });
    }

    async open(preFillSearchText = '') {
        const c = this.modalEl.querySelector('#jsAssignRowsContainer');
        const l = this.modalEl.querySelector('#jsAssignRowsLoader');
        const box = this.modalEl.querySelector('#jsAssignSearchBox');
        
        c.innerHTML = '';
        l.style.display = 'flex';
        box.value = preFillSearchText || ""; // Prefill search from trigger context if needed!
        this.modalEl.classList.add('show');

        try {
            // Pre-load Teachers list if not yet present cache-level
            if (!this.teachers.length) {
                const r = await this.service.getActiveTeachers();
                if (r.Success) this.teachers = r.Data || [];
            }

            // Load master ecosystem data
            const [subRes, cntRes, mapRes] = await Promise.all([
                this.service.getAll(),
                this.service.getSubjectTeacherCounts(),
                this.service.getTeacherAssignments()
            ]);

            this.subjects = subRes.Success ? subRes.Data.filter(s => s.Status) : [];
            this.teacherCounts = cntRes.Success ? cntRes.Data : [];
            this.existingAssignments = mapRes.Success ? mapRes.Data : [];

            this.renderMatrix();
            
            // Immediately trigger filter if we pre-filled the search term!
            if (box.value.trim()) {
                const q = box.value.toLowerCase().trim();
                this.modalEl.querySelectorAll('.subject-matrix-block').forEach(b => {
                    b.style.display = b.dataset.name.includes(q) ? 'block' : 'none';
                });
            }

            l.style.display = 'none';
        } catch (e) {
            console.error(e);
            l.style.display = 'none';
            c.innerHTML = '<div style="color:#ef4444;text-align:center;padding:20px;font-weight:600;">CRITICAL FAULT: Database lookup rejected.</div>';
        }
    }

    renderMatrix() {
        const container = this.modalEl.querySelector('#jsAssignRowsContainer');
        container.innerHTML = '';

        if (!this.subjects.length) {
            container.innerHTML = '<div style="padding:20px; text-align:center; color:#94a3b8; border: 1px dashed #e2e8f0; border-radius:8px;">No subjects established. Complete Subject Master config first.</div>';
            return;
        }

        this.subjects.forEach(sub => {
            const setting = this.teacherCounts.find(tc => tc.SubjectID === sub.ID);
            const count = setting ? setting.TeacherCount : 1;

            const maps = this.existingAssignments.filter(a => a.SubjectID === sub.ID);

            const div = document.createElement('div');
            div.className = 'subject-matrix-block';
            div.dataset.name = sub.SubjectName.toLowerCase();
            div.style = `
                background: #f8fafc; 
                border: 1px solid #e2e8f0; 
                border-radius: 12px; 
                padding: 15px;
                transition: box-shadow 0.2s ease;
            `;

            let html = `
                <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:12px;">
                    <span style="font-weight:700; color:#0f172a; font-size:14px; display:flex; align-items:center; gap:8px;">
                        <div style="background:#e0e7ff; color:#4f46e5; width:28px; height:28px; border-radius:6px; display:flex; align-items:center; justify-content:center;"><i class="fas fa-book" style="font-size:12px;"></i></div>
                        ${sub.SubjectName}
                    </span>
                    <span style="font-size:11px; color:#0369a1; background:#e0f2fe; padding:3px 8px; border-radius:20px; font-weight:600;">
                        Capacity: ${count}
                    </span>
                </div>
                <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: 10px;">
            `;

            // Output N generators for this Subject!
            for (let i = 0; i < count; i++) {
                const preSet = maps[i] ? maps[i].TeacherID : 0;

                let opts = `<option value="0">-- Unassigned Slot ${count>1 ? '#'+(i+1) : ''} --</option>`;
                this.teachers.forEach(t => {
                    opts += `<option value="${t.Key}" ${parseInt(t.Key)===preSet ? 'selected':''}>${t.Value}</option>`;
                });

                html += `
                    <div class="form-control-wrapper" style="margin-bottom:0;">
                        <select class="form-control js-staff-sel" data-subid="${sub.ID}" style="padding-left:40px; height:40px; font-size:13px; border-radius:8px;">
                            ${opts}
                        </select>
                        <i class="fas fa-user-tie" style="color:#6366f1; left:15px; top:12px; font-size:12px;"></i>
                    </div>
                `;
            }

            html += `</div>`;
            div.innerHTML = html;

            // Pre-attach change listener for dynamically removing selected options from other inputs in this block
            const sels = div.querySelectorAll('.js-staff-sel');
            sels.forEach(s => {
                s.addEventListener('change', () => this.syncExclusionsForBlock(div));
            });

            container.appendChild(div);
            // Initial run to sync existing pre-selections
            this.syncExclusionsForBlock(div);
        });
    }

    /**
     * Syncs exclusion rules in real-time ensuring a teacher chosen in one dropdown
     * is visually disabled and blocked in all sibling dropdowns of the same block!
     */
    syncExclusionsForBlock(blockEl) {
        const sels = Array.from(blockEl.querySelectorAll('.js-staff-sel'));
        // Collect currently active selections
        const chosen = sels.map(s => s.value).filter(v => v !== "0" && v !== "");

        sels.forEach(currentSel => {
            const otherChoices = chosen.filter(v => v !== currentSel.value);
            Array.from(currentSel.options).forEach(opt => {
                if (opt.value !== "0" && opt.value !== "") {
                    if (otherChoices.includes(opt.value)) {
                        opt.disabled = true;
                        opt.style.color = "#cbd5e1"; // Visually fade out
                    } else {
                        opt.disabled = false;
                        opt.style.color = ""; 
                    }
                }
            });
        });
    }

    edit(subjectName = '') {
        // Now fully optimized to trigger the single-focus edit channel
        this.open(subjectName);
    }

    close() { this.modalEl.classList.remove('show'); }

    async handleSave() {
        const blocks = this.modalEl.querySelectorAll('.subject-matrix-block');
        const models = [];
        let hasDuplicate = false;
        let duplicateSubject = "";

        blocks.forEach(b => {
            const subjectName = b.querySelector('span[style*="font-weight:700"]').innerText.trim();
            const sels = b.querySelectorAll('.js-staff-sel');
            const seenIds = new Set();

            sels.forEach(s => {
                const tid = parseInt(s.value);
                const sid = parseInt(s.getAttribute('data-subid'));
                
                if (tid > 0) {
                    if (seenIds.has(tid)) {
                        hasDuplicate = true;
                        duplicateSubject = subjectName;
                    }
                    seenIds.add(tid);
                    models.push({ SubjectID: sid, TeacherID: tid });
                }
            });
        });

        if (hasDuplicate) {
            alert(`Duplicate Detected: Single teacher cannot be assigned to multiple slots for "${duplicateSubject}". Please correct overlap.`);
            return;
        }

        const btn = this.modalEl.querySelector('#jsAssignSaveBtn');
        const oldTxt = btn.innerText;
        btn.disabled = true;
        btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Rebuilding State...';

        try {
            if (this.onSave) await this.onSave(models);
            this.close();
        } catch(e) {
            console.error(e);
            alert("Commit exception triggered.");
        } finally {
            btn.disabled = false;
            btn.innerHTML = oldTxt;
        }
    }
}

window.SubjectAssignTeacherModal = SubjectAssignTeacherModal;
