using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class class_TT_TeacherPendingRequests : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Bind data if needed on page load, or do it via AJAX
        }
    }

    [WebMethod(EnableSession = true)]
    public static object GetPendingRequests(int teacherId)
    {
        try
        {
            var service = new TeacherReplacementService();
            // In a real scenario, teacherId would come from Session.
            // For now, we will fetch the dashboard data which contains pending requests.
            var response = service.GetTeacherDashboardData(teacherId);
            
            if (response.Success)
            {
                return new { Success = true, Data = response.Data.ActiveReplacementRequests };
            }
            return new { Success = false, Message = response.Message };
        }
        catch (Exception ex)
        {
            return new { Success = false, Message = ex.Message };
        }
    }

    [WebMethod(EnableSession = true)]
    public static object UpdateRequestStatus(int requestId, int teacherId, string status, string rejectReason, string rejectRemarks)
    {
        try
        {
            var service = new TeacherReplacementService();
            var response = service.UpdateReplacementRequestStatus(requestId, teacherId, status, rejectReason, rejectRemarks);
            
            return new { Success = response.Success, Message = response.Message };
        }
        catch (Exception ex)
        {
            return new { Success = false, Message = ex.Message };
        }
    }
}
