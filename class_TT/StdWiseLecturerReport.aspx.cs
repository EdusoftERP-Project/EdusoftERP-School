using System;
using System.Collections.Generic;
using System.Web.Services;

public partial class class_TT_StdWiseLecturerReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
    public static ServiceResponse<TimetableConfigPackage> GetTimetableConfigPackage(string batch, string cls, string div)
    {
        var svc = new ClassTimeTableService();
        return svc.GetTimetableConfigPackage(batch, cls, div);
    }
}