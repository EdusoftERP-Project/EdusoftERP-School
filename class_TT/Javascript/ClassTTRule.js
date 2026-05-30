/**
 * ClassTTRuleController - Specific controller for ClassTTRule.aspx
 * Orchestrates ONLY Period Configuration and Subject Period Duration modules.
 */
class ClassTTRuleController {
    constructor() {
        this.service = new SubjectMasterNewService("ClassTTRule.aspx");
        this.featureNav = null;
        this.subjectList = null;
        
        // Modals specialized for this context
        this.periodModal = null;
        this.durationModal = null;
        this.limitModal = null;
        this.daywiseModal = null;
        this.continuousModal = null;
        this.recessModal = null;
    }

    init() {
        // 1. Instantiate Nav for ONLY the Rule based items
        this.featureNav = new FeatureNavComponent({
            containerId: 'featureNavContainer',
            activeFeature: 'period_configuration', // Defaults to Period Config
            features: [
                { value: 'period_configuration', label: 'Period Configuration' },
                { value: 'subject_period_duration', label: 'Subject Duration Setup' },
                { value: 'subject_weekly_limit', label: 'Subject Weekly Lecture Limit' },
                { value: 'subject_daywise_rule', label: 'Subject Daywise Lecture Rule' },
                { value: 'subject_continuous_rule', label: 'Subject Continuous Rule' },
                { value: 'recess_details', label: 'Recess Details Setup' }
            ],
            onChange: (feature) => {
                this.switchFeature(feature);
            }
        });

        // 2. Instantiate Grid/Card component
        this.subjectList = new SubjectListCard({
            containerId: 'subjectListContainer',
            service: this.service,
            onEdit: (item) => {
                const mod = this.subjectList.activeModule;
                if (mod === 'period_configuration') { if (this.periodModal) this.periodModal.edit(item); }
                else if (mod === 'subject_period_duration') { if (this.durationModal) this.durationModal.edit(item); }
                else if (mod === 'subject_weekly_limit') { if (this.limitModal) this.limitModal.edit(item); }
                else if (mod === 'subject_daywise_rule') { if (this.daywiseModal) this.daywiseModal.edit(item); }
                else if (mod === 'subject_continuous_rule') { if (this.continuousModal) this.continuousModal.edit(item); }
                else if (mod === 'recess_details') { if (this.recessModal) this.recessModal.edit(item); }
            },
            onOpenModal: () => {
                const mod = this.subjectList.activeModule;
                if (mod === 'period_configuration') { if (this.periodModal) this.periodModal.open(); }
                else if (mod === 'subject_period_duration') { if (this.durationModal) this.durationModal.open(); }
                else if (mod === 'subject_weekly_limit') { if (this.limitModal) this.limitModal.open(); }
                else if (mod === 'subject_daywise_rule') { if (this.daywiseModal) this.daywiseModal.open(); }
                else if (mod === 'subject_continuous_rule') { if (this.continuousModal) this.continuousModal.open(); }
                else if (mod === 'recess_details') { if (this.recessModal) this.recessModal.open(); }
            }
        });

        // 3. Instantiate Day Wise Period Configuration Modal
        this.periodModal = new PeriodConfigModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.savePeriodConfigs(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // 4. Instantiate Subject Wise Period Duration Modal
        this.durationModal = new SubjectPeriodModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.saveSubjectPeriods(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // 5. Instantiate Subject Weekly Limit Modal
        this.limitModal = new SubjectWeeklyLimitModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.saveSubjectWeeklyLimits(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // 6. Instantiate Subject Daywise Rule Modal
        this.daywiseModal = new SubjectDaywiseRuleModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.saveSubjectDaywiseRules(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // 7. Instantiate Subject Continuous Rule Modal
        this.continuousModal = new SubjectContinuousRuleModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.saveSubjectContinuousRules(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // 8. Instantiate Recess Config Modal
        this.recessModal = new RecessConfigModal({
            service: this.service,
            onSave: async (models) => {
                const response = await this.service.saveRecessConfigs(models);
                if (response && response.Success) { this.service.showToast(response.Message, "success"); this.subjectList.load(); }
                else throw new Error(response.Message);
            }
        });

        // Boot sequence initialization
        this.subjectList.activeModule = 'period_configuration';
        this.subjectList.render();
        this.subjectList.load();
    }

    switchFeature(feature) {
        this.subjectList.activeModule = feature;
        this.subjectList.render();
        this.subjectList.load();
    }
}

// Auto-initialization context
document.addEventListener('DOMContentLoaded', () => {
    window.ttController = new ClassTTRuleController();
    window.ttController.init();
});
