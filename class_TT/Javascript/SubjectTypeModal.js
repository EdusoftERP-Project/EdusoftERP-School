/**
 * SubjectTypeModal - Manages the creation and viewing of Subject Types (e.g. Scholastic, Non-Scholastic)
 */
class SubjectTypeModal {
    constructor(options = {}) {
        this.modalId = 'subjectTypeModal';
        this.service = options.service || null;
        this.onSave = options.onSave || null;
        this.modalEl = null;
        this.editModeId = null;

        this.injectMarkup();
    }

    injectMarkup() {
        const existing = document.getElementById(this.modalId);
        if (existing) existing.remove();

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 500px;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-tags"></i> Subject Type Details</h3>
                    <button type="button" class="tt-modal-close" id="jsTypeCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body">
                    <div class="form-group" style="margin-bottom: 16px;">
                        <label for="txtTypeName">Subject Type Name <span style="color:#ef4444;">*</span></label>
                        <div class="form-control-wrapper">
                            <input type="text" id="txtTypeName" class="form-control" placeholder="e.g. Scholastic, Co-Scholastic" maxlength="100" required style="padding-left: 40px;" />
                            <i class="fas fa-tag"></i>
                        </div>
                    </div>
                    
                    <div class="form-group" style="margin-bottom: 16px;">
                        <label for="txtDescription">Description</label>
                        <div class="form-control-wrapper">
                            <textarea id="txtDescription" class="form-control" rows="3" placeholder="Optional description..." maxlength="250" style="padding-left: 40px; padding-top: 10px; min-height: 80px; resize: vertical;"></textarea>
                            <i class="fas fa-align-left" style="top: 12px;"></i>
                        </div>
                    </div>

                    <div class="form-group" style="display: flex; align-items: center; gap: 10px; margin-bottom: 10px;">
                        <input type="checkbox" id="chkIsActive" checked style="width: 18px; height: 18px; cursor: pointer;" />
                        <label for="chkIsActive" style="margin: 0; font-weight: 600; cursor: pointer;">Is Active?</label>
                    </div>
                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsTypeCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top: 0;">Cancel</button>
                    <button type="button" id="jsTypeSaveBtn" class="btn-tt btn-tt-primary" style="margin-top: 0;">Save Subject Type</button>
                </div>
            </div>
        `;
        document.body.appendChild(overlay);
        this.modalEl = overlay;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsTypeCloseBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsTypeCancelBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsTypeSaveBtn').addEventListener('click', () => this.handleSave());
    }

    open(existingItem = null) {
        const titleEl = this.modalEl.querySelector('.tt-modal-header h3');
        const saveBtn = this.modalEl.querySelector('#jsTypeSaveBtn');
        
        const txtName = this.modalEl.querySelector('#txtTypeName');
        const txtDesc = this.modalEl.querySelector('#txtDescription');
        const chkActive = this.modalEl.querySelector('#chkIsActive');

        // Reset UI
        txtName.value = '';
        txtDesc.value = '';
        chkActive.checked = true;
        this.editModeId = null;
        txtName.disabled = false;
        txtDesc.disabled = false;
        chkActive.disabled = false;
        saveBtn.style.display = 'block';

        if (existingItem) {
            this.editModeId = existingItem.ID;
            txtName.value = existingItem.TypeName;
            txtDesc.value = existingItem.Description || '';
            chkActive.checked = existingItem.IsActive;
            titleEl.innerHTML = '<i class="fas fa-edit"></i> Edit Subject Type';
        } else {
            titleEl.innerHTML = '<i class="fas fa-plus-circle"></i> Add Subject Type';
        }

        this.modalEl.classList.add('show');
        setTimeout(() => txtName.focus(), 300);
    }

    view(item) {
        this.open(item);
        const titleEl = this.modalEl.querySelector('.tt-modal-header h3');
        const saveBtn = this.modalEl.querySelector('#jsTypeSaveBtn');
        
        titleEl.innerHTML = '<i class="fas fa-eye"></i> View Subject Type';
        saveBtn.style.display = 'none';

        this.modalEl.querySelector('#txtTypeName').disabled = true;
        this.modalEl.querySelector('#txtDescription').disabled = true;
        this.modalEl.querySelector('#chkIsActive').disabled = true;
    }

    close() {
        this.modalEl.classList.remove('show');
    }

    async handleSave() {
        const name = this.modalEl.querySelector('#txtTypeName').value.trim();
        const desc = this.modalEl.querySelector('#txtDescription').value.trim();
        const isActive = this.modalEl.querySelector('#chkIsActive').checked;

        if (!name) {
            this.service.showToast("Subject Type Name is required.", "error");
            this.modalEl.querySelector('#txtTypeName').focus();
            return;
        }

        const saveBtn = this.modalEl.querySelector('#jsTypeSaveBtn');
        saveBtn.disabled = true;
        saveBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Saving...';

        const model = {
            ID: this.editModeId || 0,
            TypeName: name,
            Description: desc,
            IsActive: isActive
        };

        try {
            const response = await this.service.saveSubjectType(model);
            if (response && response.Success) {
                this.service.showToast(response.Message, "success");
                if (this.onSave) this.onSave();
                this.close();
            } else {
                this.service.showToast(response ? response.Message : "Save failed.", "error");
            }
        } catch (err) {
            console.error(err);
            this.service.showToast("Server error saving Subject Type.", "error");
        } finally {
            saveBtn.disabled = false;
            saveBtn.innerHTML = 'Save Subject Type';
        }
    }
}

window.SubjectTypeModal = SubjectTypeModal;
