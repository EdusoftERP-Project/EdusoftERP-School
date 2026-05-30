/**
 * DivisionTeacherAssignmentModal - Multi-Vector Staff Synchronization.
 * Bridges specific cohort subject requirements with high-dimensional matrix teacher availability grids.
 */
class DivisionTeacherAssignmentModal {
    constructor(options = {}) {
        this.modalId = 'divTeacherModal';
        this.service = options.service || null;
        this.onSave = options.onSave || null;
        this.modalEl = null;
        
        this.allCombos = [];
        this.globalAssignments = []; 
        this.divisionSubjects = [];
        this.currentAllocations = [];

        this.injectMarkup();
    }

    injectMarkup() {
        const existing = document.getElementById(this.modalId);
        if (existing) existing.remove();

        const div = document.createElement('div');
        div.id = this.modalId;
        div.className = 'tt-modal-overlay';
        div.innerHTML = `
            <div class="tt-modal-container" style="max-width: 700px; width: 95%;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-chalkboard-teacher"></i> Teacher Allocation Workspace</h3>
                    <button type="button" class="tt-modal-close" id="jsCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body" style="max-height: 60vh; overflow-y: auto; padding: 20px;">
                    
                    <!-- Selector Matrix -->
                    <div style="display: grid; grid-template-columns: 1fr 1fr 1fr; gap: 12px; margin-bottom: 20px; background:#f8fafc; padding:15px; border-radius:10px; border:1px solid #e2e8f0;">
                        <div>
                            <label style="font-size:12px; font-weight:700; color:#64748b;">Batch</label>
                            <select id="jsSelBatch" class="form-control" style="padding:6px 10px; height:38px;"></select>
                        </div>
                        <div>
                            <label style="font-size:12px; font-weight:700; color:#64748b;">Class</label>
                            <select id="jsSelClass" class="form-control" style="padding:6px 10px; height:38px;" disabled><option value="">-- Select --</option></select>
                        </div>
                        <div>
                            <label style="font-size:12px; font-weight:700; color:#64748b;">Division</label>
                            <select id="jsSelDiv" class="form-control" style="padding:6px 10px; height:38px;" disabled><option value="">-- Select --</option></select>
                        </div>
                    </div>

                    <div id="jsDivLoad" style="display:none; text-align:center; padding:20px;"><i class="fas fa-spinner fa-spin" style="color:#6366f1;"></i> Retrieving parameters...</div>
                    
                    <div id="jsMsg" style="display:none; padding:15px; text-align:center; background:#fef2f2; color:#991b1b; border-radius:8px; font-weight:600; font-size:13px; margin-bottom:15px; border:1px solid #fecaca;"></div>

                    <!-- Assigned Subjects & Teacher Checklist Wrapper -->
                    <div id="jsAssignmentsWrapper" style="display:none;">
                        <h4 style="margin: 0 0 12px 0; font-size:14px; color:#1e293b; border-bottom:2px solid #e2e8f0; padding-bottom:6px;"><i class="fas fa-list-check" style="color:#6366f1;"></i> Subject Wise Staff Mapping</h4>
                        <div id="jsSubjectsGrid" style="display: flex; flex-direction: column; gap: 12px;">
                           <!-- Injected rows go here -->
                        </div>
                    </div>

                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsCancelBtn" class="btn-tt btn-tt-secondary">Cancel</button>
                    <button type="button" id="jsCommitBtn" class="btn-tt btn-tt-primary" style="font-weight:700;"><i class="fas fa-save"></i> Save Assignments</button>
                </div>
            </div>
        `;
        document.body.appendChild(div);
        this.modalEl = div;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsCloseBtn').onclick = () => this.close();
        this.modalEl.querySelector('#jsCancelBtn').onclick = () => this.close();
        this.modalEl.querySelector('#jsCommitBtn').onclick = () => this.handleSave();

        const bSel = this.modalEl.querySelector('#jsSelBatch');
        const cSel = this.modalEl.querySelector('#jsSelClass');
        const dSel = this.modalEl.querySelector('#jsSelDiv');

        bSel.addEventListener('change', () => this.updateClassDropdown());
        cSel.addEventListener('change', () => this.updateDivDropdown());
        dSel.addEventListener('change', () => this.loadCohortGrid());
    }

