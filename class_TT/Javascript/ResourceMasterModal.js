class ResourceMasterModal {
    constructor(options = {}) {
        this.service = options.service;
        this.onSaveComplete = options.onSaveComplete || null;
        this.modalId = 'resourceMasterModal';
        this.modalEl = null;
        this.currentResourceId = 0;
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
            <div class="tt-modal-container" style="max-width: 450px; width: 90%;">
                <div class="tt-modal-header">
                    <h3 id="jsResModalTitle"><i class="fas fa-cube"></i> Create Resource</h3>
                    <button type="button" class="tt-modal-close" id="jsResCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body">
                    <div style="display: flex; flex-direction: column; gap: 20px;">
                        
                        <div class="form-group">
                            <label class="tt-form-label">RESOURCE NAME <span style="color:red">*</span></label>
                            <div class="form-control-wrapper">
                                <input type="text" id="txtResName" class="form-control js-name-field" placeholder="e.g., Computer Lab A, Playground" style="padding-left: 40px;" autocomplete="off" />
                                <i class="fas fa-building"></i>
                            </div>
                        </div>

                        <div class="form-group">
                            <label class="tt-form-label">RESOURCE TYPE</label>
                            <div class="form-control-wrapper">
                                <select id="ddlResType" class="form-control" style="padding-left: 40px;">
                                    <option value="">-- SELECT TYPE --</option>
                                    <option value="LAB">LAB</option>
                                    <option value="GROUND">GROUND</option>
                                    <option value="AUDITORIUM">AUDITORIUM</option>
                                    <option value="CLASSROOM">CLASSROOM</option>
                                    <option value="OTHER">OTHER</option>
                                </select>
                                <i class="fas fa-list-ul"></i>
                            </div>
                        </div>

                        <div class="form-group">
                            <label class="tt-form-label">CAPACITY (OPTIONAL)</label>
                            <div class="form-control-wrapper">
                                <input type="number" id="numResCapacity" class="form-control" placeholder="e.g., 40" min="0" style="padding-left: 40px;" />
                                <i class="fas fa-users"></i>
                            </div>
                        </div>

                    </div>
                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsResCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top:0;">Cancel</button>
                    <button type="button" id="jsResSaveBtn" class="btn-tt btn-tt-primary" style="margin-top:0;">Save Resource</button>
                </div>
            </div>
        `;

        document.body.appendChild(overlay);
        this.modalEl = overlay;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsResCloseBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsResCancelBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsResSaveBtn').addEventListener('click', () => this.handleSubmit());
    }

    async handleSubmit() {
        const name = this.modalEl.querySelector('#txtResName').value.trim();
        const type = this.modalEl.querySelector('#ddlResType').value;
        const cap = parseInt(this.modalEl.querySelector('#numResCapacity').value, 10) || 0;

        if (!name) {
            this.service.showToast("Resource name is mandatory.", "error");
            this.modalEl.querySelector('#txtResName').focus();
            return;
        }

        const btn = this.modalEl.querySelector('#jsResSaveBtn');
        btn.disabled = true;
        btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Processing...';

        const model = {
            ResourceId: this.currentResourceId,
            ResourceName: name,
            ResourceType: type,
            Capacity: cap,
            Status: true
        };

        try {
            const response = await this.service.save(model);
            if (response && response.Success) {
                this.service.showToast(response.Message, "success");
                this.close();
                if (this.onSaveComplete) this.onSaveComplete();
            } else {
                this.service.showToast(response.Message || "Action failed.", "error");
            }
        } catch (err) {
            console.error(err);
            this.service.showToast("A connection error occurred.", "error");
        } finally {
            btn.disabled = false;
            btn.innerHTML = "Save Resource";
        }
    }

    open() {
        this.currentResourceId = 0;
        this.modalEl.querySelector('#jsResModalTitle').innerHTML = '<i class="fas fa-plus-circle"></i> Create New Resource';
        this.resetForm();
        this.modalEl.classList.add('show');
    }

    edit(item) {
        this.currentResourceId = item.ResourceId;
        this.modalEl.querySelector('#jsResModalTitle').innerHTML = '<i class="fas fa-pen"></i> Edit Resource';
        this.modalEl.querySelector('#txtResName').value = item.ResourceName || "";
        this.modalEl.querySelector('#ddlResType').value = item.ResourceType || "";
        this.modalEl.querySelector('#numResCapacity').value = item.Capacity || "";
        this.modalEl.classList.add('show');
    }

    close() {
        this.modalEl.classList.remove('show');
    }

    resetForm() {
        this.modalEl.querySelector('#txtResName').value = '';
        this.modalEl.querySelector('#ddlResType').value = '';
        this.modalEl.querySelector('#numResCapacity').value = '';
    }
}

window.ResourceMasterModal = ResourceMasterModal;
