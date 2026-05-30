$(document).ready(function () {
    const $btnSubmit = $('#btnSubmitFilter');
    const $reportLoader = $('#reportLoader');
    const $emptyState = $('#emptyStateContainer');
    const $reportOutput = $('#reportOutputGrid');

    // Default dates
    const today = new Date();
    document.getElementById("txtToDate").valueAsDate = today;
    const lastMonth = new Date(today.getFullYear(), today.getMonth() - 1, today.getDate());
    document.getElementById("txtFromDate").valueAsDate = lastMonth;

    $btnSubmit.on('click', function () {
        const fromDateStr = $('#txtFromDate').val();
        const toDateStr = $('#txtToDate').val();
        const statusFilter = $('#ddlStatus').val();

        if (!fromDateStr || !toDateStr) {
            ttAlert("Validation Required", "Please specify a valid date range to query the log.", "warning");
            return;
        }

        $emptyState.hide();
        $reportOutput.hide();
        $reportLoader.show();

        const reqData = {
            fromDateStr: fromDateStr,
            toDateStr: toDateStr,
            statusFilter: statusFilter
        };

        CallBaseScriptMethod('EmergencyReplacementLogReport.aspx/GetEmergencyReplacementLogs', reqData, function (res) {
            $reportLoader.hide();

            if (!res.Success) {
                ttAlert('Query Failure', 'Unable to retrieve replacement logs: ' + res.Message, 'error');
                $emptyState.show();
                return;
            }

            if (!res.Data || res.Data.length === 0) {
                renderEmptyLog();
                $reportOutput.fadeIn(400);
                return;
            }

            renderLogs(res.Data);
            $reportOutput.fadeIn(400);
        });
    });
});

function renderEmptyLog() {
    $('#reportOutputGrid').html(`
        <div style="padding: 60px 0; text-align: center; background: #ffffff; border-radius: 12px; border: 1px dashed #cbd5e1;">
            <div style="width: 70px; height: 70px; background: #f8fafc; border-radius: 50%; display: flex; align-items: center; justify-content: center; margin: 0 auto 15px auto;">
                <i class="fas fa-check-circle" style="font-size: 28px; color: #10b981;"></i>
            </div>
            <h3 style="font-size: 17px; font-weight: 700; color: #334155; margin-bottom: 6px;">Zero Exceptions Found</h3>
            <p style="color: #64748b; font-size: 13.5px;">No JIT substitutions or manual emergency replacements matched your criteria.</p>
        </div>
    `);
}

function renderLogs(data) {
    let html = `<div class="lectures-list-wrapper">`;
    
    // Group logs by Date to add natural dividers
    let currentGroupDate = "";

    data.forEach(log => {
        
        if (currentGroupDate !== log.AbsentDate) {
            html += `
                <div style="font-size: 15px; font-weight: 800; color: #1e293b; margin: 24px 0 12px 0; display:flex; align-items:center; gap:10px;">
                    <i class="far fa-calendar-alt" style="color: #4f46e5;"></i> ${log.AbsentDate}
                </div>
            `;
            currentGroupDate = log.AbsentDate;
        }

        const substituteName = log.SuggestedTeacherName !== "Open Pool" ? log.SuggestedTeacherName : (log.AcceptedTeacherName !== "--" ? log.AcceptedTeacherName : "Open Pool (Unassigned)");
        const statusBadgeClass = "status-" + log.Status;

        html += `
            <div class="log-card" style="flex-wrap: wrap;">
                <div style="display: flex; width: 100%; gap: 20px; align-items: center;">
                    <div class="log-date-col">
                        <div class="period-badge"><i class="far fa-clock"></i> ${log.PeriodTime}</div>
                    </div>
                    
                    <div class="log-details-col">
                        <div class="log-subject">${log.OriginalSubjectName}</div>
                        <div class="log-class"><i class="fas fa-users" style="margin-right:4px;"></i> Class ${log.OriginalClass}-${log.OriginalDivision}</div>
                    </div>
                    
                    <div class="log-teacher-col">
                        <div class="teacher-badge">
                            <span>Original / Absent</span>
                            <span>${log.AbsentTeacherName}</span>
                        </div>
                        
                        <i class="fas fa-long-arrow-alt-right exchange-icon"></i>
                        
                        <div class="teacher-badge">
                            <span>Replaced By</span>
                            <span style="color: #4f46e5;">${substituteName}</span>
                        </div>
                    </div>
                    
                    <div class="log-status-col">
                        <div class="status-badge ${statusBadgeClass}">${log.Status}</div>
                    </div>
                </div>
                ${log.Comments ? `
                <div style="width: 100%; margin-top: 12px; padding-top: 12px; border-top: 1px dashed #e2e8f0;">
                    <div class="log-comments"><i class="fas fa-info-circle"></i> ${log.Comments}</div>
                </div>` : ''}
            </div>
        `;
    });

    html += `</div>`;
    $('#reportOutputGrid').html(html);
}
