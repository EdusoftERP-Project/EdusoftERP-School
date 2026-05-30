class ResourceMasterService extends ClassTTBase {
    constructor(pageName = "ClassTTResource.aspx") {
        super();
        this.pageName = pageName;
    }

    async getAll() {
        return await this.post("GetAllResources", {}, this.pageName);
    }

    async save(model) {
        return await this.post("SaveResource", { model: model }, this.pageName);
    }

    async delete(id) {
        return await this.post("DeleteResource", { id: id }, this.pageName);
    }

    async getMappings() {
        return await this.post("GetSubjectResourceMappings", {}, this.pageName);
    }

    async saveMapping(model) {
        return await this.post("SaveSubjectResourceMapping", { model: model }, this.pageName);
    }

    async deleteMapping(id) {
        return await this.post("DeleteSubjectResourceMapping", { id: id }, this.pageName);
    }

    async getSubjects() {
        return await this.post("GetAllSubjects", {}, this.pageName);
    }

    async getAvailability() {
        return await this.post("GetTeacherAvailability", {}, this.pageName);
    }

    async saveAvailability(model) {
        return await this.post("SaveTeacherAvailability", { model: model }, this.pageName);
    }

    async getConstraints() {
        return await this.post("GetTeacherConstraints", {}, this.pageName);
    }

    async saveConstraints(model) {
        return await this.post("SaveTeacherConstraints", { model: model }, this.pageName);
    }

    async deleteConstraint(id) {
        return await this.post("DeleteTeacherConstraint", { id: id }, this.pageName);
    }
}

window.ResourceMasterService = ResourceMasterService;
