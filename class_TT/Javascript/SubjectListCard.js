/**
 * SubjectListCard - Complete Orchestration Engine for Flat Relational Displays.
 */
class SubjectListCard {
    constructor(options = {}) {
        this.containerEl = document.getElementById(options.containerId);
        this.service = options.service || null;
        this.onEdit = options.onEdit || null;
        this.onDelete = options.onDelete || null;
        this.onOpenModal = options.onOpenModal || null;
        this.activeModule = options.activeModule || 'subject_master'; 
        
        this.subjects = [];
        this.assignments = [];
        this.periodConfigs = [];
        this.subjectPeriods = [];
        this.subjectTypes = [];
        this.teacherCounts = [];
        this.divAssignments = [];
        this.recessConfigs = [];

        if (this.containerEl) this.render();
    }

    render() {
        if (!this.containerEl) return;
        this.containerEl.className = 'tt-card';
        
        let title = "", btn = "", ph = "", load = "", cols = "";

        if (this.activeModule === 'subject_type') {
            title = "Subject Type Master"; btn = "Add Subject Type"; ph = "Search types..."; load = "Loading types...";
            cols = '<th style="width:60px">Sr No</th><th>Type Name</th><th>Description</th><th style="width:120px">Status</th><th style="width:220px; text-align:center">Actions</th>';
        } else if (this.activeModule === 'subject_master') {
            title = "Subject Master"; btn = "Add Subjects"; ph = "Search subjects by name or type..."; load = "Loading subjects...";
            cols = '<th style="width:60px">Sr No</th><th>Subject Name</th><th>Short Name</th><th>Subject Type</th><th style="width:120px">Status</th><th style="width:220px; text-align:center">Actions</th>';
        } else if (this.activeModule === 'subject_teacher_count') {
            title = "Subject Teacher Count"; btn = "Update Counts"; ph = "Search subjects..."; load = "Loading counts...";
            cols = '<th style="width:60px">Sr No</th><th>Subject Name</th><th style="width:200px; text-align:center">Teacher Limit</th><th style="width:200px; text-align:center">Actions</th>';
        } else if (this.activeModule === 'subject_assign_teacher') {
            title = "Subject Staff Registry"; btn = "Deploy Matrix"; ph = "Search subjects or staff..."; load = "Retrieving registry...";
            cols = '<th style="width:60px">Sr No</th><th>Subject Name</th><th>Allocated Instructors</th><th style="width:180px; text-align:center">Actions</th>';
        } else if (this.activeModule === 'division_subject_assignment') {
            title = "Division Subject Assignments"; btn = "Assign Subject"; ph = "Search division/batch..."; load = "Fetching allocations...";
            cols = '<th style="width:60px">Sr</th><th>Batch</th><th>Class</th><th>Division</th><th>Taught Subjects</th><th style="width:180px; text-align:center">Actions</th>';
        } else if (this.activeModule === 'division_teacher_assignment') {
            title = "Division Teacher Assignments"; btn = "Map Teachers"; ph = "Search batch/class..."; load = "Fetching staff allocations...";
            cols = '<th style="width:60px">Sr</th><th style="width:200px">Cohort (Batch/Class)</th><th style="width:80px">Div</th><th>Subject Specific Instructors</th><th style="width:120px; text-align:center">Actions</th>';
        } else if (this.activeModule === 'period_configuration') {
            title = "Period Config"; btn = "Configure"; ph = "Search configs..."; load = "Loading...";
            cols = '<th style="width:60px">Sr</th><th style="width:180px">Batch / Class</th><th style="width:80px">Div</th><th>Summary</th><th style="width:220px;text-align:center">Actions</th>';
        } else if (this.activeModule === 'subject_period_duration') {
            title = "Subject Durations"; btn = "Configure"; ph = "Search durations..."; load = "Loading...";
            cols = '<th style="width:60px">Sr</th><th style="width:180px">Batch / Class</th><th style="width:80px">Div</th><th>Summary</th><th style="width:220px;text-align:center">Actions</th>';
        } else if (this.activeModule === 'subject_weekly_limit') {
            title = "Weekly Subject Limits"; btn = "Configure Limits"; ph = "Search limit mappings..."; load = "Loading...";
            cols = '<th style="width:60px">Sr</th><th style="width:180px">Batch / Class</th><th style="width:80px">Div</th><th>Mapped Subjects</th><th style="width:120px;text-align:center">Actions</th>';
        } else if (this.activeModule === 'subject_daywise_rule') {
            title = "Subject Daywise Rules"; btn = "Configure Daywise Rules"; ph = "Search daywise mappings..."; load = "Loading...";
            cols = '<th style="width:60px">Sr</th><th style="width:180px">Batch / Class</th><th style="width:80px">Div</th><th>Mapped Subjects</th><th style="width:120px;text-align:center">Actions</th>';
        } else if (this.activeModule === 'subject_continuous_rule') {
            title = "Continuous Lecture Rules"; btn = "Configure Continuous"; ph = "Search..."; load = "Loading...";
            cols = '<th style="width:60px">Sr</th><th style="width:180px">Batch / Class</th><th style="width:80px">Div</th><th>Description</th><th style="width:120px;text-align:center">Actions</th>';
        } else if (this.activeModule === 'recess_details') {
            title = "Recess Configuration"; btn = "Configure Recess"; ph = "Search recess configs..."; load = "Loading...";
            cols = '<th style="width:60px">Sr</th><th style="width:180px">Batch / Class</th><th style="width:80px">Div</th><th>Recess Slots</th><th style="width:220px;text-align:center">Actions</th>';
        } else {
            title = "Subject Detail"; btn = "Configure"; ph = "Search..."; load = "Loading...";
            cols = '<th>Column Info</th>';
        }

        const icon = this.activeModule==='subject_type'?'fa-tags':this.activeModule==='subject_master'?'fa-book':this.activeModule==='subject_teacher_count'?'fa-users-cog':this.activeModule==='subject_assign_teacher'?'fa-user-check':this.activeModule==='division_subject_assignment'?'fa-project-diagram':this.activeModule==='division_teacher_assignment'?'fa-chalkboard-teacher':this.activeModule==='recess_details'?'fa-coffee':'fa-clock';
        const showBtn = !(this.activeModule === 'subject_daywise_rule' || this.activeModule === 'subject_continuous_rule');

        this.containerEl.innerHTML = `
            <div class="tt-card-header"><i class="fas ${icon}"></i><h2>${title}</h2></div>
            <div class="tt-card-body">
                <div class="list-filters" style="display:flex; gap:15px; margin-bottom:20px;">
                    <div class="search-wrapper" style="flex:1; position:relative;">
                        <input type="text" id="jsSearchSubject" class="search-control" placeholder="${ph}" style="width:100%; padding-left:40px;" />
                        <i class="fas fa-search" style="position:absolute; left:15px; top:14px; color:#94a3b8;"></i>
                    </div>
                    <button type="button" id="jsOpenModalBtn" class="btn-tt btn-tt-primary" style="width:auto; flex: 0 0 auto !important; margin-top:0; padding-left:25px; padding-right:25px; display: ${showBtn ? 'inline-flex' : 'none'};"><i class="fas fa-edit"></i> ${btn}</button>
                </div>
                <div id="jsTableLoader" class="table-loader-overlay" style="display:none;"><div class="spinner"></div><span>${load}</span></div>
                <div class="table-responsive">
                    <table class="tt-table"><thead><tr>${cols}</tr></thead><tbody id="jsTableBody"></tbody></table>
                </div>
            </div>
        `;
        this.bindEvents();
    }

