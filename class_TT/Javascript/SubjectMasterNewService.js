/**
 * SubjectMasterNewService - Manages API interactions for tblSubjectMasterNew
 * Inherits from ClassTTBase to leverage standard POST calls.
 */
class SubjectMasterNewService extends ClassTTBase {
    constructor(pageName = "ClassTTMaster.aspx") {
        super();
        this.pageName = pageName; // Default target endpoint, overrides permitted.
    }

    /**
     * Saves or updates a subject master record.
     * @param {object} model - SubjectMasterNewModel payload
     * @returns {Promise<object>} ServiceResponse with saved ID or updated details
     */
    async save(model) {
        return await this.post("SaveSubjectMaster", { model: model }, this.pageName);
    }

    /**
     * Saves multiple subject master records.
     * @param {Array<object>} models - Array of SubjectMasterNewModel payloads
     * @returns {Promise<object>} ServiceResponse containing bulk save summary
     */
    async saveMultiple(models) {
        return await this.post("SaveMultipleSubjects", { models: models }, this.pageName);
    }


    /**
     * Gets all subject master records for the current academic year.
     * @returns {Promise<object>} ServiceResponse containing list of subjects
     */
    async getAll() {
        return await this.post("GetSubjects", {}, this.pageName);
    }

    /**
     * Gets a single subject master record by its unique ID.
     * @param {number} id - Record ID
     * @returns {Promise<object>} ServiceResponse containing the subject model
     */
    async getById(id) {
        return await this.post("GetSubjectDetail", { id: id }, this.pageName);
    }

    /**
     * Deletes a subject master record by its unique ID.
     * @param {number} id - Record ID
     * @returns {Promise<object>} ServiceResponse with boolean success indicator
     */
    async delete(id) {
        return await this.post("DeleteSubjectMaster", { id: id }, this.pageName);
    }

    /**
     * Saves or updates a teacher-to-subject assignment.
     * @param {object} model - SubjectAssignTeacherModel payload
     */
    async saveTeacherAssignment(model) {
        return await this.post("SaveTeacherAssignment", { model: model }, this.pageName);
    }

    /**
     * Saves multiple teacher-to-subject assignments in bulk.
     * @param {Array<object>} models - Array of SubjectAssignTeacherModel payloads
     */
    async saveTeacherAssignments(models) {
        return await this.post("SaveTeacherAssignments", { models: models }, this.pageName);
    }

    /**
     * Gets all teacher-to-subject assignments.
     */
    async getTeacherAssignments() {
        return await this.post("GetTeacherAssignments", {}, this.pageName);
    }

    /**
     * Deletes a teacher assignment by its unique ID.
     */
    async deleteTeacherAssignment(id) {
        return await this.post("DeleteTeacherAssignment", { id: id }, this.pageName);
    }

    /**
     * Gets active teachers from the Teacher Master database.
     */
    async getActiveTeachers() {
        return await this.post("GetActiveTeachers", {}, this.pageName);
    }

    /**
     * Saves day wise period configurations in bulk.
     */
    async savePeriodConfigs(models) {
        return await this.post("SavePeriodConfigs", { models: models }, this.pageName);
    }

    /**
     * Gets all day wise period configurations.
     */
    async getPeriodConfigs() {
        return await this.post("GetPeriodConfigs", {}, this.pageName);
    }

    /**
     * Deletes period configurations for a specific batch and class.
     */
    async deletePeriodConfig(batchCode, className, division) {
        return await this.post("DeletePeriodConfig", { batchCode: batchCode, className: className, division: division }, this.pageName);
    }

    /**
     * Saves subject period configurations in bulk.
     */
    async saveSubjectPeriods(models) {
        return await this.post("SaveSubjectPeriods", { models: models }, this.pageName);
    }

    /**
     * Gets all subject period configurations.
     */
    async getSubjectPeriods() {
        return await this.post("GetSubjectPeriods", {}, this.pageName);
    }

    /**
     * Deletes subject period configurations for a specific batch and class.
     */
    async deleteSubjectPeriod(batchCode, className, division) {
        return await this.post("DeleteSubjectPeriod", { batchCode: batchCode, className: className, division: division }, this.pageName);
    }

    /**
     * Saves or updates a Subject Type definition.
     */
    async saveSubjectType(model) {
        return await this.post("SaveSubjectType", { model: model }, this.pageName);
    }

    /**
     * Gets all active Subject Types.
     */
    async getSubjectTypes() {
        return await this.post("GetSubjectTypes", {}, this.pageName);
    }

