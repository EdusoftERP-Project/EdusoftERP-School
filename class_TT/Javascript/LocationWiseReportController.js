class LocationWiseReportController {
    constructor() {
        this.page = "LocationWiseReport.aspx";
        this.svc = new ClassTTBase();

        // DOM bindings
        this.ddlLocation = document.getElementById('ddlLocation');
        this.ddlBatch = document.getElementById('ddlBatch');
        this.ddlClass = document.getElementById('ddlClass');
        this.ddlDivision = document.getElementById('ddlDivision');
        
        this.modeDay = document.getElementById('modeDay');
        this.modeMonthly = document.getElementById('modeMonthly');
        this.dayFilters = document.getElementById('dayFiltersContainer');
        this.monthFilters = document.getElementById('monthFiltersContainer');
        
        this.txtDay = document.getElementById('txtDayDate');
        this.txtMonth = document.getElementById('txtMonthPeriod');
        this.btnSubmit = document.getElementById('btnSubmitFilter');
        
        this.loader = document.getElementById('reportLoader');
        this.emptyState = document.getElementById('emptyStateContainer');
        this.reportContent = document.getElementById('reportOutputGrid');

        this.init();
    }

    async init() {
        this.setInitialState();
        this.bindEvents();
        await this.loadLocations();
    }

    setInitialState() {
        const today = new Date();
        this.txtDay.value = today.toISOString().split('T')[0];
        
        const yyyy = today.getFullYear();
        const mm = String(today.getMonth() + 1).padStart(2, '0');
        this.txtMonth.value = `${yyyy}-${mm}`;
    }

    bindEvents() {
        this.modeDay.addEventListener('change', () => {
            this.dayFilters.style.display = 'block';
            this.monthFilters.style.display = 'none';
        });
        this.modeMonthly.addEventListener('change', () => {
            this.dayFilters.style.display = 'none';
            this.monthFilters.style.display = 'block';
        });

        this.ddlLocation.addEventListener('change', () => this.onLocationSelected());
        this.ddlBatch.addEventListener('change', () => this.onBatchSelected());
        this.ddlClass.addEventListener('change', () => this.onClassSelected());

        this.btnSubmit.addEventListener('click', () => this.generateReport());
    }

    async loadLocations() {
        try {
            const res = await this.svc.post("GetLocations", {}, this.page);
            if (res && res.Success) {
                this.populateDropdown(this.ddlLocation, res.Data, 'Id', 'Name', '-- Select Room --');
            }
        } catch (e) { console.error("Error loading locations", e); }
    }

    async onLocationSelected() {
        const id = this.ddlLocation.value;
        if (!id) {
            this.clearDropdown(this.ddlBatch, '-- All Batches --');
            this.clearDropdown(this.ddlClass, '-- All Classes --');
            this.clearDropdown(this.ddlDivision, '-- All Divs --');
            return;
        }

        try {
            const resB = await this.svc.post("GetLocationBatches", { resourceId: parseInt(id) }, this.page);
            if (resB && resB.Success) {
                this.populateDropdown(this.ddlBatch, resB.Data, null, null, '-- All Batches --');
            }

            const resC = await this.svc.post("GetLocationClasses", { resourceId: parseInt(id), batchCode: "" }, this.page);
            if (resC && resC.Success) {
                this.populateDropdown(this.ddlClass, resC.Data, null, null, '-- All Classes --');
            }

            const resD = await this.svc.post("GetLocationDivisions", { resourceId: parseInt(id), batchCode: "", className: "" }, this.page);
            if (resD && resD.Success) {
                this.populateDropdown(this.ddlDivision, resD.Data, null, null, '-- All Divs --');
            }
        } catch (e) { console.error("Cascade error on location selection", e); }
    }

    async onBatchSelected() {
        const id = this.ddlLocation.value;
        const batch = this.ddlBatch.value;
        if (!id) return;

        try {
            const resC = await this.svc.post("GetLocationClasses", { resourceId: parseInt(id), batchCode: batch }, this.page);
            if (resC && resC.Success) {
                this.populateDropdown(this.ddlClass, resC.Data, null, null, '-- All Classes --');
            }

            const resD = await this.svc.post("GetLocationDivisions", { resourceId: parseInt(id), batchCode: batch, className: "" }, this.page);
            if (resD && resD.Success) {
                this.populateDropdown(this.ddlDivision, resD.Data, null, null, '-- All Divs --');
            }
        } catch (e) { console.error("Cascade error on batch selection", e); }
    }

    async onClassSelected() {
        const id = this.ddlLocation.value;
        const batch = this.ddlBatch.value;
        const cls = this.ddlClass.value;
        if (!id) return;

        try {
            const resD = await this.svc.post("GetLocationDivisions", { resourceId: parseInt(id), batchCode: batch, className: cls }, this.page);
            if (resD && resD.Success) {
                this.populateDropdown(this.ddlDivision, resD.Data, null, null, '-- All Divs --');
            }
        } catch (e) { console.error("Cascade error on class selection", e); }
    }

    populateDropdown(ddl, data, valProp, textProp, fallbackText) {
        ddl.innerHTML = '';
        const def = document.createElement('option');
        def.value = '';
        def.textContent = fallbackText;
        ddl.appendChild(def);

        if (data && data.length > 0) {
            data.forEach(item => {
                const opt = document.createElement('option');
                if (valProp && textProp) {
                    opt.value = item[valProp];
                    opt.textContent = item[textProp];
                } else {
                    opt.value = item;
                    opt.textContent = item;
                }
                ddl.appendChild(opt);
            });
        }
    }

    clearDropdown(ddl, fallbackText) {
        ddl.innerHTML = `<option value="">${fallbackText}</option>`;
    }

    async generateReport() {
        const id = this.ddlLocation.value;
        if (!id) {
            this.svc.showToast("Please select a Location / Room first.", "error");
            return;
        }

        const batch = this.ddlBatch.value;
        const cls = this.ddlClass.value;
        const div = this.ddlDivision.value;
        const isDayMode = this.modeDay.checked;

        let dFrom, dTo;
        if (isDayMode) {
            const dayVal = this.txtDay.value;
            if (!dayVal) {
                this.svc.showToast("Please pick a Date.", "error");
                return;
            }
            dFrom = new Date(dayVal);
            dTo = new Date(dayVal);
        } else {
            const val = this.txtMonth.value;
            if (!val) {
                this.svc.showToast("Please select Month & Year.", "error");
                return;
            }
            const parts = val.split('-');
            dFrom = new Date(parseInt(parts[0]), parseInt(parts[1]) - 1, 1);
            dTo = new Date(parseInt(parts[0]), parseInt(parts[1]), 0);
        }

        this.emptyState.style.display = 'none';
        this.reportContent.style.display = 'none';
        this.loader.style.display = 'block';

        try {
            const res = await this.svc.post("GetLocationSchedule", {
                resourceId: parseInt(id),
                batchCode: batch,
                className: cls,
                division: div
            }, this.page);

            if (res && res.Success) {
                const list = res.Data || [];
                if (list.length === 0) {
                    this.showNoDataFound();
                    return;
                }
                this.renderListing(id, this.ddlLocation.options[this.ddlLocation.selectedIndex].text, list, dFrom, dTo, isDayMode);
            } else {
                this.showNoDataFound(res.Message || "No operational sessions mapped for the Venue.");
            }
        } catch (e) {
            console.error("Error retrieving venue schedule", e);
            this.showNoDataFound("Network Error retrieving resource utilization profile.");
        } finally {
            this.loader.style.display = 'none';
        }
    }

    showNoDataFound(msg) {
        this.loader.style.display = 'none';
        this.reportContent.style.display = 'none';
        this.emptyState.style.display = 'block';
        this.emptyState.innerHTML = `
            <div style="text-align: center; padding: 70px 0;">
                <div style="width: 90px; height: 90px; background: #f8fafc; border-radius: 50%; display: flex; align-items: center; justify-content: center; margin: 0 auto 20px auto; border: 2px solid #e2e8f0;">
                    <i class="fas fa-ban" style="font-size: 36px; color: #94a3b8;"></i>
                </div>
                <h3 style="font-size: 19px; font-weight: 800; color: #1e293b; margin-bottom: 8px;">Room Available (Empty)</h3>
                <p style="color: #64748b; font-size: 13.5px; max-width: 400px; margin: 0 auto; line-height: 1.5;">
                    ${msg || 'The chosen room carries no scheduled assignments under the filtering criteria.'}
                </p>
            </div>
        `;
    }

    renderListing(locId, locName, placements, fromDate, toDate, isSingleDayMode) {
        const dayLabels = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
        
        let mainTitle = "Location Monthly Logistics";
        let subTitleHtml = "";

        if (isSingleDayMode) {
            mainTitle = "Location Daily Usage";
            const label = fromDate.toLocaleDateString('en-GB', {day:'2-digit', month:'short', year:'numeric'});
            subTitleHtml = `<i class="far fa-calendar-alt"></i> Date: <strong>${label}</strong>`;
        } else {
            const label = fromDate.toLocaleDateString('en-GB', {month:'long', year:'numeric'});
            subTitleHtml = `<i class="far fa-calendar-alt"></i> Month: <strong>${label}</strong>`;
        }

        let listHtml = `
            <div class="tt-section-header" style="display: flex; justify-content: space-between; align-items: center; padding: 20px; background: #f8fafc; border-radius: 12px; margin-bottom: 25px; border: 1px solid #e2e8f0;">
                <div>
                    <h2 style="font-size: 18px; font-weight: 800; color: #1e293b; margin-bottom: 4px;">${mainTitle}</h2>
                    <p style="font-size: 12.5px; color: #64748b; font-weight: 500; display:flex; align-items:center; gap:12px;">
                        <i class="fas fa-building" style="color:#4f46e5;"></i> <span>Room/Venue: <strong>${locName}</strong></span>
                        &nbsp;&bull;&nbsp; ${subTitleHtml}
                    </p>
                </div>
                <button id="btnListPrint" class="btn-tt" style="background:#4f46e5; color:white; border-radius:6px; padding:8px 14px; font-size:12px; border:none; cursor:pointer; font-weight:700; flex:none !important; width:auto !important;"><i class="fas fa-print"></i> Print Report</button>
            </div>
            <div class="date-blocks-scroller">
        `;

        let currentDate = new Date(fromDate);
        let renderedBlocks = 0;

        while (currentDate <= toDate) {
            const jsDayId = currentDate.getDay();
            const dbDayId = jsDayId === 0 ? 7 : jsDayId;
            
            const currentDayName = dayLabels[jsDayId];
            const formattedDateStr = currentDate.toLocaleDateString('en-GB', {
                weekday: 'long', year: 'numeric', month: 'long', day: 'numeric'
            });

            const dayPlacements = placements.filter(x => x.DayId == dbDayId).sort((a,b) => a.PeriodNo - b.PeriodNo);

            if (dayPlacements.length > 0) {
                renderedBlocks++;
                let dayInnerList = '';
                
                dayPlacements.forEach(lec => {
                    const sub = lec.SubjectName || "No Subject";
                    const classDisplay = `${lec.ClassName} (${lec.Division})`;
                    const teacher = lec.TeacherName || "No Teacher";
                    
                    dayInnerList += `
                        <div class="lecture-row-item">
                            <div class="lect-time">
                                <span class="lect-period-badge">Period ${lec.PeriodNo}</span>
                                <div>${lec.LectureTime || '--:--'}</div>
                            </div>
                            <div class="lect-subject">
                                <strong>${sub}</strong>
                                <span style="display:block; font-size:11px; color:#64748b; margin-top:2px;">Batch: ${lec.BatchCode}</span>
                            </div>
                            <div class="lect-class-container">
                                <span class="lect-class-badge"><i class="fas fa-university"></i> ${classDisplay}</span>
                            </div>
                            <div class="lect-teacher">
                                <i class="far fa-user-circle" style="color:#0d9488; font-size:15px;"></i>
                                <span>${teacher}</span>
                            </div>
                        </div>
                    `;
                });

                listHtml += `
                    <div class="date-report-day-block">
                        <div class="date-report-day-header">
                            <div class="date-report-day-title">
                                <i class="far fa-calendar-check" style="color:#4f46e5;"></i> ${formattedDateStr}
                            </div>
                            <span class="date-report-day-badge">${currentDayName}</span>
                        </div>
                        <div class="lectures-list-wrapper">
                            ${dayInnerList}
                        </div>
                    </div>
                `;
            }
            currentDate.setDate(currentDate.getDate() + 1);
        }

        listHtml += `</div>`;

        if (renderedBlocks === 0) {
            this.showNoDataFound("No classroom activity maps during the specific timeframe chosen.");
            return;
        }

        this.reportContent.innerHTML = listHtml;
        this.reportContent.style.display = 'block';

        document.getElementById('btnListPrint').onclick = () => {
            const content = this.reportContent.innerHTML;
            const w = window.open('', '_blank', 'width=900,height=700');
            
            w.document.open();
            w.document.write(`
                <html>
                <head>
                    <title>Print Room Utilization Profile</title>
                    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;600;700;800&display=swap" rel="stylesheet">
                    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" rel="stylesheet">
                    <style>
                        body { font-family: 'Plus Jakarta Sans', sans-serif; padding: 40px; color: #1e293b; }
                        #btnListPrint { display: none !important; }
                        .tt-section-header { border: 1px solid #e2e8f0; background: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px; }
                        .date-report-day-block { border: 1px solid #e2e8f0; border-radius: 10px; margin-bottom: 20px; page-break-inside: avoid; overflow: hidden; }
                        .date-report-day-header { display: flex; justify-content: space-between; background: #f8fafc; border-bottom: 1px solid #e2e8f0; padding: 12px 20px; align-items: center; }
                        .date-report-day-title { font-weight: 700; font-size: 15px; display: flex; align-items: center; gap: 8px; }
                        .date-report-day-badge { background: #eff6ff; color: #3b82f6; border: 1px solid #dbeafe; padding: 4px 10px; font-size: 11px; font-weight: 700; border-radius: 20px; text-transform: uppercase; }
                        .lecture-row-item { display: grid; grid-template-columns: 130px 1fr 1fr 1fr; padding: 15px 20px; border-bottom: 1px solid #f1f5f9; align-items: center; gap: 15px; }
                        .lecture-row-item:last-child { border-bottom: none; }
                        .lect-period-badge { font-size: 10px; font-weight: 800; background: #eff6ff; color: #3b82f6; padding: 2px 6px; border-radius: 4px; display: inline-block; }
                        .lect-time { font-size: 12px; font-weight: 700; }
                        .lect-subject { font-size: 14px; font-weight: 700; }
                        .lect-class-badge { display: inline-flex; align-items: center; gap: 4px; font-size: 12px; font-weight: 600; color: #6366f1; background: #eef2ff; padding: 3px 8px; border-radius: 6px; }
                        .lect-teacher { font-size: 13px; font-weight: 600; color: #0d9488; }
                        @media print {
                            body { padding: 0; }
                            .date-report-day-block { border: 1px solid #ccc; box-shadow: none; }
                            .date-report-day-header { background-color: #f0f0f0 !important; -webkit-print-color-adjust: exact; }
                        }
                    </style>
                </head>
                <body>
                    <div style="text-align:center; margin-bottom: 30px;">
                        <h1 style="font-size: 22px; margin-bottom: 5px; color: #1e293b;">Classroom / Venue Usage Report</h1>
                        <p style="font-size: 13px; color: #64748b; margin: 0;">Time-bounded institutional asset configuration</p>
                    </div>
                    ${content}
                </body>
                </html>
            `);
            w.document.close();
            w.focus();
            setTimeout(() => { w.print(); w.close(); }, 500);
        };
    }
}

document.addEventListener("DOMContentLoaded", () => {
    window.ctrl = new LocationWiseReportController();
});
