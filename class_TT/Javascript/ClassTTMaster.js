/**
 * ClassTTMasterController - Lightweight orchestrator.
 * Expanded to natively initialize and synchronize SubjectTeacherCountModal system.
 */
class ClassTTMasterController {
    constructor() {
        this.service = new SubjectMasterNewService();
        
        this.featureNav = null;
        this.subjectList = null;
        this.subjectModal = null;
        this.assignModal = null;
        this.periodModal = null;
        this.durationModal = null;
        this.subjectTypeModal = null;
        this.teacherCountModal = null;
        this.divisionModal = null;
    }

    init() {
        // 1. Instantiate Feature Navigation Component
        this.featureNav = new FeatureNavComponent({
            containerId: 'featureNavContainer',
            activeFeature: 'subject_type',
            features: [
                { value: 'subject_type', label: 'Subject Type Master' },
                { value: 'subject_master', label: 'Subject Master' },
                { value: 'subject_teacher_count', label: 'Subject Teacher Count' },
                { value: 'subject_assign_teacher', label: 'Subject Assign Teacher' },
                { value: 'division_subject_assignment', label: 'Division Subject Assignment' },
                { value: 'division_teacher_assignment', label: 'Division Teacher Assignment' }
            ],
            onChange: (feature) => {
                this.switchFeature(feature);
            }
        });

        // 2. Instantiate Right Table List Component
        this.subjectList = new SubjectListCard({
            containerId: 'subjectListContainer',
            service: this.service,
            onEdit: (item) => {
                const mod = this.subjectList.activeModule;
                if (mod === 'subject_type') { if (this.subjectTypeModal) this.subjectTypeModal.open(item); }
                else if (mod === 'subject_master') { if (this.subjectModal) this.subjectModal.edit(item); }
                else if (mod === 'subject_teacher_count') { if (this.teacherCountModal) this.teacherCountModal.open(); }
                else if (mod === 'subject_assign_teacher') { if (this.assignModal) this.assignModal.edit(item); }
                else if (mod === 'division_subject_assignment') { if (this.divisionModal) this.divisionModal.edit(item); }
                else if (mod === 'division_teacher_assignment') { if (this.divTeacherModal) this.divTeacherModal.edit(item.BatchCode, item.ClassName, item.Division); }
                else if (mod === 'period_configuration') { if (this.periodModal) this.periodModal.edit(item); }
                else { if (this.durationModal) this.durationModal.edit(item); }
            },
            onOpenModal: () => {
                const mod = this.subjectList.activeModule;
                if (mod === 'subject_type') { if (this.subjectTypeModal) this.subjectTypeModal.open(); }
                else if (mod === 'subject_master') { if (this.subjectModal) this.subjectModal.open(); }
                else if (mod === 'subject_teacher_count') { if (this.teacherCountModal) this.teacherCountModal.open(); }
                else if (mod === 'subject_assign_teacher') { if (this.assignModal) this.assignModal.open(); }
                else if (mod === 'division_subject_assignment') { if (this.divisionModal) this.divisionModal.open(); }
                else if (mod === 'division_teacher_assignment') { if (this.divTeacherModal) this.divTeacherModal.open(); }
                else if (mod === 'period_configuration') { if (this.periodModal) this.periodModal.open(); }
                else { if (this.durationModal) this.durationModal.open(); }
            }
        });

        // 3. Instantiate Multi-Add / Single-Edit Subject Modal Component
        this.subjectModal = new SubjectMasterModal({
            onSave: async (models) => {
                const res = await this.service.saveMultiple(models);
                if (res && res.Success) { this.service.showToast(res.Message, "success"); this.subjectList.load(); }
                else throw new Error(res.Message);
            }
        });

        // 4. Instantiate Teacher Count Bulk Manager
        this.teacherCountModal = new SubjectTeacherCountModal({
            service: this.service,
            onSave: async () => {
                this.service.showToast("Teacher limits configured successfully.", "success");
                this.subjectList.load();
            }
        });

        // 5. Instantiate Subject Assign Teacher Modal Component
        this.assignModal = new SubjectAssignTeacherModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.saveTeacherAssignments(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // 6. Instantiate Day Wise Period Configuration Modal Component
        this.periodModal = new PeriodConfigModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.savePeriodConfigs(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // 7. Instantiate Subject Wise Period Duration Modal Component
        this.durationModal = new SubjectPeriodModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.saveSubjectPeriods(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // 8. Instantiate Subject Type Modal Component
        this.subjectTypeModal = new SubjectTypeModal({
            service: this.service,
            onSave: () => { this.subjectList.load(); }
        });

        // 9. Instantiate Division Assignment Modal Component
        this.divisionModal = new DivisionSubjectAssignmentModal({
            service: this.service,
            onSave: async () => {
                this.service.showToast("Division subjects updated.", "success");
                this.subjectList.load();
            }
        });

        // 10. Instantiate Division Teacher Allocation Modal Component
        this.divTeacherModal = new DivisionTeacherAssignmentModal({
            service: this.service,
            onSave: async () => {
                this.subjectList.load();
            }
        });

        // Crucial step: ensure active module is correct for initial render
        this.subjectList.activeModule = 'subject_type';
        this.subjectList.render();
        this.subjectList.load();
    }

    switchFeature(feature) {
        this.subjectList.activeModule = feature;
        this.subjectList.render();
        this.subjectList.load();
    }
}

// Instantiate and bind to global scope on page load
document.addEventListener('DOMContentLoaded', () => {
    window.ttController = new ClassTTMasterController();
    window.ttController.init();
});
