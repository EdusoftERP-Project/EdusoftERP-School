class SubjectResourceMappingModal {
    constructor(options = {}) {
        this.service = options.service;
        this.onSaveComplete = options.onSaveComplete || null;
        this.modalId = 'mappingModal';
        this.modalEl = null;
        this.currentMappingId = 0;
        this.subjects = [];
        this.resources = [];
        this.init();
    }

    init() {
        if (document.getElementById(this.modalId)) document.getElementById(this.modalId).remove();

        const o = document.createElement('div');
        o.id = this.modalId;
        o.className = 'tt-modal-overlay';
        o.innerHTML = `
            <div class="tt-modal-container" style="max-width: 450px; width: 90%;">
                <div class="tt-modal-header">
                    <h3 id="jsMapModalTitle"><i class="fas fa-link"></i> Map Subject to Location</h3>
                    <button type="button" class="tt-modal-close" id="jsMapCloseBtn">&times;</button>
                </div>
                <div class="tt-modal-body">
                    <div style="display: flex; flex-direction: column; gap: 20px;">
                        
                        <div class="form-group">
                            <label class="tt-form-label">ACADEMIC SUBJECT <span style="color:red">*</span></label>
                            <div class="form-control-wrapper">
                                <select id="ddlMapSubject" class="form-control" style="padding-left: 40px;">
                                    <option value="">-- Loading Subjects --</option>
                                </select>
                                <i class="fas fa-book"></i>
                            </div>
                        </div>

                        <div class="form-group">
                            <label class="tt-form-label">ALLOCATED RESOURCE / ROOM <span style="color:red">*</span></label>
                            <div class="form-control-wrapper">
                                <select id="ddlMapResource" class="form-control" style="padding-left: 40px;">
                                    <option value="">-- Loading Resources --</option>
                                </select>
                                <i class="fas fa-location-dot"></i>
                            </div>
                        </div>

                    </div>
                </div>
                <div class="tt-modal-footer">
                    <button type="button" id="jsMapCancelBtn" class="btn-tt btn-tt-secondary" style="margin-top:0;">Cancel</button>
                    <button type="button" id="jsMapSaveBtn" class="btn-tt btn-tt-primary" style="margin-top:0;">Save Mapping</button>
                </div>
            </div>
        `;
        document.body.appendChild(o);
        this.modalEl = o;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsMapCloseBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsMapCancelBtn').addEventListener('click', () => this.close());
        this.modalEl.querySelector('#jsMapSaveBtn').addEventListener('click', () => this.handleSubmit());
    }

    async loadLists() {
        try {
            const [subjRes, resRes] = await Promise.all([
                this.service.getSubjects(),
                this.service.getAll()
            ]);

            this.subjects = subjRes.Success ? (subjRes.Data || []) : [];
            this.resources = resRes.Success ? (resRes.Data || []) : [];

            this.populateSelect('#ddlMapSubject', this.subjects, 'ID', 'SubjectName', 'Select Subject');
            this.populateSelect('#ddlMapResource', this.resources, 'ResourceId', 'ResourceName', 'Select Resource');
        } catch(e) { console.error(e); }
    }

    populateSelect(selector, list, idProp, nameProp, placeholder) {
        const el = this.modalEl.querySelector(selector);
        let h = `<option value="">-- ${placeholder} --</option>`;
        list.forEach(x => {
            h += `<option value="${x[idProp]}">${x[nameProp]}</option>`;
        });
        el.innerHTML = h;
    }

    async open() {
        this.currentMappingId = 0;
        this.modalEl.querySelector('#jsMapModalTitle').innerHTML = '<i class="fas fa-link"></i> Create Subject Mapping';
        this.modalEl.querySelector('#ddlMapSubject').value = '';
        this.modalEl.querySelector('#ddlMapResource').value = '';
        this.modalEl.classList.add('show');
        await this.loadLists();
    }

    async edit(item) {
        this.currentMappingId = item.Id;
        this.modalEl.querySelector('#jsMapModalTitle').innerHTML = '<i class="fas fa-edit"></i> Modify Assignment';
        this.modalEl.classList.add('show');
        await this.loadLists();
        
        this.modalEl.querySelector('#ddlMapSubject').value = item.SubjectId;
        this.modalEl.querySelector('#ddlMapResource').value = item.ResourceId;
    }

    close() { this.modalEl.classList.remove('show'); }

    async handleSubmit() {
        const sub = parseInt(this.modalEl.querySelector('#ddlMapSubject').value, 10);
        const res = parseInt(this.modalEl.querySelector('#ddlMapResource').value, 10);

        if (!sub || !res) { this.service.showToast("Please select both subject and resource.", "error"); return; }

        const btn = this.modalEl.querySelector('#jsMapSaveBtn');
        btn.disabled = true; btn.innerHTML = 'Processing...';

        try {
            const r = await this.service.saveMapping({ Id: this.currentMappingId, SubjectId: sub, ResourceId: res });
            if (r && r.Success) {
                this.service.showToast("Assignment saved.", "success");
                this.close();
                if (this.onSaveComplete) this.onSaveComplete();
            } else {
                this.service.showToast(r.Message, "error");
            }
        } catch (ex) { console.error(ex); } finally { btn.disabled = false; btn.innerHTML = 'Save Mapping'; }
    }
}
window.SubjectResourceMappingModal = SubjectResourceMappingModal;
