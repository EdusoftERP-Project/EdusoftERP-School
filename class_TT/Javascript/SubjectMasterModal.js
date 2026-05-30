/**
 * SubjectMasterModal - Inline design: Each row possesses its own Subject Type dropdown and Name field.
 */
class SubjectMasterModal {
    constructor(options = {}) {
        this.onSave = options.onSave || null;
        this.service = options.service || null;
        this.modalId = 'dynamicSubjectModal';
        this.modalEl = null;
        this.rows = [{ id: 0, name: '', shortName: '', typeId: '' }]; 
        this.subjectTypesCache = [];
        this.injectMarkup();
    }

    injectMarkup() {
        const existing = document.getElementById(this.modalId);
        if (existing) existing.remove();

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 700px;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-book"></i> Manage Subjects</h3>
                    <button type="button" class="tt-modal-close" id="jsModalCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body">
                    <div class="dynamic-subject-section-title" style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 15px;">
                        <span style="font-weight: 600; color: #334155;">Subject Entry Details</span>
                        <button type="button" id="jsModalAddRowBtn" class="btn-add-subject-row" style="margin-top:0;">
                            <i class="fas fa-plus"></i> Add Row
                        </button>
                    </div>
                    
                    <div style="display: flex; gap: 15px; font-weight: 600; color: #64748b; font-size: 13px; padding-bottom: 8px; border-bottom: 1px solid #e2e8f0;">
                        <div style="flex: 1.2;">Subject Type</div>
                        <div style="flex: 1.5;">Subject Name</div>
                        <div style="flex: 1.0;">Short Name</div>
                        <div style="width: 40px;"></div>
                    </div>

                    <div id="jsModalRowsContainer" style="max-height: 350px; overflow-y: auto; padding-top: 10px;"></div>
                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsModalCancelBtn" class="btn-tt btn-tt-secondary">Cancel</button>
                    <button type="button" id="jsModalSaveBtn" class="btn-tt btn-tt-primary">Save Subject Data</button>
                </div>
            </div>
        `;
        document.body.appendChild(overlay);
        this.modalEl = overlay;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsModalCloseBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsModalCancelBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsModalAddRowBtn').addEventListener('click', () => this.addRow());
        this.modalEl.querySelector('#jsModalSaveBtn').addEventListener('click', () => this.handleSave());
    }

    async fetchCache() {
        try {
            let svc = this.service || (window.ttController && window.ttController.service);
            if (svc) {
                const r = await svc.getSubjectTypes();
                if (r.Success) this.subjectTypesCache = r.Data.filter(x => x.IsActive);
            }
        } catch (e) { console.error(e); }
    }

    async open() {
        this.rows = [{ id: 0, name: '', shortName: '', typeId: '' }];
        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-plus-circle"></i> Add Subjects';
        this.modalEl.querySelector('.dynamic-subject-section-title button').style.display = 'inline-flex';
        
        await this.fetchCache();
        this.renderRows();
        this.modalEl.classList.add('show');
    }

    async edit(item) {
        this.rows = [{ id: item.ID, name: item.SubjectName, shortName: item.SubjectShortName || '', typeId: item.SubjectTypeId }];
        this.modalEl.querySelector('.tt-modal-header h3').innerHTML = '<i class="fas fa-edit"></i> Edit Subject';
        
        // Hide add row button in individual edit
        this.modalEl.querySelector('.dynamic-subject-section-title button').style.display = 'none';
        
        await this.fetchCache();
        this.renderRows();
        this.modalEl.classList.add('show');
    }

    close() { this.modalEl.classList.remove('show'); }

    addRow() {
        this.rows.push({ id: 0, name: '', shortName: '', typeId: '' });
        this.renderRows();
    }

    removeRow(idx) {
        this.rows.splice(idx, 1);
        this.renderRows();
    }

    updateRow(idx, field, val) {
        this.rows[idx][field] = val;
    }

    renderRows() {
        const container = this.modalEl.querySelector('#jsModalRowsContainer');
        container.innerHTML = '';

        this.rows.forEach((r, i) => {
            const div = document.createElement('div');
            div.style = "display: flex; gap: 15px; align-items: center; margin-bottom: 12px;";
            
            let opts = '<option value="">-- Type --</option>';
            this.subjectTypesCache.forEach(t => {
                opts += `<option value="${t.ID}" ${t.ID==r.typeId?'selected':''}>${t.TypeName}</option>`;
            });

            div.innerHTML = `
                <div style="flex: 1.2;">
                    <select class="form-control js-row-type" style="height: 42px; border-radius: 8px;">${opts}</select>
                </div>
                <div style="flex: 1.5;">
                    <input type="text" class="form-control js-row-name" value="${r.name}" placeholder="Enter Subject Name" style="height: 42px; border-radius: 8px;" />
                </div>
                <div style="flex: 1.0;">
                    <input type="text" class="form-control js-row-short" value="${r.shortName || ''}" placeholder="Short Name" maxlength="50" style="height: 42px; border-radius: 8px;" />
                </div>
                <div style="width: 40px; display: flex; justify-content: center;">
                    ${this.rows.length > 1 ? `<button type="button" class="btn-remove-row js-row-del" style="background:#fee2e2; color:#b91c1c; border:none; border-radius:6px; width:32px; height:32px; cursor:pointer;"><i class="fas fa-times"></i></button>` : ''}
                </div>
            `;

            const sel = div.querySelector('.js-row-type');
            const inp = div.querySelector('.js-row-name');
            const shortInp = div.querySelector('.js-row-short');
            const del = div.querySelector('.js-row-del');

            sel.addEventListener('change', (e) => this.updateRow(i, 'typeId', e.target.value));
            inp.addEventListener('input', (e) => this.updateRow(i, 'name', e.target.value));
            shortInp.addEventListener('input', (e) => this.updateRow(i, 'shortName', e.target.value));
            if (del) del.onclick = () => this.removeRow(i);

            container.appendChild(div);
        });
    }

    async handleSave() {
        let valid = true;
        const models = [];

        for (let r of this.rows) {
            if (!r.typeId) { alert("Please select a Subject Type for all rows."); valid = false; break; }
            if (!r.name.trim()) { alert("Please enter Subject Names for all rows."); valid = false; break; }
            
            models.push({
                ID: r.id || 0,
                SubjectName: r.name.trim(),
                SubjectShortName: r.shortName ? r.shortName.trim() : '',
                SubjectTypeId: parseInt(r.typeId, 10),
                Status: true
            });
        }

        if (!valid) return;

        const saveBtn = this.modalEl.querySelector('#jsModalSaveBtn');
        saveBtn.disabled = true;
        saveBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Saving...';

        try {
            if (this.onSave) {
                await this.onSave(models);
                this.close();
            }
        } catch(e) { console.error(e); }
        finally {
            saveBtn.disabled = false;
            saveBtn.innerHTML = 'Save Subject Data';
        }
    }
}

window.SubjectMasterModal = SubjectMasterModal;