    async open() {
        this.resetState();
        this.modalEl.classList.add('show');
        
        const loader = this.modalEl.querySelector('#jsDivLoad');
        loader.style.display = 'block';

        try {
            // Fetch necessary context asynchronously in parallel
            const [comboRes, assignRes, globalAssRes, allocRes] = await Promise.all([
                this.service.getClassMasterCombos(),
                this.service.getDivisionSubjectAssignments(),
                this.service.getTeacherAssignments(),
                this.service.getDivisionTeacherAssignments()
            ]);

            this.allCombos = comboRes.Success ? comboRes.Data : [];
            this.divisionSubjects = assignRes.Success ? assignRes.Data : [];
            this.globalAssignments = globalAssRes.Success ? globalAssRes.Data : [];
            this.currentAllocations = allocRes.Success ? allocRes.Data : [];

            this.populateBatches();
        } catch (e) { console.error(e); }
        finally { loader.style.display = 'none'; }
    }

    async edit(b, c, d) {
        await this.open();
        const bSel = this.modalEl.querySelector('#jsSelBatch');
        bSel.value = b;
        this.updateClassDropdown();
        const cSel = this.modalEl.querySelector('#jsSelClass');
        cSel.value = c;
        this.updateDivDropdown();
        const dSel = this.modalEl.querySelector('#jsSelDiv');
        dSel.value = d;
        this.loadCohortGrid();
    }

    populateBatches() {
        const bSel = this.modalEl.querySelector('#jsSelBatch');
        bSel.innerHTML = '<option value="">-- Batch --</option>';
        const batches = [...new Set(this.allCombos.map(x => x.BatchCode))].sort();
        batches.forEach(x => { const o = document.createElement('option'); o.value = x; o.textContent = x; bSel.appendChild(o); });
    }

    updateClassDropdown() {
        const b = this.modalEl.querySelector('#jsSelBatch').value;
        const cSel = this.modalEl.querySelector('#jsSelClass');
        const dSel = this.modalEl.querySelector('#jsSelDiv');
        cSel.innerHTML = '<option value="">-- Class --</option>';
        dSel.innerHTML = '<option value="">-- Div --</option>';
        dSel.disabled = true;
        this.modalEl.querySelector('#jsAssignmentsWrapper').style.display = 'none';

        if (!b) { cSel.disabled = true; return; }
        cSel.disabled = false;
        const classes = [...new Set(this.allCombos.filter(x => x.BatchCode === b).map(x => x.ClassName))].sort();
        classes.forEach(x => { const o = document.createElement('option'); o.value = x; o.textContent = x; cSel.appendChild(o); });
    }

    updateDivDropdown() {
        const b = this.modalEl.querySelector('#jsSelBatch').value;
        const c = this.modalEl.querySelector('#jsSelClass').value;
        const dSel = this.modalEl.querySelector('#jsSelDiv');
        dSel.innerHTML = '<option value="">-- Div --</option>';
        this.modalEl.querySelector('#jsAssignmentsWrapper').style.display = 'none';

        if (!c) { dSel.disabled = true; return; }
        dSel.disabled = false;
        const divs = [...new Set(this.allCombos.filter(x => x.BatchCode === b && x.ClassName === c).map(x => x.Division))].sort();
        divs.forEach(x => { const o = document.createElement('option'); o.value = x; o.textContent = x; dSel.appendChild(o); });
    }

