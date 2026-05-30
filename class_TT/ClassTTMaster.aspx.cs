using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;

public partial class class_TT_ClassTTMaster : System.Web.UI.Page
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
    public static ServiceResponse<string> SaveSubjectType(SubjectTypeNewModel model)
    {
        var service = new SubjectTypeNewService();
        return service.SaveSubjectType(model);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectTypeNewModel>> GetSubjectTypes()
    {
        var service = new SubjectTypeNewService();
        return service.GetAllSubjectTypes();
    }

    [WebMethod]
    public static ServiceResponse<bool> DeleteSubjectType(int id)
    {
        var service = new SubjectTypeNewService();
        return service.DeleteSubjectType(id);
    }

    [WebMethod]
    public static ServiceResponse<string> SaveSubjectMaster(SubjectMasterNewModel model)
    {
        var service = new SubjectMasterNewService();
        return service.SaveSubject(model);
    }

    [WebMethod]
    public static ServiceResponse<string> SaveMultipleSubjects(List<SubjectMasterNewModel> models)
    {
        var service = new SubjectMasterNewService();
        return service.SaveSubjects(models);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectMasterNewModel>> GetSubjects()
    {
        var service = new SubjectMasterNewService();
        return service.GetAllSubjects();
    }

    [WebMethod]
    public static ServiceResponse<bool> DeleteSubjectMaster(int id)
    {
        var service = new SubjectMasterNewService();
        return service.DeleteSubject(id);
    }

    [WebMethod]
    public static ServiceResponse<string> SaveTeacherAssignments(List<SubjectAssignTeacherModel> models)
    {
        var service = new SubjectAssignTeacherService();
        return service.SaveAssignments(models);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectAssignTeacherModel>> GetTeacherAssignments()
    {
        var service = new SubjectAssignTeacherService();
        return service.GetAllAssignments();
    }

    [WebMethod]
    public static ServiceResponse<bool> DeleteTeacherAssignment(int id)
    {
        var service = new SubjectAssignTeacherService();
        return service.DeleteAssignment(id);
    }

    [WebMethod]
    public static ServiceResponse<List<KeyValuePair<string, string>>> GetActiveTeachers()
    {
        var service = new SubjectAssignTeacherService();
        return service.GetActiveTeachers();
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
    public static ServiceResponse<string> SaveSubjectTeacherCounts(List<SubjectTeacherCountModel> models)
    {
        var service = new SubjectTeacherCountService();
        return service.SaveCounts(models);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectTeacherCountModel>> GetSubjectTeacherCounts()
    {
        var service = new SubjectTeacherCountService();
        return service.GetAllTeacherCounts();
    }

    [WebMethod]
    public static ServiceResponse<List<string>> GetDivisions(string batchCode, string className)
    {
        var svc = new DivisionAssignmentService();
        return svc.GetDivisions(batchCode, className);
    }

    [WebMethod]
    public static ServiceResponse<List<DivisionSubjectAssignmentModel>> GetDivisionSubjectAssignments()
    {
        var svc = new DivisionAssignmentService();
        return svc.GetDivisionSubjectAssignments();
    }

    [WebMethod]
    public static ServiceResponse<string> SaveDivisionSubjectAssignments(List<DivisionSubjectAssignmentModel> models)
    {
        var svc = new DivisionAssignmentService();
        return svc.SaveDivisionSubjectAssignments(models);
    }

    [WebMethod]
    public static ServiceResponse<string> DeleteDivisionSubjectAssignment(string batch, string className, string div)
    {
        var svc = new DivisionAssignmentService();
        return svc.DeleteDivisionSubjectAssignment(batch, className, div);
    }

    [WebMethod]
    public static ServiceResponse<List<ClassMasterComboModel>> GetClassMasterCombos()
    {
        var svc = new DivisionAssignmentService();
        return svc.GetClassMasterCombos();
    }

    [WebMethod]
    public static ServiceResponse<string> SaveAllDivisionSubjectAssignments(List<DivisionSubjectAssignmentModel> models)
    {
        var svc = new DivisionAssignmentService();
        return svc.SaveAllDivisionSubjectAssignments(models);
    }

    [WebMethod]
    public static ServiceResponse<List<DivisionTeacherAssignmentModel>> GetDivisionTeacherAssignments()
    {
        var svc = new DivisionAssignmentService();
        return svc.GetDivisionTeacherAssignments();
    }

    [WebMethod]
    public static ServiceResponse<string> SaveDivisionTeacherAssignments(List<DivisionTeacherAssignmentModel> models, string batch, string className, string div)
    {
        var svc = new DivisionAssignmentService();
        return svc.SaveDivisionTeacherAssignments(models, batch, className, div);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectMasterNewModel>> GetMappedSubjectsForClass(string batchCode, string className, string division)
    {
        var service = new SubjectPeriodService();
        return service.GetMappedSubjectsForClass(batchCode, className, division);
    }
}
