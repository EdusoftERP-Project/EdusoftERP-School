document.addEventListener("DOMContentLoaded", () => {
    const svc = new CreateClassTTService();
    const subSvc = new SubjectMasterNewService(); // Service mapping for assignments

    let currentActiveBuilder = null;

    // Shared dynamic lifecycle re-hydration after assignments are committed
    const handleIntegratedSave = async () => {
        if (!currentActiveBuilder || !currentActiveBuilder.data) return;
        const d = currentActiveBuilder.data;
        
        const container = document.getElementById('ttListContainer');
        if (container) {
            container.innerHTML = `
                <div style="display:flex; flex-direction:column; align-items:center; justify-content:center; padding:80px 0; gap:15px;">
                    <div style="width:45px; height:45px; border:4px solid #f3f3f3; border-top:4px solid #4f46e5; border-radius:50%; animation:spin 1s linear infinite;"></div>
                    <p style="font-weight:600; color:#4b5563; font-size:15px;">Re-syncing configuration matrix...</p>
                </div>
            `;
        }

        try {
            const r = await svc.getConfigPackage(d.batch, d.className, d.division);
            if (r && r.Success) {
                currentActiveBuilder.data.config = r.Data;
                currentActiveBuilder.currentGridData = r.Data.ExistingPlacements || [];
                currentActiveBuilder.render();
                svc.showToast("Workflow checklist synchronized successfully!", "success");
            }
        } catch (err) {
            console.error(err);
            svc.showToast("Failed to re-sync workflow status.", "error");
        }
    };

    // Instantiate unified global configuration modals
    const divSubModal = new DivisionSubjectAssignmentModal({
        service: subSvc,
        onSave: handleIntegratedSave
    });

    const divTeacherModal = new DivisionTeacherAssignmentModal({
        service: subSvc,
        onSave: handleIntegratedSave
    });

    const periodConfigModal = new PeriodConfigModal({
        service: subSvc,
        onSave: async (models) => {
            try {
                // Execute database persistence since the original component delegates execution here
                const res = await subSvc.savePeriodConfigs(models);
                if (res && res.Success) {
                    subSvc.showToast("Period layout configurations committed successfully!", "success");
                    await handleIntegratedSave();
                } else {
                    subSvc.showToast(res.Message || "Save refused by server.", "error");
                }
            } catch (err) {
                console.error(err);
                subSvc.showToast(err.message || "Network fault encountered while committing layouts.", "error");
            }
        }
    });

    const subjectLimitModal = new SubjectWeeklyLimitModal({
        service: subSvc,
        onSave: async (models) => {
            try {
                const res = await subSvc.saveSubjectWeeklyLimits(models);
                if (res && res.Success) {
                    subSvc.showToast("Subject weekly lecture limits updated successfully!", "success");
                    await handleIntegratedSave();
                } else {
                    subSvc.showToast(res.Message || "Failed to save weekly limits.", "error");
                }
            } catch (e) {
                console.error(e);
                subSvc.showToast(e.message || "System encountered an error while saving limits.", "error");
            }
        }
    });

    const selectionModal = new TimeTableSelectionModal({
        service: svc,
        onProceed: (data) => {
            console.log("CONFIG AGGREGATED DATA:", data);
            // Instantiate & Render The Grid Builder Canvas
            currentActiveBuilder = new TimeTableBuilder({
                containerId: 'ttListContainer',
                service: svc,
                data: data,
                divSubModal: divSubModal,
                divTeacherModal: divTeacherModal,
                periodConfigModal: periodConfigModal,
                subjectLimitModal: subjectLimitModal
            });
        }
    });

    // Render Table Dashboard List
    const list = new TimeTableList({
        containerId: 'ttListContainer',
        service: svc,
        onAddNew: () => {
            selectionModal.open();
        },
        onEdit: async (item) => {
            const l = document.getElementById('jsLoaderTT');
            if(l) l.style.display = 'flex';
            svc.showToast(`Retrieving timetable for ${item.ClassName} - ${item.Division}...`, 'info');
            try {
                const r = await svc.getConfigPackage(item.BatchCode, item.ClassName, item.Division);
                if(r && r.Success) {
                    currentActiveBuilder = new TimeTableBuilder({
                        containerId: 'ttListContainer',
                        service: svc,
                        data: {
                            batch: item.BatchCode,
                            className: item.ClassName,
                            division: item.Division,
                            config: r.Data
                        },
                        divSubModal: divSubModal,
                        divTeacherModal: divTeacherModal,
                        periodConfigModal: periodConfigModal,
                        subjectLimitModal: subjectLimitModal
                    });
                } else {
                    svc.showToast(r.Message || "Data retrieval failure", "error");
                }
            } catch(e) {
                console.error(e);
                svc.showToast("Network fault while loading timetable", "error");
            } finally {
                if(l) l.style.display = 'none';
            }
        },
        onDownload: async (item) => {
            const l = document.getElementById('jsLoaderTT');
            if(l) l.style.display = 'flex';
            svc.showToast(`Preparing high-fidelity printable view for ${item.ClassName}...`, 'info');
            try {
                const r = await svc.getConfigPackage(item.BatchCode, item.ClassName, item.Division);
                if (r && r.Success) {
                    svc.printTimeTable(item, r.Data);
                } else {
                    svc.showToast(r.Message || "Failed to prepare print layout.", "error");
                }
            } catch (err) {
                console.error(err);
                svc.showToast("Critical error encountered during layout export.", "error");
            } finally {
                if(l) l.style.display = 'none';
            }
        },
        onDownloadExcel: async (item) => {
            const l = document.getElementById('jsLoaderTT');
            if(l) l.style.display = 'flex';
            svc.showToast(`Generating Excel report for ${item.ClassName}...`, 'info');
            try {
                const r = await svc.getConfigPackage(item.BatchCode, item.ClassName, item.Division);
                if (r && r.Success) {
                    svc.downloadExcelTimeTable(item, r.Data);
                } else {
                    svc.showToast(r.Message || "Failed to retrieve configuration for Excel.", "error");
                }
            } catch (err) {
                console.error(err);
                svc.showToast("Error generating Excel spreadsheet.", "error");
            } finally {
                if(l) l.style.display = 'none';
            }
        },
        onDelete: async (item) => {
            if(!confirm(`Are you absolutely sure you want to PERMANENTLY DELETE the timetable for ${item.ClassName} (Div: ${item.Division})?`)) return;
            try {
                const r = await svc.deleteTimetable(item.BatchCode, item.ClassName, item.Division);
                if(r && r.Success) {
                    svc.showToast("Timetable purged from master database.", "success");
                    list.load(); // Refresh dashboards
                } else {
                    svc.showToast(r.Message || "Purge error", "error");
                }
            } catch(e) {
                console.error(e);
                svc.showToast("Database communication fault during delete.", "error");
            }
        }
    });
});
