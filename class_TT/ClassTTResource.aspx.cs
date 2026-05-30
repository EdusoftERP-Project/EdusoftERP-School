using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class class_TT_ClassTTResource : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static ServiceResponse<List<ResourceMasterModel>> GetAllResources()
    {
        var svc = new ResourceMasterService();
        return svc.GetAllResources();
    }

    [WebMethod]
    public static ServiceResponse<string> SaveResource(ResourceMasterModel model)
    {
        var svc = new ResourceMasterService();
        return svc.SaveResource(model);
    }

    [WebMethod]
    public static ServiceResponse<string> DeleteResource(int id)
    {
        var svc = new ResourceMasterService();
        return svc.DeleteResource(id);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectResourceMappingModel>> GetSubjectResourceMappings()
    {
        var svc = new ResourceMasterService();
        return svc.GetSubjectResourceMappings();
    }

    [WebMethod]
    public static ServiceResponse<string> SaveSubjectResourceMapping(SubjectResourceMappingModel model)
    {
        var svc = new ResourceMasterService();
        return svc.SaveSubjectResourceMapping(model);
    }

    [WebMethod]
    public static ServiceResponse<string> DeleteSubjectResourceMapping(int id)
    {
        var svc = new ResourceMasterService();
        return svc.DeleteSubjectResourceMapping(id);
    }

    [WebMethod]
    public static ServiceResponse<List<SubjectMasterNewModel>> GetAllSubjects()
    {
        var svc = new ResourceMasterService();
        return svc.GetAllSubjects();
    }

    [WebMethod]
    public static ServiceResponse<List<TeacherAvailabilityRuleModel>> GetTeacherAvailability()
    {
        var svc = new TeacherAvailabilityService();
        return svc.GetAllTeacherAvailability();
    }

    [WebMethod]
    public static ServiceResponse<string> SaveTeacherAvailability(List<TeacherAvailabilityRuleModel> model)
    {
        var svc = new TeacherAvailabilityService();
        return svc.SaveAvailability(model);
    }

    [WebMethod]
    public static ServiceResponse<List<TeacherConstraintRuleModel>> GetTeacherConstraints()
    {
        var svc = new TeacherConstraintService();
        return svc.GetAllTeacherConstraints();
    }

    [WebMethod]
    public static ServiceResponse<string> SaveTeacherConstraints(TeacherConstraintRuleModel model)
    {
        var svc = new TeacherConstraintService();
        return svc.SaveTeacherConstraint(model);
    }

    [WebMethod]
    public static ServiceResponse<string> DeleteTeacherConstraint(int id)
    {
        var svc = new TeacherConstraintService();
        return svc.DeleteConstraint(id);
    }
}