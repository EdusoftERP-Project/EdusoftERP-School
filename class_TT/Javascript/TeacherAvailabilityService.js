class TeacherAvailabilityService extends ClassTTBase {
    constructor() { super(); this.page = "ClassTTTeacherRule.aspx"; }
    async get() { return await this.post("GetTeacherAvailability", {}, this.page); }
    async save(list) { return await this.post("SaveTeacherAvailability", { model: list }, this.page); }
}
window.TeacherAvailabilityService = TeacherAvailabilityService;
