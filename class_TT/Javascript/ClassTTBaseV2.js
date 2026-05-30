/**
 * ClassTTBase - Base Class for Client-Side Services
 * Implements standard network communication and shared utility methods.
 */
class ClassTTBase {
    constructor() {
        this.basePath = window.location.pathname.substring(0, window.location.pathname.lastIndexOf('/')) + '/';
    }

    /**
     * Executes a POST request to a given ASP.NET WebMethod.
     * @param {string} methodName - Name of the WebMethod on the target page.
     * @param {object} data - Payload data to be sent.
     * @param {string} [pageName] - Optional target page name (defaults to current page).
     * @returns {Promise<any>} Response data.
     */
    async post(methodName, data = {}, pageName = "") {
        const url = (pageName ? this.basePath + pageName : window.location.pathname) + '/' + methodName;
        
        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json; charset=utf-8'
                },
                body: JSON.stringify(data)
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const json = await response.json();
            // ASP.NET WebMethods return data wrapped in a .d property
            const result = json.d;

            if (result && result.hasOwnProperty('Success') && !result.Success) {
                throw new Error(result.Message || 'Operation failed on the server.');
            }

            return result;
        } catch (error) {
            console.error(`[ClassTTBase API Error] inside [${methodName}]:`, error);
            throw error;
        }
    }

    /**
     * Generates a printable, exportable landscape Timetable layout with strict string truncation 
     * rules and prefers short subject names where configured.
     */
    printTimeTable(item, config) {
        const win = window.open('', '_blank', 'width=1200,height=800');
        if (!win) {
            alert("Popup window was blocked. Please enable popups to download/print the timetable.");
            return;
        }

        const layout = config.Layout || [];
        const placements = config.ExistingPlacements || [];
        const recessCfgs = config.RecessConfigs || [];
        const resourceMappings = config.ResourceMappings || [];

        const maxPeriods = layout.reduce((acc, x) => Math.max(acc, x.PeriodCount), 0);
        const dayLabels = ["", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

        // Dynamic Column Intersection Engine: Determine which periods have breaks after them
        const recessPeriods = [...new Set(recessCfgs.map(r => r.PeriodNo))].sort((a, b) => a - b);
        
        // Create flat ordered array of column segments
        const columnMap = [];
        for (let p = 1; p <= maxPeriods; p++) {
            columnMap.push({ type: 'lecture', periodNo: p });
            if (recessPeriods.includes(p)) {
                columnMap.push({ type: 'recess', afterPeriodNo: p });
            }
        }

        let tableHtml = `
            <table style="width:100%; border-collapse:collapse; margin-top:20px; font-family:'Segoe UI', Tahoma, sans-serif; text-align:center; table-layout: fixed;">
                <thead>
                    <tr style="background:#f1f5f9;">
                        <th style="border:1px solid #cbd5e1; padding:12px; width:120px; font-weight:700; color:#475569; font-size:13px;">DAY</th>
                        ${columnMap.map(col => {
                            if (col.type === 'lecture') {
                                return `<th style="border:1px solid #cbd5e1; padding:12px; font-weight:700; color:#475569; font-size:13px;">L${col.periodNo}</th>`;
                            } else {
                                return `<th style="border:1px solid #cbd5e1; padding:12px; font-weight:700; color:#b45309; background:#fef3c7; font-size:13px; width: 90px;">RECESS</th>`;
                            }
                        }).join('')}
                    </tr>
                </thead>
                <tbody>
        `;

        layout.sort((a, b) => a.DayNo - b.DayNo).forEach(day => {
            tableHtml += `<tr style="height:90px; font-size:12px;">
                <td style="border:1px solid #cbd5e1; padding:10px; background:#f8fafc; font-weight:700; color:#334155; text-align:center;">${day.DayName || dayLabels[day.DayNo]}</td>`;

            columnMap.forEach(col => {
                if (col.type === 'lecture') {
                    const p = col.periodNo;
                    if (p > day.PeriodCount) {
                        tableHtml += `<td style="border:1px solid #cbd5e1; background:#f8fafc; opacity:0.6; color:#94a3b8; vertical-align: middle;">N/A</td>`;
                        return;
                    }

                    const cellData = placements.find(x => x.DayId == day.DayNo && x.PeriodNo == p);

                    let cellInner = '';
                    if (cellData) {
                        const map = resourceMappings.find(x => x.SubjectId == cellData.SubjectId);
                        const locName = cellData.ResourceName || (map ? map.ResourceName : "") || "";
                        const displayLocName = locName.length > 12 ? (locName.substring(0, 10) + '...') : locName;
                        const locHtml = locName ? `<div style="font-size:10px; color:#0d9488; font-weight:700; margin-top:3px; white-space:nowrap; overflow:hidden; text-overflow:ellipsis;">📍 ${displayLocName}</div>` : '';

                        const tName = cellData.TeacherName || 'N/A';
                        const displayTName = tName.length > 12 ? (tName.substring(0, 10) + '...') : tName;

                        const rawSub = cellData.SubjectShortName && cellData.SubjectShortName.trim() ? cellData.SubjectShortName : (cellData.SubjectName || '');
                        const displaySubName = rawSub.length > 12 ? (rawSub.substring(0, 10) + '...') : rawSub;

                        cellInner = `
                            <div style="font-weight:700; color:#1d4ed8; font-size:13px; line-height:1.2; white-space:nowrap; overflow:hidden; text-overflow:ellipsis;">${displaySubName}</div>
                            <div style="color:#64748b; font-size:11px; font-weight:500; margin-top:2px; white-space:nowrap; overflow:hidden; text-overflow:ellipsis;">${displayTName}</div>
                            ${locHtml}
                            <div style="display:inline-block; font-size:9px; color:#3b82f6; border:1px solid #dbeafe; background:#fff; border-radius:3px; padding:1px 4px; margin-top:5px; font-weight:600;">${cellData.LectureTime || '-'}</div>
                        `;
                    } else {
                        cellInner = `<div style="color:#cbd5e1; font-style:italic; font-size:11px;">(Empty)</div>`;
                    }

                    tableHtml += `
                        <td style="border:1px solid #cbd5e1; padding:6px; background:${cellData ? '#eff6ff' : '#fff'}; vertical-align: middle;">
                            ${cellInner}
                        </td>
                    `;
                } else {
                    // Dynamic Separate Recess Segment
                    const p = col.afterPeriodNo;
                    const hasRecess = recessCfgs.find(r => r.DayId == day.DayNo && r.PeriodNo == p);
                    if (hasRecess) {
                        const timeStr = hasRecess.RecessTime ? `<br/><span style="font-size:8.5px; color:#b45309; font-weight:600; opacity:0.85;">${hasRecess.RecessTime}</span>` : '';
                        tableHtml += `
                            <td style="border:1px solid #cbd5e1; background:#fef3c7; padding: 6px; vertical-align: middle; text-align:center;">
                                <div style="color:#b45309; font-weight:900; font-size:10px; letter-spacing:0.5px;">RECESS${timeStr}</div>
                            </td>
                        `;
                    } else {
                        tableHtml += `<td style="border:1px solid #cbd5e1; background:#fafaf9; opacity:0.4;"></td>`;
                    }
                }
            });
            tableHtml += `</tr>`;
        });

        tableHtml += `</tbody></table>`;

        const docHtml = `
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset="UTF-8">
                <title>TimeTable_${item.ClassName.replace(/\s+/g, '_')}_${item.Division}</title>
                <style>
                    @page { size: landscape; margin: 12mm; }
                    body { font-family: 'Segoe UI', Roboto, Arial, sans-serif; margin: 0; padding: 20px; color: #1e293b; background: #fff; -webkit-print-color-adjust: exact !important; print-color-adjust: exact !important; }
                    .print-header { text-align: center; }
                    .print-actions { display: flex; justify-content: flex-end; margin-bottom: 20px; }
                    .btn-print { background: #4f46e5; color: white; font-family: inherit; font-weight: 600; font-size: 13px; border: none; padding: 9px 18px; border-radius: 6px; cursor: pointer; box-shadow: 0 4px 6px -1px rgba(79,70,229,0.2); transition: all 0.2s; }
                    .btn-print:hover { background: #4338ca; }
                    @media print {
                        .print-actions { display: none !important; }
                        body { padding: 0; }
                    }
                </style>
            </head>
            <body>
                <div class="print-actions">
                    <button class="btn-print" onclick="window.print()">🖨️ Print / Save as PDF</button>
                </div>
                <div class="print-header" style="border-bottom: none; margin-bottom: 30px;">
                    <div style="font-size: 34px; color: #1e3a8a; font-weight: 900; text-transform: uppercase; letter-spacing: 1.5px; line-height: 1.2; margin-bottom: 12px; text-shadow: 1px 1px 0px #dbeafe;">${config.SchoolName || 'Academic Institution'}</div>
                    <div style="margin: 0 auto; font-size: 18px; color: #4338ca; font-weight: 800; background: #eff6ff; display: inline-block; padding: 6px 22px; border-radius: 30px; border: 1.5px solid #bfdbfe; letter-spacing: 0.3px;">${item.ClassName} - ${item.Division} Timetable</div>
                    <p style="margin: 10px 0 0 0; font-size: 12px; color: #64748b; font-weight: 700; text-transform: uppercase; letter-spacing: 0.8px;">Batch: ${item.BatchCode || '-'} &nbsp;•&nbsp; Academic Year 2026-27</p>
                    <div style="width: 60%; height: 3px; background: linear-gradient(to right, transparent, #bfdbfe, transparent); margin: 15px auto 0 auto;"></div>
                </div>
                ${tableHtml}
                <div style="text-align:center; margin-top:25px; font-size:10px; color:#94a3b8; font-weight:500;">Generated Automatically via Smart Academic Engine</div>
                <script>
                    window.onload = function() {
                        setTimeout(function() { window.print(); }, 750);
                    };
                </script>
            </body>
            </html>
        `;

        win.document.open();
        win.document.write(docHtml);
        win.document.close();
    }

    downloadExcelTimeTable(item, config) {
        const layout = config.Layout || [];
        const placements = config.ExistingPlacements || [];
        const recessCfgs = config.RecessConfigs || [];
        const resourceMappings = config.ResourceMappings || [];

        const maxPeriods = layout.reduce((acc, x) => Math.max(acc, x.PeriodCount), 0);
        const dayLabels = ["", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

        // Consistent dynamic column layout for spreadsheet output
        const recessPeriods = [...new Set(recessCfgs.map(r => r.PeriodNo))].sort((a, b) => a - b);
        
        const columnMap = [];
        for (let p = 1; p <= maxPeriods; p++) {
            columnMap.push({ type: 'lecture', periodNo: p });
            if (recessPeriods.includes(p)) {
                columnMap.push({ type: 'recess', afterPeriodNo: p });
            }
        }

        const totalColumns = columnMap.length + 1; // Columns + Day Header

        let tableHtml = `
            <table border="1">
                <thead>
                    <tr>
                        <th colspan="${totalColumns}" style="font-size: 16px; font-weight: bold; text-align: center; background-color: #1e3a8a; color: #ffffff;">
                            ${config.SchoolName || 'Academic Institution'}
                        </th>
                    </tr>
                    <tr>
                        <th colspan="${totalColumns}" style="font-size: 13px; font-weight: bold; text-align: center; background-color: #eff6ff; color: #1e3a8a;">
                            ${item.ClassName} - ${item.Division} Timetable
                        </th>
                    </tr>
                    <tr>
                        <th colspan="${totalColumns}" style="font-size: 11px; font-weight: bold; text-align: center; background-color: #f8fafc;">
                            Batch: ${item.BatchCode || '-'} | Academic Year 2026-27
                        </th>
                    </tr>
                    <tr style="background-color: #f1f5f9; font-weight: bold;">
                        <th style="text-align: center; border: 1px solid #cbd5e1; padding: 8px;">DAY</th>
        `;

        columnMap.forEach(col => {
            if (col.type === 'lecture') {
                tableHtml += `<th style="text-align: center; border: 1px solid #cbd5e1; padding: 8px;">Lecture ${col.periodNo}</th>`;
            } else {
                tableHtml += `<th style="text-align: center; background-color: #fef3c7; color: #b45309; border: 1px solid #cbd5e1; padding: 8px; width: 80px;">RECESS</th>`;
            }
        });
        tableHtml += `</tr></thead><tbody>`;

        layout.sort((a, b) => a.DayNo - b.DayNo).forEach(day => {
            tableHtml += `<tr>
                <td style="font-weight: bold; background-color: #f8fafc; text-align: center; vertical-align: middle; border: 1px solid #cbd5e1; padding: 8px;">${day.DayName || dayLabels[day.DayNo]}</td>`;

            columnMap.forEach(col => {
                if (col.type === 'lecture') {
                    const p = col.periodNo;
                    if (p > day.PeriodCount) {
                        tableHtml += `<td style="background-color: #f1f5f9; color: #94a3b8; text-align: center; border: 1px solid #cbd5e1; padding: 8px; vertical-align: middle;">N/A</td>`;
                        return;
                    }

                    const cellData = placements.find(x => x.DayId == day.DayNo && x.PeriodNo == p);

                    let content = '';
                    if (cellData) {
                        const map = resourceMappings.find(x => x.SubjectId == cellData.SubjectId);
                        const locName = cellData.ResourceName || (map ? map.ResourceName : "") || "";
                        const displayLocName = locName.length > 12 ? (locName.substring(0, 10) + '...') : locName;

                        const tName = cellData.TeacherName || 'N/A';
                        const displayTName = tName.length > 12 ? (tName.substring(0, 10) + '...') : tName;

                        const rawSub = cellData.SubjectShortName && cellData.SubjectShortName.trim() ? cellData.SubjectShortName : (cellData.SubjectName || '');
                        const displaySubName = rawSub.length > 12 ? (rawSub.substring(0, 10) + '...') : rawSub;

                        content = `${displaySubName}\n(${displayTName})${locName ? '\nLoc: ' + displayLocName : ''}\n${cellData.LectureTime || ''}`;
                    } else {
                        content = '-';
                    }

                    const bgColor = cellData ? 'background-color: #eff6ff;' : 'background-color: #ffffff;';
                    tableHtml += `<td style="${bgColor} text-align: center; vertical-align: middle; white-space: pre-wrap; border: 1px solid #cbd5e1; padding: 8px;">${content}</td>`;
                } else {
                    // Recess Block in Spreadsheet
                    const p = col.afterPeriodNo;
                    const hasRecess = recessCfgs.find(r => r.DayId == day.DayNo && r.PeriodNo == p);
                    if (hasRecess) {
                        const timeStr = hasRecess.RecessTime ? `\n(${hasRecess.RecessTime})` : '';
                        tableHtml += `<td style="background-color: #fffbeb; color: #b45309; font-weight: bold; text-align: center; vertical-align: middle; white-space: pre-wrap; border: 1px solid #fde68a; padding: 8px;">RECESS${timeStr}</td>`;
                    } else {
                        tableHtml += `<td style="background-color: #fafaf9; border: 1px solid #cbd5e1;"></td>`;
                    }
                }
            });
            tableHtml += `</tr>`;
        });

        tableHtml += `</tbody></table>`;

        const excelXml = `
            <html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40">
            <head>
                <meta http-equiv="content-type" content="text/plain; charset=UTF-8"/>
                <!--[if gte mso 9]>
                <xml>
                    <x:ExcelWorkbook>
                        <x:ExcelWorksheets>
                            <x:ExcelWorksheet>
                                <x:Name>Timetable</x:Name>
                                <x:WorksheetOptions>
                                    <x:DisplayGridlines/>
                                </x:WorksheetOptions>
                            </x:ExcelWorksheet>
                        </x:ExcelWorksheets>
                    </x:ExcelWorkbook>
                </xml>
                <![endif]-->
                <style>
                    td { mso-number-format:"\\@"; white-space: pre-wrap; }
                </style>
            </head>
            <body>
                ${tableHtml}
            </body>
            </html>
        `;

        try {
            const blob = new Blob([excelXml], { type: 'application/vnd.ms-excel;charset=utf-8;' });
            const url = URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.setAttribute('download', `TimeTable_${item.ClassName.replace(/\s+/g, '_')}_${item.Division}.xls`);
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            
            this.showToast("Excel exported successfully!", "success");
        } catch (e) {
            console.error(e);
            this.showToast("Failed to generate Excel document.", "error");
        }
    }

    /**
     * Utility method to show clean, modern toast notifications
     * @param {string} message 
     * @param {string} type - 'success' | 'error' | 'info'
     */
    showToast(message, type = 'info') {
        const toastId = 'tt-toast-container';
        let container = document.getElementById(toastId);
        if (!container) {
            container = document.createElement('div');
            container.id = toastId;
            container.className = 'tt-toast-container';
            document.body.appendChild(container);
        }

        const toast = document.createElement('div');
        toast.className = `tt-toast ${type}`;
        
        const icon = type === 'success' ? '✓' : type === 'error' ? '✗' : 'ℹ';
        toast.innerHTML = `
            <span class="tt-toast-icon">${icon}</span>
            <span class="tt-toast-message">${message}</span>
        `;

        container.appendChild(toast);

        // Animate in and out
        setTimeout(() => toast.classList.add('show'), 10);
        setTimeout(() => {
            toast.classList.remove('show');
            setTimeout(() => toast.remove(), 400);
        }, 4000);
    }
}

// Export to global scope so other scripts can access it easily without bundle loaders
window.ClassTTBase = ClassTTBase;
