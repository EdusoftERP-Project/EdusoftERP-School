using System;
using System.Collections.Generic;
using System.Web.Services;

public partial class class_TT_CreateClassTT : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e) { }

    [WebMethod]
    public static ServiceResponse<List<TimetableSummaryModel>> GetTimetableSummaries()
    {
        var svc = new ClassTimeTableService();
        return svc.GetTimetableSummaries();
    }
    [WebMethod]
    public static ServiceResponse<TimetableConfigPackage> GetTimetableConfigPackage(string batch, string cls, string div)
    {
        var svc = new ClassTimeTableService();
        return svc.GetTimetableConfigPackage(batch, cls, div);
    }

    [WebMethod]
    public static ServiceResponse<List<string>> GetBatchCodes()
    {
        var svc = new DivisionAssignmentService();
        return svc.GetBatchCodes();
    }

    [WebMethod]
    public static ServiceResponse<List<string>> GetClassNames(string batchCode)
    {
        var svc = new DivisionAssignmentService();
        return svc.GetClassNames(batchCode);
    }

    [WebMethod]
    public static ServiceResponse<List<string>> GetDivisions(string batchCode, string className)
    {
        var svc = new DivisionAssignmentService();
        return svc.GetDivisions(batchCode, className);
    }

    [WebMethod]
    public static ServiceResponse<List<ClassTimeTableModel>> AutoGenerate(string batch, string cls, string div)
    {
        var svc = new AutoGeneratorService();
        return svc.Generate(batch, cls, div);
    }

    [WebMethod]
    public static ServiceResponse<string> SaveGeneratedTimetable(List<ClassTimeTableModel> list, string batch, string cls, string div)
    {
        var svc = new AutoGeneratorService();
        return svc.SaveTimetable(list, batch, cls, div);
    }

    [WebMethod]
    public static ServiceResponse<bool> DeleteTimetable(string batch, string cls, string div)
    {
        var svc = new ClassTimeTableService();
        return svc.DeleteTimetable(batch, cls, div);
    }

    [WebMethod]
    public static ServiceResponse<bool> InitializeDefaultPeriods(string batch, string cls, string div, int periodCount, string startTime)
    {
        var svc = new ClassTimeTableService();
        return svc.InitializeDefaultPeriods(batch, cls, div, periodCount, startTime);
    }
}