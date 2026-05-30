class ResourceListCard {
    constructor(options = {}) {
        this.containerId = options.containerId;
        this.containerEl = document.getElementById(this.containerId);
        this.service = options.service;
        this.onEdit = options.onEdit || null;
        this.onOpenModal = options.onOpenModal || null;
        this.activeModule = 'resource_master'; // Default
        this.resources = [];
        this.mappings = [];
    }

    render() {
        if (!this.containerEl) return;
        
        let title = "Resource Master";
        let btn = "Add Resource";
        let ph = "Search resources...";
        let cols = `<th style="width: 60px;">Sr</th><th>Resource Name</th><th>Type</th><th>Capacity</th><th style="width: 160px; text-align: center;">Actions</th>`;

        if (this.activeModule === 'subject_resource_mapping') {
            title = "Subject Resource Assignment";
            btn = "New Assignment";
            ph = "Search subjects or resources...";
            cols = `<th style="width: 60px;">Sr</th><th>Subject Name</th><th>Allocated Location</th><th style="width: 160px; text-align: center;">Actions</th>`;
        } else if (this.activeModule === 'teacher_availability') {
            this.renderAvailabilitySkeleton();
            return;
        } else if (this.activeModule === 'teacher_constraint_rule') {
            this.renderConstraintSkeleton();
            return;
        }

        const icon = this.activeModule === 'subject_resource_mapping' ? 'fa-map-marked-alt' : 'fa-cubes';
        
        this.containerEl.innerHTML = `
            <div class="tt-card-header">
                <i class="fas ${icon}"></i>
                <h2>${title}</h2>
            </div>
            <div class="tt-card-body">
                <div class="list-filters" style="display: flex; gap: 15px; margin-bottom: 20px;">
                    <div class="search-wrapper" style="flex: 1; position: relative;">
                        <input type="text" id="jsSearchRes" class="search-control" placeholder="${ph}" style="width: 100%; padding-left: 40px;" />
                        <i class="fas fa-search" style="position: absolute; left: 15px; top: 14px; color: #94a3b8;"></i>
                    </div>
                    <button type="button" id="jsNewResBtn" class="btn-tt btn-tt-primary" style="width: auto; flex: 0 0 auto !important; margin-top: 0; padding-left: 25px; padding-right: 25px;">
                        <i class="fas fa-plus-circle"></i> ${btn}
                    </button>
                </div>

                <div id="jsResTableLoader" class="table-loader-overlay" style="display: none;">
                    <div class="spinner"></div>
                    <span>Loading records...</span>
                </div>

                <div class="table-responsive">
                    <table class="tt-table">
                        <thead>
                            <tr>${cols}</tr>
                        </thead>
                        <tbody id="jsResTableBody">
                            <tr><td colspan="5" style="text-align:center; color:#64748b; padding:30px;">No records loaded yet.</td></tr>
                        </tbody>
                    </table>
                </div>
            </div>
        `;

        this.bindEvents();
    }

    renderAvailabilitySkeleton() {
        this.containerEl.innerHTML = `
            <div class="tt-card-header">
                <i class="fas fa-calendar-check"></i>
                <h2>Teacher Availability Manager</h2>
            </div>
            <div class="tt-card-body">
                <div class="list-filters" style="display:flex; gap:15px; margin-bottom:20px;">
                    <div class="search-wrapper" style="flex:1; max-width: 350px; position:relative;">
                        <input type="text" id="jsSearchRes" class="search-control" placeholder="Search Teacher Name..." style="width:100%; padding-left:40px;" />
                        <i class="fas fa-search" style="position:absolute; left:15px; top:14px; color:#94a3b8;"></i>
                    </div>
                    <div style="display:flex; gap:10px;">
                        <button type="button" id="btnSelectAllAvail" class="btn-tt btn-tt-secondary" style="margin-top:0; width:auto;"><i class="fas fa-check-double"></i> Select All</button>
                        <button type="button" id="btnSaveAvail" class="btn-tt btn-tt-primary" style="margin-top:0; width:auto;"><i class="fas fa-cloud-upload-alt"></i> Save Settings</button>
                    </div>
                </div>
                <div id="jsResTableLoader" class="table-loader-overlay" style="display: none;"><div class="spinner"></div><span>Loading data...</span></div>
                <div class="table-responsive" style="max-height: 600px; overflow-y: auto; border: 1px solid #e2e8f0; border-radius: 8px;">
                    <table class="tt-table sticky-header" style="margin-bottom:0;">
                        <thead style="position: sticky; top: 0; z-index: 10; background:white;">
                            <tr>
                                <th style="width:60px">Sr</th>
                                <th>Teacher Name</th>
                                <th style="text-align:center; width:80px;">Mon</th>
                                <th style="text-align:center; width:80px;">Tue</th>
                                <th style="text-align:center; width:80px;">Wed</th>
                                <th style="text-align:center; width:80px;">Thu</th>
                                <th style="text-align:center; width:80px;">Fri</th>
                                <th style="text-align:center; width:80px;">Sat</th>
                            </tr>
                        </thead>
                        <tbody id="jsResTableBody"></tbody>
                    </table>
                </div>
            </div>
        `;
        this.bindEvents();
        
        // Attach special buttons for availability
        const sa = this.containerEl.querySelector('#btnSelectAllAvail');
        if(sa) sa.onclick = () => { this.containerEl.querySelectorAll('input[type="checkbox"].js-teach-avail').forEach(c => c.checked = true); };
        
        const sv = this.containerEl.querySelector('#btnSaveAvail');
        if(sv) sv.onclick = () => { this.handleSaveAvailability(); };
    }

    renderConstraintSkeleton() {
        this.containerEl.innerHTML = `
            <div class="tt-card-header">
                <i class="fas fa-sliders-h"></i>
                <h2>Teacher Constraint Rules</h2>
            </div>
            <div class="tt-card-body">
                <div class="list-filters" style="display:flex; justify-content:space-between; align-items:center; gap:15px; margin-bottom:20px;">
                    <div class="search-wrapper" style="flex:1; max-width: 350px; position:relative;">
                        <input type="text" id="jsSearchRes" class="search-control" placeholder="Search Rules..." style="width:100%; padding-left:40px;" />
                        <i class="fas fa-search" style="position:absolute; left:15px; top:14px; color:#94a3b8;"></i>
                    </div>
                    <button type="button" id="jsNewConstraintBtn" class="btn-tt btn-tt-primary" style="margin:0; width:160px !important; min-width:160px !important; flex:none !important; white-space:nowrap;"><i class="fas fa-plus-circle"></i> Add Rule</button>
                </div>
                <div id="jsResTableLoader" class="table-loader-overlay" style="display: none;"><div class="spinner"></div><span>Loading data...</span></div>
                <div class="table-responsive">
                    <table class="tt-table">
                        <thead>
                            <tr>
                                <th style="width:60px">Sr</th>
                                <th>Teacher Name</th>
                                <th>Constraint Rule / Preference</th>
                                <th style="width:120px; text-align:center;">Actions</th>
                            </tr>
                        </thead>
                        <tbody id="jsResTableBody"></tbody>
                    </table>
                </div>
            </div>
        `;
        this.bindEvents();
        const nb = this.containerEl.querySelector('#jsNewConstraintBtn');
        if (nb && this.onOpenModal) nb.onclick = () => this.onOpenModal();
    }

    bindEvents() {
        const searchInput = this.containerEl.querySelector('#jsSearchRes');
        if (searchInput) {
            searchInput.addEventListener('input', (e) => this.filterTable(e.target.value.toLowerCase().trim()));
        }

        const btn = this.containerEl.querySelector('#jsNewResBtn');
        if (btn && this.onOpenModal) {
            btn.addEventListener('click', () => this.onOpenModal());
        }
    }

    async load() {
        if (!this.service) return;
        const l = this.containerEl.querySelector('#jsResTableLoader');
        if (l) l.style.display = 'flex';

        try {
            if (this.activeModule === 'resource_master') {
                const r = await this.service.getAll();
                this.resources = (r && r.Success) ? (r.Data || []) : [];
                this.renderRows(this.resources);
            } else if (this.activeModule === 'subject_resource_mapping') {
                const r = await this.service.getMappings();
                this.mappings = (r && r.Success) ? (r.Data || []) : [];
                this.renderRows(this.mappings);
            } else if (this.activeModule === 'teacher_availability') {
                const r = await this.service.getAvailability();
                this.availabilityData = (r && r.Success) ? (r.Data || []) : [];
                this.renderRows(this.availabilityData);
            } else {
                const r = await this.service.getConstraints();
                this.constraintData = (r && r.Success) ? (r.Data || []) : [];
                this.renderRows(this.constraintData);
            }
        } catch (err) {
            console.error(err);
            this.containerEl.querySelector('#jsResTableBody').innerHTML = `<tr><td colspan="8" style="text-align:center; color:#ef4444;">Failed to load data.</td></tr>`;
        } finally {
            if (l) l.style.display = 'none';
        }
    }

    renderRows(list) {
        if (this.activeModule === 'resource_master') {
            this.renderResourceRows(list);
        } else if (this.activeModule === 'subject_resource_mapping') {
            this.renderMappingRows(list);
        } else if (this.activeModule === 'teacher_availability') {
            this.renderAvailabilityRows(list);
        } else {
            this.renderConstraintRows(list);
        }
    }

    renderResourceRows(list) {
        const tbody = this.containerEl.querySelector('#jsResTableBody');
        if (!tbody) return;
        if (list.length === 0) { tbody.innerHTML = `<tr><td colspan="5" style="text-align:center; padding:30px; color:#64748b;"><i class="fas fa-info-circle"></i> No resources found.</td></tr>`; return; }
        tbody.innerHTML = '';
        list.forEach((item, i) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${i + 1}</td>
                <td style="font-weight: 700; color: #1e293b;">${item.ResourceName}</td>
                <td><span class="badge" style="background:#f1f5f9; color:#475569; border:1px solid #e2e8f0; font-size:11px; font-weight:600;">${item.ResourceType || 'N/A'}</span></td>
                <td style="font-weight:600; color:#0f172a;">${item.Capacity || 0}</td>
                <td>
                    <div class="action-group" style="display:flex; gap:8px; justify-content:center;">
                        <button type="button" class="btn-action btn-edit js-edit" title="Edit"><i class="fas fa-pen"></i></button>
                        <button type="button" class="btn-action btn-delete js-delete" title="Delete"><i class="fas fa-trash"></i></button>
                    </div>
                </td>`;
            tr.querySelector('.js-edit').onclick = () => { if (this.onEdit) this.onEdit(item); };
            tr.querySelector('.js-delete').onclick = () => { this.handleDelete(item.ResourceId); };
            tbody.appendChild(tr);
        });
    }

    renderMappingRows(list) {
        const tbody = this.containerEl.querySelector('#jsResTableBody');
        if (!tbody) return;
        if (list.length === 0) { tbody.innerHTML = `<tr><td colspan="4" style="text-align:center; padding:30px; color:#64748b;"><i class="fas fa-info-circle"></i> No subject mapping assignments found.</td></tr>`; return; }
        tbody.innerHTML = '';
        list.forEach((item, i) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${i + 1}</td>
                <td style="font-weight: 700; color: #1e293b;">${item.SubjectName}</td>
                <td><span class="badge" style="background:#e0f2fe; color:#0369a1; border:1px solid #bae6fd; font-weight:600;"><i class="fas fa-location-dot" style="margin-right:4px;"></i> ${item.ResourceName}</span></td>
                <td>
                    <div class="action-group" style="display:flex; gap:8px; justify-content:center;">
                        <button type="button" class="btn-action btn-edit js-edit" title="Edit"><i class="fas fa-pen"></i></button>
                        <button type="button" class="btn-action btn-delete js-delete" title="Delete"><i class="fas fa-trash"></i></button>
                    </div>
                </td>`;
            tr.querySelector('.js-edit').onclick = () => { if (this.onEdit) this.onEdit(item); };
            tr.querySelector('.js-delete').onclick = () => { this.handleDeleteMapping(item.Id); };
            tbody.appendChild(tr);
        });
    }

    renderAvailabilityRows(list) {
        const tbody = this.containerEl.querySelector('#jsResTableBody');
        if (!tbody) return;
        tbody.innerHTML = '';
        
        // Re-group by teacher to build row grid
        const teachers = {};
        const ids = [];
        list.forEach(d => {
            if (!teachers[d.TeacherId]) {
                teachers[d.TeacherId] = { id: d.TeacherId, name: d.TeacherName, days: {} };
                ids.push(d.TeacherId);
            }
            teachers[d.TeacherId].days[d.DayId] = d.IsAvailable;
        });

        if (ids.length === 0) { tbody.innerHTML = `<tr><td colspan="8" style="text-align:center; padding:30px;">No records.</td></tr>`; return; }
        
        ids.forEach((tid, i) => {
            const t = teachers[tid];
            const tr = document.createElement('tr');
            tr.className = 'js-teach-row';
            tr.setAttribute('data-tid', tid);
            let tds = `<td>${i + 1}</td><td style="font-weight:700; color:#1e293b;">${t.name}</td>`;
            for (let day = 1; day <= 6; day++) {
                const active = t.days[day] !== false;
                tds += `<td style="text-align:center;">
                    <label class="tt-checkbox" style="margin:0 auto; display:flex; justify-content:center;">
                        <input type="checkbox" class="js-teach-avail" data-day="${day}" ${active ? 'checked' : ''} />
                        <span class="checkmark" style="border-radius:4px; height:20px; width:20px;"></span>
                    </label>
                </td>`;
            }
            tr.innerHTML = tds;
            tbody.appendChild(tr);
        });
    }

    renderConstraintRows(list) {
        const tbody = this.containerEl.querySelector('#jsResTableBody');
        if (!tbody) return;
        tbody.innerHTML = '';

        if (list.length === 0) { tbody.innerHTML = `<tr><td colspan="4" style="text-align:center; padding:30px;">No active constraints setup.</td></tr>`; return; }

        list.forEach((item, i) => {
            const tr = document.createElement('tr');
            let label = item.RuleType === 'FIRST_LECTURE' ? 'First Lecture Preference' : 'Last Lecture Preference';
            let clr = item.RuleType === 'FIRST_LECTURE' ? '#059669' : '#4f46e5';
            let bg = item.RuleType === 'FIRST_LECTURE' ? '#d1fae5' : '#e0e7ff';

            tr.innerHTML = `
                <td>${i + 1}</td>
                <td style="font-weight:700; color:#1e293b;">${item.TeacherName}</td>
                <td>
                    <span class="badge" style="background:${bg}; color:${clr}; font-weight:600;">
                        <i class="fas fa-tag" style="margin-right:5px;"></i> ${label}
                    </span>
                </td>
                <td>
                    <div class="action-group" style="display:flex; justify-content:center; gap:8px;">
                        <button type="button" class="btn-action btn-edit js-edit-tc" title="Edit"><i class="fas fa-edit"></i></button>
                        <button type="button" class="btn-action btn-delete js-del-tc" title="Delete"><i class="fas fa-trash"></i></button>
                    </div>
                </td>
            `;
            tr.querySelector('.js-edit-tc').onclick = () => { if(this.onEdit) this.onEdit(item); };
            tr.querySelector('.js-del-tc').onclick = () => this.handleDeleteConstraint(item.Id);
            tbody.appendChild(tr);
        });
    }

    filterTable(q) {
        if (!q) {
            if (this.activeModule === 'resource_master') this.renderRows(this.resources);
            else if (this.activeModule === 'subject_resource_mapping') this.renderRows(this.mappings);
            else if (this.activeModule === 'teacher_availability') this.renderRows(this.availabilityData);
            else this.renderRows(this.constraintData);
            return;
        }
        if (this.activeModule === 'resource_master') {
            const filtered = this.resources.filter(x => 
                (x.ResourceName && x.ResourceName.toLowerCase().includes(q)) ||
                (x.ResourceType && x.ResourceType.toLowerCase().includes(q))
            );
            this.renderRows(filtered);
        } else if (this.activeModule === 'subject_resource_mapping') {
            const filtered = this.mappings.filter(x => 
                (x.SubjectName && x.SubjectName.toLowerCase().includes(q)) ||
                (x.ResourceName && x.ResourceName.toLowerCase().includes(q))
            );
            this.renderRows(filtered);
        } else if (this.activeModule === 'teacher_availability') {
            const filtered = this.availabilityData.filter(x => x.TeacherName && x.TeacherName.toLowerCase().includes(q));
            this.renderRows(filtered);
        } else {
            const filtered = this.constraintData.filter(x => x.TeacherName && x.TeacherName.toLowerCase().includes(q));
            this.renderRows(filtered);
        }
    }

    async handleSaveAvailability() {
        const rows = this.containerEl.querySelectorAll('.js-teach-row');
        const updates = [];
        rows.forEach(row => {
            const tid = parseInt(row.getAttribute('data-tid'), 10);
            row.querySelectorAll('.js-teach-avail').forEach(chk => {
                updates.push({
                    TeacherId: tid,
                    DayId: parseInt(chk.getAttribute('data-day'), 10),
                    IsAvailable: chk.checked
                });
            });
        });

        const btn = this.containerEl.querySelector('#btnSaveAvail');
        btn.disabled = true; btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Processing...';
        try {
            const r = await this.service.saveAvailability(updates);
            if (r && r.Success) this.service.showToast("Availability Saved.", "success");
            else this.service.showToast(r.Message, "error");
        } catch(e) { console.error(e); } finally { btn.disabled = false; btn.innerHTML = '<i class="fas fa-cloud-upload-alt"></i> Save Settings'; }
    }

    async handleDeleteConstraint(id) {
        if (!confirm("Are you sure you want to delete this constraint?")) return;
        try {
            const res = await this.service.deleteConstraint(id);
            if (res && res.Success) {
                this.service.showToast("Deleted successfully.", "success");
                this.load();
            } else {
                this.service.showToast(res.Message, "error");
            }
        } catch(e) { console.error(e); }
    }

    async handleDelete(id) {
        if (!confirm("Are you sure you want to delete this resource?")) return;
        try {
            const r = await this.service.delete(id);
            if (r && r.Success) {
                this.service.showToast("Resource deleted successfully.", "success");
                this.load();
            } else {
                this.service.showToast(r.Message || "Delete failed.", "error");
            }
        } catch (ex) { console.error(ex); }
    }

    async handleDeleteMapping(id) {
        if (!confirm("Are you sure you want to remove this assignment?")) return;
        try {
            const r = await this.service.deleteMapping(id);
            if (r && r.Success) {
                this.service.showToast("Assignment removed successfully.", "success");
                this.load();
            } else {
                this.service.showToast(r.Message || "Delete failed.", "error");
            }
        } catch (ex) { console.error(ex); }
    }
}

window.ResourceListCard = ResourceListCard;
