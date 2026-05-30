class TimeTableSelectionModal {
    constructor(options = {}) {
        this.service = options.service;
        this.onProceed = options.onProceed || null;
        this.modalId = 'ttSelectionModal';
        this.modalEl = null;
        this.init();
    }

    init() {
        if(document.getElementById(this.modalId)) document.getElementById(this.modalId).remove();
        const o = document.createElement('div');
        o.id = this.modalId;
        o.className = 'tt-modal-overlay';
        o.innerHTML = `
            <div class="tt-modal-container" style="max-width: 380px !important; width: 380px !important;">
                <div class="tt-modal-header" style="padding: 15px 20px; background: #f8fafc; border-bottom: 1px solid #e2e8f0;">
                    <h3 style="margin: 0; font-size: 16px;"><i class="fas fa-cog" style="color: #4f46e5;"></i> Configure Setup</h3>
                    <button type="button" class="tt-modal-close" id="jsSelClose" style="top: 12px;">&times;</button>
                </div>
                <div class="tt-modal-body" style="padding: 20px; background: #ffffff;">
                    <div style="display: flex; flex-direction: column; gap: 12px;">
                        
                        <div class="form-group" style="margin-bottom: 0;">
                            <label class="tt-form-label" style="font-size: 11px; letter-spacing: 0.5px;">BATCH CODE <span style="color:red">*</span></label>
                            <div class="form-control-wrapper">
                                <select id="ddlSelBatch" class="form-control" style="padding-left: 42px; height: 42px;"><option value="">-- Select Batch --</option></select>
                                <i class="fas fa-layer-group"></i>
                            </div>
                        </div>

                        <div class="form-group" style="margin-bottom: 0;">
                            <label class="tt-form-label" style="font-size: 11px; letter-spacing: 0.5px;">CLASS / STD <span style="color:red">*</span></label>
                            <div class="form-control-wrapper">
                                <select id="ddlSelClass" class="form-control" style="padding-left: 42px; height: 42px;"><option value="">-- Select Class --</option></select>
                                <i class="fas fa-graduation-cap"></i>
                            </div>
                        </div>

                        <div class="form-group" style="margin-bottom: 0;">
                            <label class="tt-form-label" style="font-size: 11px; letter-spacing: 0.5px;">DIVISION <span style="color:red">*</span></label>
                            <div class="form-control-wrapper">
                                <select id="ddlSelDiv" class="form-control" style="padding-left: 42px; height: 42px;"><option value="">-- Select Division --</option></select>
                                <i class="fas fa-users"></i>
                            </div>
                        </div>

                    </div>
                </div>
                <div class="tt-modal-footer" style="padding: 15px 20px; background: #f8fafc; border-top: 1px solid #e2e8f0; justify-content: flex-end; gap: 10px;">
                    <button type="button" id="jsSelCancel" class="btn-tt btn-tt-secondary" style="margin:0;">Cancel</button>
                    <button type="button" id="jsSelNext" class="btn-tt btn-tt-primary" style="margin:0;">Load Constraints & Build <i class="fas fa-arrow-right" style="margin-left:5px;"></i></button>
                </div>
            </div>
        `;
        document.body.appendChild(o);
        this.modalEl = o;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsSelClose').onclick = () => this.close();
        this.modalEl.querySelector('#jsSelCancel').onclick = () => this.close();
        this.modalEl.querySelector('#jsSelNext').onclick = () => this.submit();

        const batch = this.modalEl.querySelector('#ddlSelBatch');
        const cls = this.modalEl.querySelector('#ddlSelClass');

        // Standard cascades reused from common service
        batch.onchange = async () => {
            cls.innerHTML = '<option value="">-- Loading --</option>';
            try {
                const r = await this.service.post("GetClassNames", { batchCode: batch.value });
                if(r && r.Success) {
                    let h = '<option value="">-- Select Class --</option>';
                    (r.Data || []).forEach(x => { h += `<option value="${x}">${x}</option>`; });
                    cls.innerHTML = h;
                }
            } catch(e) {
                console.error(e);
                cls.innerHTML = '<option value="">-- Load Error --</option>';
                this.service.showToast("Failed to fetch Class list.", "error");
            }
        };

        cls.onchange = async () => {
            const div = this.modalEl.querySelector('#ddlSelDiv');
            div.innerHTML = '<option value="">-- Loading --</option>';
            try {
                const r = await this.service.post("GetDivisions", { batchCode: batch.value, className: cls.value });
                if(r && r.Success) {
                    let h = '<option value="">-- Select Division --</option>';
                    (r.Data || []).forEach(x => { h += `<option value="${x}">${x}</option>`; });
                    div.innerHTML = h;
                }
            } catch(e) {
                console.error(e);
                div.innerHTML = '<option value="">-- Load Error --</option>';
                this.service.showToast("Failed to fetch Divisions list.", "error");
            }
        };
    }

    async open() {
        this.modalEl.classList.add('show');
        // Pre-load batches
        const b = this.modalEl.querySelector('#ddlSelBatch');
        b.innerHTML = '<option value="">-- Loading --</option>';
        try {
            const r = await this.service.post("GetBatchCodes", {});
            if(r && r.Success) {
                let h = '<option value="">-- Select Batch --</option>';
                (r.Data || []).forEach(x => { h += `<option value="${x}">${x}</option>`; });
                b.innerHTML = h;
            }
        } catch(e) { 
            console.error(e);
            b.innerHTML = '<option value="">-- Load Error --</option>';
            this.service.showToast("Unable to pre-load Batch list.", "error");
        }
    }

    close() { this.modalEl.classList.remove('show'); }

    async submit() {
        const b = this.modalEl.querySelector('#ddlSelBatch').value;
        const c = this.modalEl.querySelector('#ddlSelClass').value;
        const d = this.modalEl.querySelector('#ddlSelDiv').value;

        if(!b || !c || !d) { this.service.showToast("Please select all fields", "error"); return; }

        const btn = this.modalEl.querySelector('#jsSelNext');
        btn.disabled = true; btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Loading Data...';

        try {
            const r = await this.service.getConfigPackage(b, c, d);
            if(r && r.Success) {
                this.service.showToast("Constraints aggregated successfully.", "success");
                this.close();
                if(this.onProceed) {
                    this.onProceed({
                        batch: b, className: c, division: d,
                        config: r.Data
                    });
                }
            } else {
                this.service.showToast(r.Message || "Failure during aggregation", "error");
            }
        } catch(e) { 
            console.error(e); 
            this.service.showToast(e.message || "An error occurred while connecting to the server.", "error"); 
        } finally { btn.disabled = false; btn.innerHTML = 'Load Constraints & Build <i class="fas fa-arrow-right" style="margin-left:5px;"></i>'; }
    }
}
window.TimeTableSelectionModal = TimeTableSelectionModal;