    loadCohortGrid() {
        const b = this.modalEl.querySelector('#jsSelBatch').value;
        const c = this.modalEl.querySelector('#jsSelClass').value;
        const d = this.modalEl.querySelector('#jsSelDiv').value;
        const wrapper = this.modalEl.querySelector('#jsAssignmentsWrapper');
        const msg = this.modalEl.querySelector('#jsMsg');
        const grid = this.modalEl.querySelector('#jsSubjectsGrid');

        grid.innerHTML = '';
        msg.style.display = 'none';
        if (!b || !c || !d) { wrapper.style.display = 'none'; return; }

        // Step 1: Filter subjects mapped to this division
        const subs = this.divisionSubjects.filter(x => x.BatchCode === b && x.ClassName === c && x.Division === d);
        if (!subs.length) {
            wrapper.style.display = 'none';
            msg.innerText = "No subjects assigned to this Division yet. Please complete Division Subject Assignment first.";
            msg.style.display = 'block';
            return;
        }

        wrapper.style.display = 'block';
        
        subs.forEach(s => {
            // Step 2: Identify Global Teachers available for this subject
            const availableTeachers = this.globalAssignments.filter(ga => ga.SubjectID === s.SubjectID);
            
            // Step 3: Find already assigned teachers in THIS specific division matrix
            const activeMappings = this.currentAllocations.filter(ca => ca.BatchCode === b && ca.ClassName === c && ca.Division === d && ca.SubjectID === s.SubjectID).map(ca => ca.TeacherID);

            const row = document.createElement('div');
            row.className = 'subject-teacher-row';
            row.dataset.subjectid = s.SubjectID;
            row.style = "background:#ffffff; border:1px solid #e2e8f0; border-radius:8px; overflow:hidden; display:flex; flex-direction:column;";

            let teachersHtml = '<span style="color:#94a3b8; font-style:italic; font-size:12px;">No instructors registered for this subject globally.</span>';
            if (availableTeachers.length) {
                teachersHtml = `
                    <div style="display:grid; grid-template-columns:repeat(auto-fill, minmax(160px, 1fr)); gap:8px;">
                        ${availableTeachers.map(at => {
                            const isChecked = activeMappings.includes(at.TeacherID) ? 'checked' : '';
                            return `
                                <label style="display:flex; align-items:center; gap:8px; background:#f1f5f9; padding:6px 10px; border-radius:6px; cursor:pointer; transition:all 0.2s;" class="teacher-check-label">
                                    <input type="checkbox" class="jsTeacherCheck" data-teacherid="${at.TeacherID}" ${isChecked} style="accent-color:#6366f1; transform:scale(1.1);">
                                    <span style="font-size:12px; font-weight:600; color:#334155;">${at.TeacherName}</span>
                                </label>
                            `;
                        }).join('')}
                    </div>
                `;
            }

            row.innerHTML = `
                <div style="background:#f8fafc; padding:10px 15px; border-bottom:1px solid #e2e8f0; display:flex; justify-content:space-between; align-items:center;">
                    <span style="font-weight:700; color:#1e293b; font-size:13px;"><i class="fas fa-book" style="color:#3b82f6; margin-right:5px;"></i> ${s.SubjectName}</span>
                </div>
                <div style="padding:15px;">
                    ${teachersHtml}
                </div>
            `;
            grid.appendChild(row);
        });
    }

    async handleSave() {
        const b = this.modalEl.querySelector('#jsSelBatch').value;
        const c = this.modalEl.querySelector('#jsSelClass').value;
        const d = this.modalEl.querySelector('#jsSelDiv').value;
        
        if (!b || !c || !d) { this.service.showToast("Please select a complete Division context.", "error"); return; }

        const payload = [];
        const rows = this.modalEl.querySelectorAll('.subject-teacher-row');
        
        rows.forEach(row => {
            const sId = parseInt(row.dataset.subjectid);
            const checked = row.querySelectorAll('.jsTeacherCheck:checked');
            checked.forEach(cb => {
                payload.push({
                    BatchCode: b,
                    ClassName: c,
                    Division: d,
                    SubjectID: sId,
                    TeacherID: parseInt(cb.dataset.teacherid)
                });
            });
        });

        try {
            const res = await this.service.saveDivisionTeacherAssignments(payload, b, c, d);
            if (res.Success) {
                this.service.showToast(res.Message, "success");
                this.close();
                if (this.onSave) this.onSave();
            } else {
                this.service.showToast(res.Message, "error");
            }
        } catch (e) { console.error(e); this.service.showToast("Unexpected synchronization fault.", "error"); }
    }

    close() { this.modalEl.classList.remove('show'); }

    resetState() {
        this.modalEl.querySelector('#jsSelBatch').value = "";
        this.modalEl.querySelector('#jsSelClass').innerHTML = '<option value="">-- Select --</option>';
        this.modalEl.querySelector('#jsSelClass').disabled = true;
        this.modalEl.querySelector('#jsSelDiv').innerHTML = '<option value="">-- Select --</option>';
        this.modalEl.querySelector('#jsSelDiv').disabled = true;
        this.modalEl.querySelector('#jsAssignmentsWrapper').style.display = 'none';
        this.modalEl.querySelector('#jsMsg').style.display = 'none';
    }
}

window.DivisionTeacherAssignmentModal = DivisionTeacherAssignmentModal;
