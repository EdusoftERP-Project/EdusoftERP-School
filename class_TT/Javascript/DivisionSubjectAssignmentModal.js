/**
 * DivisionSubjectAssignmentModal - Ultra Dense Matrix Replicator.
 * Dynamically iterates ALL distinct School Permutations and generates high-density grid matrices 
 * facilitating massive bulk parallel synchronizations.
 */
class DivisionSubjectAssignmentModal {
    constructor(options = {}) {
        this.modalId = 'divisionSubjectModalBulk';
        this.service = options.service || null;
        this.onSave = options.onSave || null;
        this.modalEl = null;
        
        this.allSubjects = [];
        this.allCombos = [];
        this.currentMappings = [];

        this.injectMarkup();
    }

    injectMarkup() {
        const existing = document.getElementById(this.modalId);
        if (existing) existing.remove();

        const overlay = document.createElement('div');
        overlay.id = this.modalId;
        overlay.className = 'tt-modal-overlay';
        overlay.innerHTML = `
            <div class="tt-modal-container" style="max-width: 900px; width: 98%;">
                <div class="tt-modal-header">
                    <h3><i class="fas fa-table-cells"></i> Master Division Matrix Architect</h3>
                    <button type="button" class="tt-modal-close" id="jsBulkDivClose">&times;</button>
                </div>
                <div class="tt-modal-body" style="max-height: 60vh; overflow-y: auto; padding: 20px; background: #f8fafc;">
                    
                    <div style="background:#ffffff; padding: 15px; border-radius:12px; border: 1px solid #e2e8f0; margin-bottom: 20px; display:flex; gap:15px; align-items:center;">
                        <div style="flex:1; position:relative;">
                            <i class="fas fa-search" style="position:absolute; left:12px; top:12px; color:#94a3b8; font-size:14px;"></i>
                            <input type="text" id="jsBulkDivSearch" placeholder="Filter matrix by batch, class, or division..." style="width:100%; padding: 8px 12px 8px 35px; border-radius:8px; border: 1px solid #cbd5e1; font-size:13px; outline:none;" />
                        </div>
                        <div style="font-size:12px; color:#64748b; font-weight:600;">
                            Tip: Tick checkboxes under each division header to map global subjects.
                        </div>
                    </div>

                    <div id="jsBulkDivLoader" style="text-align:center; padding:50px; color:#64748b;">
                        <i class="fas fa-spinner fa-spin fa-2x"></i>
                        <div style="margin-top:10px; font-weight:600;">Synchronizing Matrix Data...</div>
                    </div>

                    <!-- Grid Container hosting all combinations dynamically -->
                    <div id="jsBulkGridContainer" style="display: grid; grid-template-columns: repeat(auto-fill, minmax(380px, 1fr)); gap: 20px;"></div>

                </div>
                <div class="tt-modal-footer" style="border-top:1px solid #e2e8f0; background:#ffffff;">
                    <div style="flex:1; text-align:left; color:#64748b; font-size:12px; font-weight:600;">
                        <i class="fas fa-info-circle" style="color:#6366f1;"></i> Pressing commit updates ALL assignments simultaneously.
                    </div>
                    <button type="button" id="jsBulkDivCancel" class="btn-tt btn-tt-secondary">Close</button>
                    <button type="button" id="jsBulkDivSave" class="btn-tt btn-tt-primary" style="padding: 10px 25px; font-weight:700;"><i class="fas fa-save"></i> Commit Master Matrix</button>
                </div>
            </div>
        `;
        document.body.appendChild(overlay);
        this.modalEl = overlay;
        this.bindEvents();
    }

