using System;
using System.Collections.Generic;
using System.Web.Services;

public partial class class_TT_ClassTTTeacherRule : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e) { }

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
}