    /**
     * Deletes a Subject Type by its unique ID.
     */
    async deleteSubjectType(id) {
        return await this.post("DeleteSubjectType", { id: id }, this.pageName);
    }

    /**
     * Saves subject teacher counts in bulk.
     */
    async saveSubjectTeacherCounts(models) {
        return await this.post("SaveSubjectTeacherCounts", { models: models }, this.pageName);
    }

    /**
     * Gets all global subject teacher counts.
     */
    async getSubjectTeacherCounts() {
        return await this.post("GetSubjectTeacherCounts", {}, this.pageName);
    }

    /**
     * Fetches available divisions for the selected Batch/Class from tblclassmaster.
     */
    async getDivisions(batchCode, className) {
        return await this.post("GetDivisions", { batchCode: batchCode, className: className }, this.pageName);
    }

    /**
     * Gets all Division Subject Assignments.
     */
    async getDivisionSubjectAssignments() {
        return await this.post("GetDivisionSubjectAssignments", {}, this.pageName);
    }

    /**
     * Commits multiple subject assignments to a specific Division in bulk.
     */
    async saveDivisionSubjectAssignments(models) {
        return await this.post("SaveDivisionSubjectAssignments", { models: models }, this.pageName);
    }

    /**
     * Fully clears assignment mapping for a single distinct educational vector.
     */
    async deleteDivisionSubjectAssignment(batch, className, div) {
        return await this.post("DeleteDivisionSubjectAssignment", { batch: batch, className: className, div: div }, this.pageName);
    }

    /**
     * Fetches all active distinct combinations of Batch + Class + Division from system.
     */
    async getClassMasterCombos() {
        return await this.post("GetClassMasterCombos", {}, this.pageName);
    }

    /**
     * Atomically wipes and commits entire school assignment ecosystem in one payload.
     */
    async saveAllDivisionSubjectAssignments(models) {
        return await this.post("SaveAllDivisionSubjectAssignments", { models: models }, this.pageName);
    }

    /**
     * Exposes all active division-wise teacher allocations for institutional mapping.
     */
    async getDivisionTeacherAssignments() {
        return await this.post("GetDivisionTeacherAssignments", {}, this.pageName);
    }

    /**
     * Commit focused teacher mappings for a discrete pedagogical bracket.
     */
    async saveDivisionTeacherAssignments(models, batch, className, div) {
        return await this.post("SaveDivisionTeacherAssignments", { models: models, batch: batch, className: className, div: div }, this.pageName);
    }

    /**
     * Context-filtered fetch strictly retrieving subjects active in specified cohort registry.
     */
    async getMappedSubjectsForClass(batchCode, className, division) {
        return await this.post("GetMappedSubjectsForClass", { batchCode: batchCode, className: className, division: division }, this.pageName);
    }

    async getSubjectWeeklyLimits(batchCode, className, division) {
        return await this.post("GetSubjectWeeklyLimits", { batchCode: batchCode, className: className, division: division }, "ClassTTRule.aspx");
    }
 
    async saveSubjectWeeklyLimits(models) {
        return await this.post("SaveSubjectWeeklyLimits", { models: models }, "ClassTTRule.aspx");
    }
 
    async getSubjectDaywiseRules(batchCode, className, division) {
        return await this.post("GetSubjectDaywiseRules", { batchCode: batchCode, className: className, division: division }, "ClassTTRule.aspx");
    }
 
    async saveSubjectDaywiseRules(models) {
        return await this.post("SaveSubjectDaywiseRules", { models: models }, "ClassTTRule.aspx");
    }
 
    async getSubjectContinuousRules(batchCode, className, division) {
        return await this.post("GetSubjectContinuousRules", { batchCode: batchCode, className: className, division: division }, "ClassTTRule.aspx");
    }
 
    async saveSubjectContinuousRules(models) {
        return await this.post("SaveSubjectContinuousRules", { models: models }, "ClassTTRule.aspx");
    }

    async getRecessConfigs() {
        return await this.post("GetRecessConfigs", {}, "ClassTTRule.aspx");
    }

    async saveRecessConfigs(models) {
        return await this.post("SaveRecessConfigs", { models: models }, "ClassTTRule.aspx");
    }

    async deleteRecessConfig(batchCode, className, division) {
        return await this.post("DeleteRecessConfig", { batchCode: batchCode, className: className, division: division }, "ClassTTRule.aspx");
    }
}

// Export to global scope
window.SubjectMasterNewService = SubjectMasterNewService;
