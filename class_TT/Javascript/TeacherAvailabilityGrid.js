class TeacherAvailabilityGrid {
    constructor(options = {}) {
        this.containerEl = document.getElementById(options.containerId);
        this.service = options.service;
        this.teachers = {}; // Grouped by TeacherId
        this.orderedTeacherIds = []; // For sorting
        this.init();
    }

    async init() {
        this.renderSkeleton();
        await this.load();
    }

    renderSkeleton() {
        if (!this.containerEl) return;
        this.containerEl.innerHTML = `
            <div class="tt-card-header">
                <i class="fas fa-calendar-check"></i>
                <h2>Teacher Availability Manager</h2>
            </div>
            <div class="tt-card-body">
                <div class="list-filters" style="display:flex; justify-content:space-between; gap:15px; margin-bottom:20px;">
                    <div class="search-wrapper" style="flex:1; max-width: 350px; position:relative;">
                        <input type="text" id="txtTeachSearch" class="search-control" placeholder="Search Teacher Name..." style="width:100%; padding-left:40px;" />
                        <i class="fas fa-search" style="position:absolute; left:15px; top:14px; color:#94a3b8;"></i>
                    </div>
                    <div style="display:flex; gap:10px;">
                        <button type="button" id="btnSelectAll" class="btn-tt btn-tt-secondary" style="margin-top:0; width:auto;"><i class="fas fa-check-double"></i> Check All</button>
                        <button type="button" id="btnSaveAvail" class="btn-tt btn-tt-primary" style="margin-top:0; width:auto;"><i class="fas fa-cloud-upload-alt"></i> Save Settings</button>
                    </div>
                </div>

                <div id="jsLoader" class="table-loader-overlay" style="display:none;"><div class="spinner"></div><span>Loading teachers...</span></div>

                <div class="table-responsive" style="max-height: 650px; overflow-y: auto; border-radius:8px; border: 1px solid #e2e8f0;">
                    <table class="tt-table sticky-header" style="margin-bottom:0;">
                        <thead style="position: sticky; top: 0; z-index: 10; background:#fff;">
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
                        <tbody id="jsBody"></tbody>
                    </table>
                </div>
            </div>
        `;
        this.bindStaticEvents();
    }

    bindStaticEvents() {
        const s = this.containerEl.querySelector('#txtTeachSearch');
        if(s) s.addEventListener('input', (e) => this.filterRows(e.target.value.toLowerCase().trim()));
        this.containerEl.querySelector('#btnSaveAvail').addEventListener('click', () => this.handleSave());
        
        this.containerEl.querySelector('#btnSelectAll').addEventListener('click', () => {
            const checks = this.containerEl.querySelectorAll('input[type="checkbox"].js-avail');
            checks.forEach(c => c.checked = true);
        });
    }

    async load() {
        const l = this.containerEl.querySelector('#jsLoader');
        if(l) l.style.display = 'flex';
        try {
            const r = await this.service.get();
            if (r && r.Success) {
                this.parseData(r.Data || []);
                this.renderRows();
            } else {
                this.containerEl.querySelector('#jsBody').innerHTML = `<tr><td colspan="8" style="color:red;text-align:center;padding:30px;">${r.Message || "Fail"}</td></tr>`;
            }
        } catch (e) { console.error(e); } finally { if(l) l.style.display = 'none'; }
    }

    parseData(data) {
        this.teachers = {};
        this.orderedTeacherIds = [];
        data.forEach(d => {
            if (!this.teachers[d.TeacherId]) {
                this.teachers[d.TeacherId] = { id: d.TeacherId, name: d.TeacherName, days: {} };
                this.orderedTeacherIds.push(d.TeacherId);
            }
            this.teachers[d.TeacherId].days[d.DayId] = d.IsAvailable;
        });
    }

    renderRows(filterText = '') {
        const b = this.containerEl.querySelector('#jsBody');
        b.innerHTML = '';
        let sr = 1;

        this.orderedTeacherIds.forEach(id => {
            const t = this.teachers[id];
            if (filterText && !t.name.toLowerCase().includes(filterText)) return;

            const tr = document.createElement('tr');
            tr.className = 'teacher-row';
            tr.setAttribute('data-tid', id);
            
            let tds = `
                <td>${sr++}</td>
                <td style="font-weight:700; color:#1e293b;">${t.name}</td>
            `;
            
            // Gen Mon-Sat cols
            for (let day = 1; day <= 6; day++) {
                const checked = t.days[day] !== false; // Assume true if undefined or true
                tds += `
                    <td style="text-align:center;">
                        <label class="tt-checkbox" style="margin:0 auto; display:flex; justify-content:center;">
                            <input type="checkbox" class="js-avail" data-day="${day}" ${checked ? 'checked' : ''}>
                            <span class="checkmark" style="border-radius:4px; height:22px; width:22px;"></span>
                        </label>
                    </td>`;
            }
            tr.innerHTML = tds;
            b.appendChild(tr);
        });
        
        if(sr === 1) {
            b.innerHTML = `<tr><td colspan="8" style="text-align:center; padding:30px; color:#64748b;">No teachers found.</td></tr>`;
        }
    }

    filterRows(q) {
        this.renderRows(q);
    }

    async handleSave() {
        const rows = this.containerEl.querySelectorAll('.teacher-row');
        const listToSave = [];

        rows.forEach(row => {
            const tid = parseInt(row.getAttribute('data-tid'), 10);
            const checkboxes = row.querySelectorAll('.js-avail');
            checkboxes.forEach(cb => {
                listToSave.push({
                    TeacherId: tid,
                    DayId: parseInt(cb.getAttribute('data-day'), 10),
                    IsAvailable: cb.checked
                });
            });
        });

        if (listToSave.length === 0) { alert("No entries to save."); return; }

        const btn = this.containerEl.querySelector('#btnSaveAvail');
        const oldHtml = btn.innerHTML;
        btn.disabled = true; btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Saving...';

        try {
            const res = await this.service.save(listToSave);
            if (res && res.Success) {
                this.service.showToast("All Availability Settings persisted successfully.", "success");
            } else {
                this.service.showToast(res.Message, "error");
            }
        } catch(e) { console.error(e); } finally { btn.disabled = false; btn.innerHTML = oldHtml; }
    }
}

// Main Document Startup
document.addEventListener("DOMContentLoaded", () => {
    const featureNav = new FeatureNavComponent({
        containerId: 'featureNavContainer',
        activeFeature: 'teacher_availability',
        features: [{ value: 'teacher_availability', label: 'Teacher Availability Rule' }],
        onChange: () => {}
    });
    featureNav.render();

    const grid = new TeacherAvailabilityGrid({
        containerId: 'teacherAvailabilityContainer',
        service: new TeacherAvailabilityService()
    });
});