    bindEvents() {
        const s = this.containerEl.querySelector('#jsSearchSubject');
        if (s) s.addEventListener('input', (e) => this.filterSubjects(e.target.value.toLowerCase().trim()));
        const b = this.containerEl.querySelector('#jsOpenModalBtn');
        if (b && this.onOpenModal) b.addEventListener('click', () => this.onOpenModal());
    }

    showLoading(v) { const l = this.containerEl.querySelector('#jsTableLoader'); if (l) l.style.display = v ? 'flex' : 'none'; }

    async load() {
        if (!this.service) return;
        this.showLoading(true);
        try {
            if (this.activeModule === 'subject_type') {
                const r = await this.service.getSubjectTypes(); if (r.Success) { this.subjectTypes = r.Data || []; this.renderSubjectTypes(this.subjectTypes); }
            } else if (this.activeModule === 'subject_master') {
                const r = await this.service.getAll(); if (r.Success) { this.subjects = r.Data || []; this.renderSubjects(this.subjects); }
            } else if (this.activeModule === 'subject_teacher_count') {
                const r = await this.service.getSubjectTeacherCounts(); if (r.Success) { this.teacherCounts = r.Data || []; this.renderTeacherCounts(this.teacherCounts); }
            } else if (this.activeModule === 'subject_assign_teacher') {
                const r = await this.service.getTeacherAssignments(); if (r.Success) { this.assignments = r.Data || []; this.renderAssignments(this.assignments); }
            } else if (this.activeModule === 'division_subject_assignment') {
                const r = await this.service.getDivisionSubjectAssignments(); if (r.Success) { this.divAssignments = r.Data || []; this.renderDivisionAssignments(this.divAssignments); }
            } else if (this.activeModule === 'division_teacher_assignment') {
                const r = await this.service.getDivisionTeacherAssignments(); if (r.Success) { this.divTeacherAssignments = r.Data || []; this.renderDivisionTeacherAssignments(this.divTeacherAssignments); }
            } else if (this.activeModule === 'period_configuration') {
                const r = await this.service.getPeriodConfigs(); if (r.Success) { this.periodConfigs = r.Data || []; this.renderPeriodConfigs(this.periodConfigs); }
            } else if (this.activeModule === 'subject_period_duration') {
                const r = await this.service.getSubjectPeriods(); if (r.Success) { this.subjectPeriods = r.Data || []; this.renderSubjectPeriods(this.subjectPeriods); }
            } else if (this.activeModule === 'subject_weekly_limit') {
                const r = await this.service.getDivisionSubjectAssignments(); if (r.Success) { this.divAssignments = r.Data || []; this.renderWeeklyLimits(this.divAssignments); }
            } else if (this.activeModule === 'subject_daywise_rule') {
                const r = await this.service.getDivisionSubjectAssignments(); if (r.Success) { this.divAssignments = r.Data || []; this.renderDaywiseRules(this.divAssignments); }
            } else if (this.activeModule === 'subject_continuous_rule') {
                const r = await this.service.getDivisionSubjectAssignments(); if (r.Success) { this.divAssignments = r.Data || []; this.renderContinuousRules(this.divAssignments); }
            } else if (this.activeModule === 'recess_details') {
                const r = await this.service.getRecessConfigs(); if (r.Success) { this.recessConfigs = r.Data || []; this.renderRecessConfigs(this.recessConfigs); }
            } else {
                 console.warn("Unknown activeModule requested during load: ", this.activeModule);
            }
        } catch (e) { console.error(e); }
        finally { this.showLoading(false); }
    }