    bindEvents() {
        this.modalEl.querySelector('#jsBulkDivClose').onclick = () => this.close();
        this.modalEl.querySelector('#jsBulkDivCancel').onclick = () => this.close();
        this.modalEl.querySelector('#jsBulkDivSave').onclick = () => this.handleAtomicSave();

        const src = this.modalEl.querySelector('#jsBulkDivSearch');
        src.addEventListener('input', (e) => {
            const q = e.target.value.toLowerCase().trim();
            const blocks = this.modalEl.querySelectorAll('.division-bulk-card');
            blocks.forEach(b => {
                const txt = b.dataset.search.toLowerCase();
                b.style.display = txt.includes(q) ? 'block' : 'none';
            });
        });
    }

    async open(preSearchFilter = "") {
        const grid = this.modalEl.querySelector('#jsBulkGridContainer');
        const loader = this.modalEl.querySelector('#jsBulkDivLoader');
        const srcBox = this.modalEl.querySelector('#jsBulkDivSearch');
        
        grid.innerHTML = '';
        loader.style.display = 'block';
        srcBox.value = preSearchFilter || "";
        this.modalEl.classList.add('show');

        try {
            // Execute absolute parallel data fetching
            const [subRes, comboRes, mapRes] = await Promise.all([
                this.service.getAll(),
                this.service.getClassMasterCombos(),
                this.service.getDivisionSubjectAssignments()
            ]);

            this.allSubjects = subRes.Success ? subRes.Data.filter(x => x.Status) : [];
            this.allCombos = comboRes.Success ? comboRes.Data : [];
            this.currentMappings = mapRes.Success ? mapRes.Data : [];

            this.renderMatrix();
            
            // Apply filtering instantly if triggered from a filter context
            if (srcBox.value) {
                srcBox.dispatchEvent(new Event('input'));
            }

        } catch (e) {
            console.error(e);
            grid.innerHTML = '<div style="grid-column: 1/-1; color:#ef4444; text-align:center; padding:40px; font-weight:700;">CRITICAL DATA FETCH ABORTED. CHECK NETWORK.</div>';
        } finally {
            loader.style.display = 'none';
        }
    }

    edit(item) {
        // Smart Redirect: Use same interface but pre-search specifically for that precise item combination
        const searchString = `${item.BatchCode} ${item.ClassName} ${item.Division}`;
        this.open(searchString);
    }

