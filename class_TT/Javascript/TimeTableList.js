class TimeTableList {
    constructor(options = {}) {
        this.containerEl = document.getElementById(options.containerId);
        this.service = options.service;
        this.summaries = [];
        this.onAddNew = options.onAddNew || null;
        this.onEdit = options.onEdit || null;
        this.onDownload = options.onDownload || null;
        this.onDownloadExcel = options.onDownloadExcel || null;
        this.onDelete = options.onDelete || null;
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
                <i class="fas fa-th"></i>
                <h2>Generated Class Timetables</h2>
            </div>
            <div class="tt-card-body">
                <div class="list-filters" style="display:flex; justify-content:space-between; align-items:center; gap:15px; margin-bottom:20px;">
                    <div class="search-wrapper" style="flex:1; max-width: 350px; position:relative;">
                        <input type="text" id="jsTxtSearchTT" class="search-control" placeholder="Search Class/Division..." style="width:100%; padding-left:40px;" />
                        <i class="fas fa-search" style="position:absolute; left:15px; top:14px; color:#94a3b8;"></i>
                    </div>
                    <button type="button" id="btnNewTimeTable" class="btn-tt btn-tt-primary" style="margin:0; width:fit-content !important; min-width:180px; flex:none !important; white-space:nowrap;">
                        <i class="fas fa-magic"></i> Generate Timetable
                    </button>
                </div>

                <div id="jsLoaderTT" class="table-loader-overlay" style="display:none;"><div class="spinner"></div><span>Retrieving allocations...</span></div>
                
                <div class="table-responsive">
                    <table class="tt-table">
                        <thead>
                            <tr>
                                <th style="width: 60px;">Sr</th>
                                <th>Class / Std</th>
                                <th>Division</th>
                                <th>Allocated Periods</th>
                                <th style="width: 160px; text-align: center;">Actions</th>
                            </tr>
                        </thead>
                        <tbody id="jsTBodyTT"></tbody>
                    </table>
                </div>
            </div>
        `;
        this.bindEvents();
    }

    bindEvents() {
        const search = this.containerEl.querySelector('#jsTxtSearchTT');
        if(search) search.addEventListener('input', (e) => this.filter(e.target.value.toLowerCase().trim()));

        const btn = this.containerEl.querySelector('#btnNewTimeTable');
        if(btn && this.onAddNew) btn.onclick = () => this.onAddNew();
    }

    async load() {
        const l = this.containerEl.querySelector('#jsLoaderTT');
        if(l) l.style.display = 'flex';
        try {
            const r = await this.service.getSummaries();
            if (r && r.Success) {
                this.summaries = r.Data || [];
                this.renderRows(this.summaries);
            } else {
                this.containerEl.querySelector('#jsTBodyTT').innerHTML = `<tr><td colspan="5" style="color:red; text-align:center; padding:30px;">${r.Message || "Fail"}</td></tr>`;
            }
        } catch (e) { console.error(e); } finally { if(l) l.style.display = 'none'; }
    }

    renderRows(list) {
        const b = this.containerEl.querySelector('#jsTBodyTT');
        if (!b) return;
        b.innerHTML = '';

        if (list.length === 0) {
            b.innerHTML = `<tr><td colspan="5" style="text-align:center; padding: 40px; color: #64748b;">
                <i class="fas fa-calendar-times" style="font-size: 30px; margin-bottom:10px; opacity:0.5;"></i>
                <p>No class timetables generated yet.</p>
            </td></tr>`;
            return;
        }

        list.forEach((item, idx) => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${idx + 1}</td>
                <td style="font-weight: 700; color: #1e293b;">${item.ClassName}</td>
                <td>
                    <span class="badge" style="background: #e0f2fe; color: #0284c7;">${item.Division}</span>
                </td>
                <td>
                    <span class="badge" style="background: #ecfdf5; color: #059669; font-weight: 600;">${item.TotalPeriods} Slots Filled</span>
                </td>
                <td>
                    <div class="action-group" style="display:flex; justify-content:center; gap: 8px;">
                        <button type="button" class="btn-action btn-edit js-edit-tt" title="View/Edit"><i class="fas fa-eye"></i></button>
                        <button type="button" class="btn-action js-pdf-tt" title="Download PDF / Print" style="background:#ef4444; color:white; border-color:#ef4444;"><i class="fas fa-file-pdf"></i></button>
                        <button type="button" class="btn-action js-excel-tt" title="Download Excel" style="background:#22c55e; color:white; border-color:#22c55e;"><i class="fas fa-file-excel"></i></button>
                        <button type="button" class="btn-action btn-delete js-del-tt" title="Delete"><i class="fas fa-trash"></i></button>
                    </div>
                </td>
            `;
            
            const btnEdit = tr.querySelector('.js-edit-tt');
            if(btnEdit) {
                btnEdit.onclick = (e) => {
                    e.stopPropagation();
                    if(this.onEdit) this.onEdit(item);
                };
            }

            const btnPDF = tr.querySelector('.js-pdf-tt');
            if(btnPDF) {
                btnPDF.onclick = (e) => {
                    e.stopPropagation();
                    if(this.onDownload) this.onDownload(item);
                };
            }

            const btnExcel = tr.querySelector('.js-excel-tt');
            if(btnExcel) {
                btnExcel.onclick = (e) => {
                    e.stopPropagation();
                    if(this.onDownloadExcel) this.onDownloadExcel(item);
                };
            }

            const btnDel = tr.querySelector('.js-del-tt');
            if(btnDel) {
                btnDel.onclick = (e) => {
                    e.stopPropagation();
                    if(this.onDelete) this.onDelete(item);
                };
            }

            b.appendChild(tr);
        });
    }

    filter(q) {
        if(!q) { this.renderRows(this.summaries); return; }
        const f = this.summaries.filter(x => 
            (x.ClassName && x.ClassName.toLowerCase().includes(q)) || 
            (x.Division && x.Division.toLowerCase().includes(q))
        );
        this.renderRows(f);
    }
}
window.TimeTableList = TimeTableList;