    renderSubjectTypes(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        if (!list.length) { b.innerHTML = '<tr><td colspan="5" class="no-data-cell">No types found.</td></tr>'; return; }
        list.forEach((item, i) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `<td>${i+1}</td><td style="font-weight:600">${item.TypeName}</td><td>${item.Description||'-'}</td><td><span class="badge" style="background:${item.IsActive?'#dcfce7':'#fee2e2'};color:${item.IsActive?'#166534':'#991b1b'}">${item.IsActive?'Active':'Inactive'}</span></td><td><div style="display:flex; gap:8px; justify-content:center"><button type="button" class="btn-action btn-edit js-edit"><i class="fas fa-edit"></i></button><button type="button" class="btn-action btn-delete js-del"><i class="fas fa-trash"></i></button></div></td>`;
            tr.querySelector('.js-edit').onclick = () => this.onEdit && this.onEdit(item);
            tr.querySelector('.js-del').onclick = () => this.handleSubjectTypeDelete(item);
            b.appendChild(tr);
        });
    }

    renderSubjects(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        if (!list.length) { b.innerHTML = '<tr><td colspan="6" class="no-data-cell">No subjects found.</td></tr>'; return; }
        list.forEach((item, i) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${i+1}</td>
                <td style="font-weight:600; color:#0f172a;">${item.SubjectName}</td>
                <td style="font-weight:500; color:#64748b;">${item.SubjectShortName || '-'}</td>
                <td><span class="badge badge-batch" style="background:#eff6ff; color:#1d4ed8; border:1px solid #bfdbfe;">${item.SubjectTypeName || 'Unspecified'}</span></td>
                <td><span class="badge" style="background:${item.Status?'#dcfce7':'#fee2e2'}; color:${item.Status?'#166534':'#991b1b'};">${item.Status?'Active':'Inactive'}</span></td>
                <td>
                    <div style="display:flex; gap:8px; justify-content:center;">
                        <button type="button" class="btn-action btn-edit js-edit" title="Edit"><i class="fas fa-edit"></i> Edit</button>
                        <button type="button" class="btn-action btn-delete js-del" title="Delete"><i class="fas fa-trash-alt"></i></button>
                    </div>
                </td>
            `;
            tr.querySelector('.js-edit').onclick = () => this.onEdit && this.onEdit(item);
            tr.querySelector('.js-del').onclick = () => this.handleSubjectDelete(item);
            b.appendChild(tr);
        });
    }

    renderTeacherCounts(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        if (!list.length) { b.innerHTML = '<tr><td colspan="4" class="no-data-cell">No records found.</td></tr>'; return; }
        list.forEach((item, i) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${i+1}</td>
                <td style="font-weight:600; color:#0f172a;">${item.SubjectName}</td>
                <td style="text-align:center;"><span class="badge" style="background:#f0f9ff; color:#0369a1; font-size:13px; font-weight:700; min-width:30px; display:inline-block;">${item.TeacherCount}</span></td>
                <td style="text-align:center;">
                    <button type="button" class="btn-action btn-edit js-edit" title="Quick Setup"><i class="fas fa-edit"></i> Setup</button>
                </td>
            `;
            // Focused Edit linkage passing context Subject Name
            tr.querySelector('.js-edit').onclick = () => {
                if (window.ttController && window.ttController.teacherCountModal) {
                    window.ttController.teacherCountModal.open(item.SubjectName);
                }
            };
            b.appendChild(tr);
        });
    }

    renderAssignments(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        
        // Grouping the FLAT list of global assignments by SubjectID for neat UI display
        const groups = {};
        list.forEach(a => {
            if (!groups[a.SubjectID]) {
                groups[a.SubjectID] = { SubjectID: a.SubjectID, Name: a.SubjectName, Teachers: [] };
            }
            groups[a.SubjectID].Teachers.push(a.TeacherName);
        });

        const final = Object.values(groups);
        
        if (!final.length) { b.innerHTML = '<tr><td colspan="4" class="no-data-cell">No global assignments established.</td></tr>'; return; }

        final.forEach((g, i) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${i+1}</td>
                <td style="font-weight:600; color:#0f172a;">${g.Name}</td>
                <td>
                    <div style="display:flex; gap:6px; flex-wrap:wrap;">
                        ${g.Teachers.map(t => `<span class="badge" style="background:#ecfdf5; color:#065f46; border:1px solid #a7f3d0; font-size:11px; font-weight:600;"><i class="fas fa-user-tie" style="font-size:10px;"></i> ${t}</span>`).join('')}
                    </div>
                </td>
                <td style="text-align:center;">
                    <button type="button" class="btn-action btn-edit js-edit" title="Adjust Matrix"><i class="fas fa-pencil-alt"></i> Adjust</button>
                </td>
            `;
            // Direct focused-edit trigger passing Subject Name as context!
            tr.querySelector('.js-edit').onclick = () => {
                if (window.ttController && window.ttController.assignModal) {
                    window.ttController.assignModal.edit(g.Name);
                }
            };
            b.appendChild(tr);
        });
    }

    renderDivisionAssignments(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        // Group by composite key: Batch | Class | Division
        const groups = {};
        list.forEach(a => {
            const k = `${a.BatchCode}|${a.ClassName}|${a.Division}`;
            if (!groups[k]) {
                groups[k] = { BatchCode: a.BatchCode, ClassName: a.ClassName, Division: a.Division, Subjects: [] };
            }
            groups[k].Subjects.push(a.SubjectName);
        });

        const arr = Object.values(groups);
        if (!arr.length) { b.innerHTML = '<tr><td colspan="6" class="no-data-cell">No division mappings currently assigned.</td></tr>'; return; }

        arr.forEach((item, i) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${i+1}</td>
                <td style="font-weight:700; color:#1e293b;">${item.BatchCode}</td>
                <td style="font-weight:600; color:#475569;">${item.ClassName}</td>
                <td><span class="badge" style="background:#fef3c7; color:#92400e; border:1px solid #fde68a; font-weight:800;">${item.Division}</span></td>
                <td>
                    <div style="display:flex; gap:5px; flex-wrap:wrap;">
                        ${item.Subjects.map(s => `<span class="badge" style="background:#eff6ff; color:#1d4ed8; border:1px solid #bfdbfe; font-size:11px; font-weight:600;"><i class="fas fa-book" style="font-size:9px;"></i> ${s}</span>`).join('')}
                    </div>
                </td>
                <td style="text-align:center;">
                    <div style="display:flex; gap:8px; justify-content:center;">
                        <button type="button" class="btn-action btn-edit js-edit" title="Edit Subjects"><i class="fas fa-edit"></i> Edit</button>
                        <button type="button" class="btn-action btn-delete js-del" title="Purge Assignment"><i class="fas fa-trash-alt"></i></button>
                    </div>
                </td>
            `;
            
            tr.querySelector('.js-edit').onclick = () => {
                if (window.ttController && window.ttController.divisionModal) {
                    window.ttController.divisionModal.edit(item);
                }
            };
            tr.querySelector('.js-del').onclick = async () => {
                if (!confirm(`Are you certain you wish to fully purge ALL subject allocations for ${item.BatchCode} - ${item.ClassName} [${item.Division}]?`)) return;
                try {
                    const r = await this.service.deleteDivisionSubjectAssignment(item.BatchCode, item.ClassName, item.Division);
                    if (r.Success) {
                        this.service.showToast("Assignments purged completely.", "success");
                        this.load();
                    }
                } catch(e) { console.error(e); }
            };

            b.appendChild(tr);
        });
    }

    renderDivisionTeacherAssignments(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        const groups = {};
        list.forEach(a => {
            const k = `${a.BatchCode}|${a.ClassName}|${a.Division}`;
            if (!groups[k]) groups[k] = { b: a.BatchCode, c: a.ClassName, d: a.Division, subs: {} };
            if (!groups[k].subs[a.SubjectID]) groups[k].subs[a.SubjectID] = { name: a.SubjectName, teachers: [] };
            groups[k].subs[a.SubjectID].teachers.push(a.TeacherName);
        });

        const arr = Object.values(groups);
        if (!arr.length) { b.innerHTML = '<tr><td colspan="5" class="no-data-cell">No teacher-specific assignments established yet.</td></tr>'; return; }

        arr.forEach((item, i) => {
            const tr = document.createElement('tr');
            const detailsHtml = Object.values(item.subs).map(s => `
                <div style="display:flex; flex-direction:column; border-bottom:1px solid #f1f5f9; padding:6px 0; gap:4px;">
                   <span style="font-size:12px; font-weight:700; color:#334155;"><i class="fas fa-book-open" style="font-size:10px; opacity:0.6;"></i> ${s.name}:</span>
                   <div style="display:flex; gap:4px; flex-wrap:wrap;">
                     ${s.teachers.map(t => `<span class="badge" style="background:#f0fdf4; color:#15803d; border:1px solid #bbf7d0; font-size:10px; font-weight:600; padding:2px 6px;"><i class="fas fa-chalkboard-teacher"></i> ${t}</span>`).join('')}
                   </div>
                </div>
            `).join('');

            tr.innerHTML = `
                <td>${i+1}</td>
                <td style="font-weight:700; color:#1e293b;">${item.b} / ${item.c}</td>
                <td><span class="badge" style="background:#fdf2f8; color:#be185d; border:1px solid #fbcfe8; font-weight:800; font-size:12px;">${item.d}</span></td>
                <td><div style="display:flex; flex-direction:column; max-height:120px; overflow-y:auto; padding-right:5px;">${detailsHtml}</div></td>
                <td style="text-align:center;">
                    <button type="button" class="btn-action btn-edit js-edit" title="Setup/Edit Assignments"><i class="fas fa-edit"></i> Setup</button>
                </td>
            `;
            tr.querySelector('.js-edit').onclick = () => {
                 if (window.ttController && window.ttController.divTeacherModal) {
                     window.ttController.divTeacherModal.edit(item.b, item.c, item.d);
                 }
            };
            b.appendChild(tr);
        });
    }

    renderPeriodConfigs(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        const groups = {}; 
        list.forEach(c => { 
            const k = `${c.BatchCode}|${c.ClassName}|${c.Division}`; 
            if(!groups[k]) groups[k]={B:c.BatchCode, C:c.ClassName, D:c.Division, L:[]}; 
            groups[k].L.push(c); 
        });
        const gl = Object.values(groups);
        if (!gl.length) { b.innerHTML = '<tr><td colspan="5" class="no-data-cell">No configuration found.</td></tr>'; return; }
        gl.forEach((g, i) => {
             const tr = document.createElement('tr');
             tr.innerHTML = `
                <td>${i+1}</td>
                <td><span style="font-weight:700;color:#1e293b;">${g.B} / ${g.C}</span></td>
                <td><span class="badge" style="background:#f0fdfa; color:#0f766e; border:1px solid #ccfbf1; font-weight:700;">${g.D}</span></td>
                <td style="text-align:left"><div style="font-size:11px;color:#64748b;">${g.L.filter(x=>{ const v = x.PeriodCount||x.TotalPeriods; return v !== undefined && v !== null && v !== 0 && v !== '0'; }).map(x=>`<strong>${x.DayName.substring(0,3)}:</strong> ${x.PeriodCount||x.TotalPeriods}`).join(' | ')}</div></td>
                <td><div style="display:flex;gap:8px;justify-content:center"><button type="button" class="btn-action btn-edit js-edit"><i class="fas fa-edit"></i> Edit</button><button type="button" class="btn-action btn-delete js-del"><i class="fas fa-trash"></i></button></div></td>`;
             tr.querySelector('.js-edit').onclick = () => {
                 debugger;
                 window.ttController && window.ttController.periodModal && window.ttController.periodModal.edit({BatchCode:g.B, ClassName:g.C, Division:g.D, Configs:g.L});
             };
             tr.querySelector('.js-del').onclick = () => this.handlePeriodDelete({BatchCode:g.B, ClassName:g.C, Division:g.D});
             b.appendChild(tr);
        });
    }

    renderSubjectPeriods(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        const groups = {}; 
        list.forEach(c => { 
            const k = `${c.BatchCode}|${c.ClassName}|${c.Division}`; 
            if(!groups[k]) groups[k]={B:c.BatchCode, C:c.ClassName, D:c.Division, L:[]}; 
            groups[k].L.push(c); 
        });
        const gl = Object.values(groups);
        if (!gl.length) { b.innerHTML = '<tr><td colspan="5" class="no-data-cell">No configurations found.</td></tr>'; return; }
        gl.forEach((g, i) => {
             const tr = document.createElement('tr');
             tr.innerHTML = `
                <td>${i+1}</td>
                <td><span style="font-weight:700;color:#1e293b;">${g.B} / ${g.C}</span></td>
                <td><span class="badge" style="background:#eff6ff; color:#1d4ed8; border:1px solid #dbeafe; font-weight:700;">${g.D}</span></td>
                <td><div style="font-size:11px;">${g.L.length} subjects configured</div></td>
                <td><div style="display:flex;gap:8px;justify-content:center"><button type="button" class="btn-action btn-edit js-edit"><i class="fas fa-edit"></i></button><button type="button" class="btn-action btn-delete js-del"><i class="fas fa-trash"></i></button></div></td>`;
             tr.querySelector('.js-edit').onclick = () => window.ttController && window.ttController.durationModal && window.ttController.durationModal.edit({BatchCode:g.B, ClassName:g.C, Division:g.D, Configs:g.L});
             tr.querySelector('.js-del').onclick = () => this.handleDurationDelete({BatchCode:g.B, ClassName:g.C, Division:g.D});
             b.appendChild(tr);
        });
    }

    renderWeeklyLimits(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        const groups = {}; 
        list.forEach(c => { 
            const k = `${c.BatchCode}|${c.ClassName}|${c.Division}`; 
            if(!groups[k]) groups[k]={B:c.BatchCode, C:c.ClassName, D:c.Division, L:[]}; 
            groups[k].L.push(c); 
        });
        const gl = Object.values(groups);
        if (!gl.length) { b.innerHTML = '<tr><td colspan="5" class="no-data-cell">No classes mapped for limits.</td></tr>'; return; }
        gl.forEach((g, i) => {
             const tr = document.createElement('tr');
             tr.innerHTML = `
                <td>${i+1}</td>
                <td><span style="font-weight:700;color:#1e293b;">${g.B} / ${g.C}</span></td>
                <td><span class="badge" style="background:#fdf4ff; color:#a21caf; border:1px solid #fbcfe8; font-weight:700;">${g.D}</span></td>
                <td><div style="font-size:11px;">${g.L.length} subjects available</div></td>
                <td><div style="display:flex;gap:8px;justify-content:center"><button type="button" class="btn-action btn-edit js-edit"><i class="fas fa-edit"></i> Edit Limits</button></div></td>`;
             tr.querySelector('.js-edit').onclick = () => window.ttController && window.ttController.limitModal && window.ttController.limitModal.edit({BatchCode:g.B, ClassName:g.C, Division:g.D});
             b.appendChild(tr);
        });
    }

    renderDaywiseRules(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        const groups = {}; 
        list.forEach(c => { 
            const k = `${c.BatchCode}|${c.ClassName}|${c.Division}`; 
            if(!groups[k]) groups[k]={B:c.BatchCode, C:c.ClassName, D:c.Division, L:[]}; 
            groups[k].L.push(c); 
        });
        const gl = Object.values(groups);
        if (!gl.length) { b.innerHTML = '<tr><td colspan="5" class="no-data-cell">No classes mapped for daywise rules.</td></tr>'; return; }
        gl.forEach((g, i) => {
             const tr = document.createElement('tr');
             tr.innerHTML = `
                <td>${i+1}</td>
                <td><span style="font-weight:700;color:#1e293b;">${g.B} / ${g.C}</span></td>
                <td><span class="badge" style="background:#fffbeb; color:#d97706; border:1px solid #fde68a; font-weight:700;">${g.D}</span></td>
                <td><div style="font-size:11px;">${g.L.length} subjects available</div></td>
                <td><div style="display:flex;gap:8px;justify-content:center"><button type="button" class="btn-action btn-edit js-edit" style="color: #d97706; background: #fffbeb;"><i class="fas fa-calendar-alt"></i> Edit Rules</button></div></td>`;
             tr.querySelector('.js-edit').onclick = () => window.ttController && window.ttController.daywiseModal && window.ttController.daywiseModal.edit({BatchCode:g.B, ClassName:g.C, Division:g.D});
             b.appendChild(tr);
        });
    }

    renderContinuousRules(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        const groups = {}; 
        list.forEach(c => { 
            const k = `${c.BatchCode}|${c.ClassName}|${c.Division}`; 
            if(!groups[k]) groups[k]={B:c.BatchCode, C:c.ClassName, D:c.Division, L:[]}; 
            groups[k].L.push(c); 
        });
        const gl = Object.values(groups);
        if (!gl.length) { b.innerHTML = '<tr><td colspan="5" class="no-data-cell">No classes mapped.</td></tr>'; return; }
        gl.forEach((g, i) => {
             const tr = document.createElement('tr');
             tr.innerHTML = `
                <td>${i+1}</td>
                <td><span style="font-weight:700;color:#1e293b;">${g.B} / ${g.C}</span></td>
                <td><span class="badge" style="background:#eef2ff; color:#4338ca; border:1px solid #c7d2fe; font-weight:700;">${g.D}</span></td>
                <td><div style="font-size:11px; color:#475569;">Configure split or continuous period rules</div></td>
                <td><div style="display:flex;gap:8px;justify-content:center"><button type="button" class="btn-action btn-edit js-edit" style="color: #4338ca; background: #eef2ff;"><i class="fas fa-link"></i> Set Rule</button></div></td>`;
             tr.querySelector('.js-edit').onclick = () => window.ttController && window.ttController.continuousModal && window.ttController.continuousModal.edit({BatchCode:g.B, ClassName:g.C, Division:g.D});
             b.appendChild(tr);
        });
    }

    filterSubjects(q) {
        if (!q) { this.load(); return; }
        if (this.activeModule === 'subject_type') {
            this.renderSubjectTypes(this.subjectTypes.filter(s => s.TypeName.toLowerCase().includes(q) || (s.Description && s.Description.toLowerCase().includes(q))));
        } else if (this.activeModule === 'subject_master') {
            this.renderSubjects(this.subjects.filter(s => s.SubjectName.toLowerCase().includes(q) || (s.SubjectShortName && s.SubjectShortName.toLowerCase().includes(q)) || (s.SubjectTypeName && s.SubjectTypeName.toLowerCase().includes(q))));
        } else if (this.activeModule === 'subject_teacher_count') {
            this.renderTeacherCounts(this.teacherCounts.filter(c => c.SubjectName.toLowerCase().includes(q)));
        } else if (this.activeModule === 'subject_assign_teacher') {
            this.renderAssignments(this.assignments.filter(a => a.SubjectName.toLowerCase().includes(q) || a.TeacherName.toLowerCase().includes(q)));
        } else if (this.activeModule === 'period_configuration') {
            this.renderPeriodConfigs(this.periodConfigs.filter(p => p.BatchCode.toLowerCase().includes(q) || p.ClassName.toLowerCase().includes(q) || (p.Division && p.Division.toLowerCase().includes(q))));
        } else if (this.activeModule === 'subject_period_duration') {
            this.renderSubjectPeriods(this.subjectPeriods.filter(p => p.BatchCode.toLowerCase().includes(q) || p.ClassName.toLowerCase().includes(q) || (p.Division && p.Division.toLowerCase().includes(q))));
        } else if (this.activeModule === 'subject_weekly_limit') {
            this.renderWeeklyLimits(this.divAssignments.filter(p => p.BatchCode.toLowerCase().includes(q) || p.ClassName.toLowerCase().includes(q) || (p.Division && p.Division.toLowerCase().includes(q))));
        } else if (this.activeModule === 'subject_daywise_rule') {
            this.renderDaywiseRules(this.divAssignments.filter(p => p.BatchCode.toLowerCase().includes(q) || p.ClassName.toLowerCase().includes(q) || (p.Division && p.Division.toLowerCase().includes(q))));
        } else if (this.activeModule === 'subject_continuous_rule') {
            this.renderContinuousRules(this.divAssignments.filter(p => p.BatchCode.toLowerCase().includes(q) || p.ClassName.toLowerCase().includes(q) || (p.Division && p.Division.toLowerCase().includes(q))));
        } else if (this.activeModule === 'recess_details') {
            this.renderRecessConfigs(this.recessConfigs.filter(p => p.BatchCode.toLowerCase().includes(q) || p.ClassName.toLowerCase().includes(q) || (p.Division && p.Division.toLowerCase().includes(q))));
        }
    }

    async handleSubjectDelete(item) {
        if (!confirm(`Are you sure you want to delete subject '${item.SubjectName}'?`)) return;
        this.showLoading(true);
        try {
            const r = await this.service.delete(item.ID);
            if (r.Success) { this.service.showToast("Subject deleted.", "success"); this.load(); }
            else this.service.showToast(r.Message, "error");
        } catch (e) { console.error(e); }
        finally { this.showLoading(false); }
    }

    async handleSubjectTypeDelete(i) {
        if (!confirm(`Delete '${i.TypeName}'?`)) return;
        this.showLoading(true);
        try {
            const r = await this.service.deleteSubjectType(i.ID);
            if (r.Success) { this.service.showToast("Deleted successfully.", "success"); this.load(); }
            else this.service.showToast(r.Message, "error");
        } catch (e) { console.error(e); }
        finally { this.showLoading(false); }
    }

    async handlePeriodDelete(g) {
        if (!confirm(`Are you sure you want to delete entire configuration for ${g.B} / ${g.C} - Div: ${g.D}?`)) return;
        this.showLoading(true);
        try {
            const r = await this.service.deletePeriodConfig(g.B, g.C, g.D);
            if (r.Success) { this.service.showToast(r.Message, "success"); this.load(); }
        } catch (e) { console.error(e); }
        finally { this.showLoading(false); }
    }

    async handleDurationDelete(g) {
        if (!confirm(`Are you sure you want to delete subject durations for ${g.B} / ${g.C} - Div: ${g.D}?`)) return;
        this.showLoading(true);
        try {
            const r = await this.service.deleteSubjectPeriod(g.B, g.C, g.D);
            if (r.Success) { this.service.showToast(r.Message, "success"); this.load(); }
        } catch (e) { console.error(e); }
        finally { this.showLoading(false); }
    }

    renderRecessConfigs(list) {
        const b = this.containerEl.querySelector('#jsTableBody'); b.innerHTML = '';
        const groups = {}; 
        list.forEach(c => { 
            const k = `${c.BatchCode}|${c.ClassName}|${c.Division}`; 
            if(!groups[k]) groups[k]={B:c.BatchCode, C:c.ClassName, D:c.Division, L:[]}; 
            groups[k].L.push(c); 
        });
        const gl = Object.values(groups);
        if (!gl.length) { b.innerHTML = '<tr><td colspan="5" class="no-data-cell">No recess configurations found.</td></tr>'; return; }
        gl.forEach((g, i) => {
             const tr = document.createElement('tr');
             tr.innerHTML = `
                <td>${i+1}</td>
                <td><span style="font-weight:700;color:#1e293b;">${g.B} / ${g.C}</span></td>
                <td><span class="badge" style="background:#fff7ed; color:#c2410c; border:1px solid #ffedd5; font-weight:700;">${g.D}</span></td>
                <td style="text-align:left">
                    <div style="display:flex; gap:5px; flex-wrap:wrap;">
                        ${g.L.map(x => `<span class="badge" style="background:#fef2f2; color:#b91c1c; font-size:11px; border:1px solid #fee2e2;"><strong>${x.DayName.substring(0,3)}:</strong> P${x.PeriodNo} (${x.RecessMinutes}m)</span>`).join('')}
                    </div>
                </td>
                <td><div style="display:flex;gap:8px;justify-content:center"><button type="button" class="btn-action btn-edit js-edit"><i class="fas fa-edit"></i> Edit</button><button type="button" class="btn-action btn-delete js-del"><i class="fas fa-trash"></i></button></div></td>`;
             tr.querySelector('.js-edit').onclick = () => window.ttController && window.ttController.recessModal && window.ttController.recessModal.edit({BatchCode:g.B, ClassName:g.C, Division:g.D, Configs:g.L});
             tr.querySelector('.js-del').onclick = () => this.handleRecessDelete({B:g.B, C:g.C, D:g.D});
             b.appendChild(tr);
        });
    }

    async handleRecessDelete(g) {
        if (!confirm(`Are you sure you want to delete all recess configurations for ${g.B} / ${g.C} - Div: ${g.D}?`)) return;
        this.showLoading(true);
        try {
            const r = await this.service.deleteRecessConfig(g.B, g.C, g.D);
            if (r.Success) { this.service.showToast("Recess configuration cleared.", "success"); this.load(); }
        } catch (e) { console.error(e); }
        finally { this.showLoading(false); }
    }
}

window.SubjectListCard = SubjectListCard;
