class TeacherConstraintModal {
    constructor(options = {}) {
        this.service = options.service;
        this.onSaveComplete = options.onSaveComplete || null;
        this.modalId = 'teachConstraintModal';
        this.modalEl = null;
        this.teachers = [];
        this.editId = null;
        this.init();
    }

    init() {
        if (document.getElementById(this.modalId)) document.getElementById(this.modalId).remove();
        const o = document.createElement('div');
        o.id = this.modalId;
        o.className = 'tt-modal-overlay';
        o.innerHTML = `
            <div class="tt-modal-container" style="max-width: 400px; width: 90%;">
                <div class="tt-modal-header">
                    <h3 id="jsTcModalTitle"><i class="fas fa-sliders-h"></i> Add Teacher Constraint</h3>
                    <button type="button" class="tt-modal-close" id="jsTcCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body">
                    <div style="display: flex; flex-direction: column; gap: 15px;">
                        
                        <div class="form-group">
                            <label class="tt-form-label">TEACHER NAME <span style="color:red">*</span></label>
                            <div class="form-control-wrapper">
                                <select id="ddlTcTeacher" class="form-control" style="padding-left: 40px;">
                                    <option value="">-- Loading Teachers --</option>
                                </select>
                                <i class="fas fa-chalkboard-teacher"></i>
                            </div>
                        </div>

                        <div class="form-group">
                            <label class="tt-form-label" style="margin-bottom: 10px; display: block;">SELECT CONSTRAINT TO APPLY <span style="color:red">*</span></label>
                            
                            <label style="display: flex; align-items: flex-start; gap: 10px; padding: 12px; border: 1px solid #e2e8f0; border-radius: 8px; cursor: pointer; margin-bottom: 10px; background: #fff; transition: all 0.2s;" onmouseover="this.style.borderColor='#3b82f6'; this.style.backgroundColor='#eff6ff';" onmouseout="if(!this.querySelector('input').checked){this.style.borderColor='#e2e8f0'; this.style.backgroundColor='#fff';}">
                                <input type="radio" name="ruleType" value="FIRST_LECTURE" id="rbFirstLecture" style="margin-top: 3px; width: 16px; height: 16px; accent-color: #3b82f6;" />
                                <div>
                                    <div style="font-weight: 700; color: #1e293b; font-size: 14px;"><i class="fas fa-ban" style="color: #ef4444; margin-right: 4px;"></i> Restrict First Lecture</div>
                                    <div style="font-size: 12px; color: #64748b; margin-top: 4px;">The selected teacher will not be assigned the first period of any working day.</div>
                                </div>
                            </label>

                            <label style="display: flex; align-items: flex-start; gap: 10px; padding: 12px; border: 1px solid #e2e8f0; border-radius: 8px; cursor: pointer; background: #fff; transition: all 0.2s;" onmouseover="this.style.borderColor='#3b82f6'; this.style.backgroundColor='#eff6ff';" onmouseout="if(!this.querySelector('input').checked){this.style.borderColor='#e2e8f0'; this.style.backgroundColor='#fff';}">
                                <input type="radio" name="ruleType" value="LAST_LECTURE" id="rbLastLecture" style="margin-top: 3px; width: 16px; height: 16px; accent-color: #3b82f6;" />
                                <div>
                                    <div style="font-weight: 700; color: #1e293b; font-size: 14px;"><i class="fas fa-ban" style="color: #ef4444; margin-right: 4px;"></i> Restrict Last Lecture</div>
                                    <div style="font-size: 12px; color: #64748b; margin-top: 4px;">The selected teacher will not be assigned the final period of any working day.</div>
                                </div>
                            </label>
                        </div>

                    </div>
                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsTcCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top:0;">Cancel</button>
                    <button type="button" id="jsTcSaveBtn" class="btn-tt btn-tt-primary" style="margin-top:0;">Save Rule</button>
                </div>
            </div>
        `;
        document.body.appendChild(o);
        this.modalEl = o;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsTcCloseBtn').onclick = () => this.close();
        this.modalEl.querySelector('#jsTcCancelBtn').onclick = () => this.close();
        this.modalEl.querySelector('#jsTcSaveBtn').onclick = () => this.submit();
    }

    async loadTeachers() {
        try {
            // Reuse standard method that returns teachers if present, otherwise call simple fetch
            const res = await this.service.post("GetActiveTeachers", {}, "ClassTTMaster.aspx");
            if (res && res.Success) {
                this.teachers = res.Data || [];
                let h = '<option value="">-- Select Teacher --</option>';
                this.teachers.forEach(t => {
                    h += `<option value="${t.Key}">${t.Value}</option>`;
                });
                this.modalEl.querySelector('#ddlTcTeacher').innerHTML = h;
            }
        } catch(e) { console.error(e); }
    }

    async open() {
        this.editId = null;
        this.modalEl.querySelector('#jsTcModalTitle').innerHTML = `<i class="fas fa-sliders-h"></i> Add Teacher Constraint`;
        this.modalEl.querySelector('#ddlTcTeacher').value = '';
        const radios = this.modalEl.querySelectorAll('input[name="ruleType"]');
        radios.forEach(r => r.checked = false);
        this.modalEl.classList.add('show');
        await this.loadTeachers();
    }

    async edit(item) {
        this.editId = item.Id;
        this.modalEl.querySelector('#jsTcModalTitle').innerHTML = `<i class="fas fa-edit"></i> Edit Teacher Constraint`;
        this.modalEl.classList.add('show');
        await this.loadTeachers();
        this.modalEl.querySelector('#ddlTcTeacher').value = item.TeacherId;
        const radios = this.modalEl.querySelectorAll('input[name="ruleType"]');
        radios.forEach(r => { if(r.value === item.RuleType) r.checked = true; });
    }

    close() { this.modalEl.classList.remove('show'); }

    async submit() {
        const tid = parseInt(this.modalEl.querySelector('#ddlTcTeacher').value, 10);
        const selectedOpt = this.modalEl.querySelector('input[name="ruleType"]:checked');
        const rType = selectedOpt ? selectedOpt.value : '';

        if(!tid || !rType) { this.service.showToast("Please fill all required fields.", "error"); return; }

        const btn = this.modalEl.querySelector('#jsTcSaveBtn');
        btn.disabled = true; btn.innerHTML = 'Saving...';
        try {
            const model = {
                Id: this.editId || 0,
                TeacherId: tid,
                RuleType: rType
            };
            const r = await this.service.saveConstraints(model);
            if(r && r.Success) {
                this.service.showToast(this.editId ? "Updated." : "Saved.", "success");
                this.close();
                if(this.onSaveComplete) this.onSaveComplete();
            } else {
                this.service.showToast(r.Message, "error");
            }
        } catch(e) { console.error(e); } finally { btn.disabled = false; btn.innerHTML = 'Save Rule'; }
    }
}
window.TeacherConstraintModal = TeacherConstraintModal;