    renderMatrix() {
        const container = this.modalEl.querySelector('#jsBulkGridContainer');
        container.innerHTML = '';

        if (!this.allCombos.length) {
            container.innerHTML = '<div style="grid-column: 1 / -1; text-align:center; color:#94a3b8; padding:50px; border: 2px dashed #e2e8f0; border-radius:12px;">No valid Class combinations located in target master system.</div>';
            return;
        }

        this.allCombos.forEach(combo => {
            const searchString = `${combo.BatchCode} ${combo.ClassName} ${combo.Division}`;
            
            // Determine which subject IDs are currently enabled for this specific combination
            const currentEnabledSet = new Set(
                this.currentMappings
                    .filter(m => m.BatchCode === combo.BatchCode && m.ClassName === combo.ClassName && m.Division === combo.Division)
                    .map(m => m.SubjectID)
            );

            const card = document.createElement('div');
            card.className = 'division-bulk-card';
            card.dataset.search = searchString;
            card.dataset.batch = combo.BatchCode;
            card.dataset.cls = combo.ClassName;
            card.dataset.div = combo.Division;

            card.style = `background:#ffffff; border: 1px solid #e2e8f0; border-radius: 12px; overflow:hidden; transition: all 0.2s ease; box-shadow: 0 4px 6px -1px rgb(0 0 0 / 0.05); display:flex; flex-direction:column;`;
            
            // HTML Structure exactly matching user request design preference
            let html = `
                <div style="background: #f8fafc; border-bottom: 1px solid #e2e8f0; padding: 12px 15px;">
                    <div style="display:flex; align-items:center; justify-content:space-between; margin-bottom:4px;">
                        <span style="font-size:11px; font-weight:800; letter-spacing:0.5px; color:#6366f1; text-transform:uppercase;">${combo.BatchCode}</span>
                        <span class="badge" style="background:#fef3c7; color:#92400e; border:1px solid #fde68a; font-weight:800; font-size:11px;">DIV: ${combo.Division}</span>
                    </div>
                    <div style="font-size: 14px; font-weight:700; color:#1e293b;">${combo.ClassName}</div>
                </div>
                <div style="padding: 12px; background:#fff; flex-grow:1;">
                    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 6px; border: 1px solid #f1f5f9; border-radius: 8px; padding: 5px;">
            `;

            if (!this.allSubjects.length) {
                html += `<div style="grid-column:1/-1; font-size:11px; text-align:center; color:#94a3b8; padding:10px;">No global subjects configured.</div>`;
            } else {
                this.allSubjects.forEach(sub => {
                    const isChecked = currentEnabledSet.has(sub.ID);
                    html += `
                        <label class="js-div-bulk-item" style="display:flex; align-items:center; gap:6px; padding: 6px 8px; border-radius:6px; cursor:pointer; border: 1px solid ${isChecked ? '#bfdbfe':'#f1f5f9'}; background:${isChecked?'#eff6ff':'transparent'}; transition: all 0.2s;">
                            <input type="checkbox" class="js-sub-bulk-check" data-sid="${sub.ID}" ${isChecked?'checked':''} style="width:14px; height:14px; cursor:pointer;" />
                            <div style="font-size:12px; font-weight:600; color:#334155; white-space:nowrap; overflow:hidden; text-overflow:ellipsis;" title="${sub.SubjectName}">${sub.SubjectName}</div>
                        </label>
                    `;
                });
            }

            html += `</div></div>`;
            card.innerHTML = html;

            // Attach visual reactivity instantly on local card
            card.querySelectorAll('.js-sub-bulk-check').forEach(chk => {
                chk.addEventListener('change', (e) => {
                    const lbl = e.target.closest('label');
                    if (e.target.checked) {
                        lbl.style.background = '#eff6ff'; lbl.style.borderColor = '#bfdbfe';
                    } else {
                        lbl.style.background = 'transparent'; lbl.style.borderColor = '#f1f5f9';
                    }
                });
            });

            container.appendChild(card);
        });
    }

    close() { this.modalEl.classList.remove('show'); }

    async handleAtomicSave() {
        const btn = this.modalEl.querySelector('#jsBulkDivSave');
        const orig = btn.innerHTML;
        
        if (!confirm("WARNING: This will ATOMICALLY commit all configurations seen in this interface across the entire school system. Proceed?")) {
            return;
        }

        btn.disabled = true;
        btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Executing Atomic Sync...';

        try {
            // Collect ALL active selections across ALL generated cards
            const payload = [];
            const cards = this.modalEl.querySelectorAll('.division-bulk-card');

            cards.forEach(c => {
                const b = c.dataset.batch;
                const cls = c.dataset.cls;
                const div = c.dataset.div;

                const checks = c.querySelectorAll('.js-sub-bulk-check:checked');
                checks.forEach(chk => {
                    payload.push({
                        BatchCode: b,
                        ClassName: cls,
                        Division: div,
                        SubjectID: parseInt(chk.getAttribute('data-sid'))
                    });
                });
            });

            // Transmit total payload directly to unified atomic syncer backend
            const res = await this.service.saveAllDivisionSubjectAssignments(payload);
            if (res.Success) {
                this.service.showToast("Complete School Matrix Synchronized!", "success");
                if (this.onSave) await this.onSave();
                this.close();
            } else {
                alert("Remote System Refused Sync: " + res.Message);
            }

        } catch (e) {
            console.error(e);
            alert("Operational Exception during commit pipeline.");
        } finally {
            btn.disabled = false;
            btn.innerHTML = orig;
        }
    }
}

// Hook back to standard namespace securely
window.DivisionSubjectAssignmentModal = DivisionSubjectAssignmentModal;
