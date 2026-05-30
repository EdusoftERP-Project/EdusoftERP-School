using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;

public partial class class_TT_ClassTTRule : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            HttpContext.Current.Session["UserName"] = myCookie["UName"];
            HttpContext.Current.Session["acadmicyear"] = myCookie["AC"];
            HttpContext.Current.Session["UserID"] = myCookie["UI"];
            HttpContext.Current.Session["Name"] = myCookie["Name"];
            HttpContext.Current.Session["GroupID"] = myCookie["GroupID"];
            HttpContext.Current.Session["GroupName"] = myCookie["GroupName"];
            HttpContext.Current.Session["Year"] = myCookie["Year"];
            HttpContext.Current.Session["Sname"] = myCookie["Sname"];
            HttpContext.Current.Session["trust"] = myCookie["trust"];
            HttpContext.Current.Session["Access"] = myCookie["Access"];
        }
    }

    [WebMethod]
    public static ServiceResponse<List<ClassMasterComboModel>> GetClassMasterCombos()
    {
        var svc = new DivisionAssignmentService();
        return svc.GetClassMasterCombos();
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectMasterNewModel>> GetSubjects()
    {
        var service = new SubjectMasterNewService();
        return service.GetAllSubjects();
    }

    [WebMethod]
    public static ServiceResponse<string> SavePeriodConfigs(List<PeriodConfigModel> models)
    {
        var service = new PeriodConfigService();
        return service.SavePeriodConfigs(models);
    }

    [WebMethod]
    public static ServiceResponse<List<PeriodConfigModel>> GetPeriodConfigs()
    {
        var service = new PeriodConfigService();
        return service.GetAllPeriodConfigs();
    }

    [WebMethod]
    public static ServiceResponse<bool> DeletePeriodConfig(string batchCode, string className, string division)
    {
        var service = new PeriodConfigService();
        return service.DeletePeriodConfig(batchCode, className, division);
    }

    [WebMethod]
    public static ServiceResponse<string> SaveSubjectPeriods(List<SubjectPeriodModel> models)
    {
        var service = new SubjectPeriodService();
        return service.SaveSubjectPeriods(models);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectPeriodModel>> GetSubjectPeriods()
    {
        var service = new SubjectPeriodService();
        return service.GetAllSubjectPeriods();
    }

    [WebMethod]
    public static ServiceResponse<bool> DeleteSubjectPeriod(string batchCode, string className, string division)
    {
        var service = new SubjectPeriodService();
        return service.DeleteSubjectPeriod(batchCode, className, division);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectMasterNewModel>> GetMappedSubjectsForClass(string batchCode, string className, string division)
    {
        var service = new SubjectPeriodService();
        return service.GetMappedSubjectsForClass(batchCode, className, division);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectWeeklyLimitModel>> GetSubjectWeeklyLimits(string batchCode, string className, string division)
    {
        var svc = new DivisionAssignmentService();
        return svc.GetSubjectWeeklyLimits(batchCode, className, division);
    }

    [WebMethod]
    public static ServiceResponse<string> SaveSubjectWeeklyLimits(List<SubjectWeeklyLimitModel> models)
    {
        var svc = new DivisionAssignmentService();
        return svc.SaveSubjectWeeklyLimits(models);
    }

    [WebMethod]
    public static ServiceResponse<List<DivisionSubjectAssignmentModel>> GetDivisionSubjectAssignments()
    {
        var svc = new DivisionAssignmentService();
        return svc.GetDivisionSubjectAssignments();
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectDaywiseLectureRuleModel>> GetSubjectDaywiseRules(string batchCode, string className, string division)
    {
        var svc = new DivisionAssignmentService();
        return svc.GetSubjectDaywiseRules(batchCode, className, division);
    }

    [WebMethod]
    public static ServiceResponse<string> SaveSubjectDaywiseRules(List<SubjectDaywiseLectureRuleModel> models)
    {
        var svc = new DivisionAssignmentService();
        return svc.SaveSubjectDaywiseRules(models);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectContinuousLectureRuleModel>> GetSubjectContinuousRules(string batchCode, string className, string division)
    {
        var svc = new DivisionAssignmentService();
        return svc.GetSubjectContinuousRules(batchCode, className, division);
    }

    [WebMethod]
    public static ServiceResponse<string> SaveSubjectContinuousRules(List<SubjectContinuousLectureRuleModel> models)
    {
        var svc = new DivisionAssignmentService();
        return svc.SaveSubjectContinuousRules(models);
    }

    [WebMethod]
    public static ServiceResponse<List<RecessConfigModel>> GetRecessConfigs()
    {
        var service = new RecessConfigService();
        return service.GetAllRecessConfigs();
    }

    [WebMethod]
    public static ServiceResponse<string> SaveRecessConfigs(List<RecessConfigModel> models)
    {
        var service = new RecessConfigService();
        return service.SaveRecessConfigs(models);
    }

    [WebMethod]
    public static ServiceResponse<bool> DeleteRecessConfig(string batchCode, string className, string division)
    {
        var service = new RecessConfigService();
        return service.DeleteRecessConfig(batchCode, className, division);
    }
}