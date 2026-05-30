class CreateClassTTService extends ClassTTBase {
    constructor() { super(); this.page = "CreateClassTT.aspx"; }
    async getSummaries() { return await this.post("GetTimetableSummaries", {}, this.page); }
    async getConfigPackage(batch, cls, div) {
        return await this.post("GetTimetableConfigPackage", { batch: batch, cls: cls, div: div }, this.page);
    }
    async autoGenerate(batch, cls, div) {
        return await this.post("AutoGenerate", { batch: batch, cls: cls, div: div }, this.page);
    }
    async saveGenerated(list, batch, cls, div) {
        return await this.post("SaveGeneratedTimetable", { list: list, batch: batch, cls: cls, div: div }, this.page);
    }
    async deleteTimetable(batch, cls, div) {
        return await this.post("DeleteTimetable", { batch: batch, cls: cls, div: div }, this.page);
    }
    async initializeDefaultPeriods(batch, cls, div, periodCount, startTime) {
        return await this.post("InitializeDefaultPeriods", { batch: batch, cls: cls, div: div, periodCount: periodCount, startTime: startTime }, this.page);
    }
}
window.CreateClassTTService = CreateClassTTService;
