using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class class_TT_ReplacementApproval : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadRequests();
        }
    }

    private void LoadRequests()
    {
        try
        {
            var service = new TeacherReplacementService();
            var response = service.GetAllReplacementRequests();

            if (response.Success && response.Data != null)
            {
                rptAdminRequests.DataSource = response.Data;
                rptAdminRequests.DataBind();
            }
        }
        catch (Exception)
        {
           
        }
    }

  
    public string GetStatusClass(string status)
    {
        if (string.IsNullOrEmpty(status)) return "badge-pending";
        
        switch (status.ToUpper())
        {
            case "PENDING": return "badge-pending";
            case "ACCEPTED": return "badge-accepted";
            case "APPROVED": return "badge-approved";
            case "REJECTED":
            case "CANCELED": return "badge-rejected";
            default: return "badge-pending";
        }
    }


    [WebMethod]
    public static ServiceResponse<bool> AuthorizeRequest(int requestId, string status, string reason = "")
    {
        try
        {
            
            var service = new TeacherReplacementService();
            
            
            var response = service.UpdateReplacementRequestStatus(requestId, 0, status, reason);
            
            if (response.Success && status == "Approved")
            {
                
                OperationClass op = new OperationClass();
                string selectSql = "SELECT AbsentTeacherId, AcceptedTeacherId, OriginalClass, OriginalDivision FROM tblTeacherReplacementRequest WHERE Id=" + requestId;
                var dt = op.GetTable4Command(selectSql);
                if (dt != null && dt.Rows.Count > 0)
                {
                    int subId = Convert.ToInt32(dt.Rows[0]["AcceptedTeacherId"] == DBNull.Value ? 0 : dt.Rows[0]["AcceptedTeacherId"]);
                    int absId = Convert.ToInt32(dt.Rows[0]["AbsentTeacherId"]);
                    
                    if (subId > 0)
                    {
                        service.SendNotification(subId, "Substitution Finalized", "Admin has formally approved your substitute assignment. Standard rosters are temporarily synced.", "Success");
                    }
                    service.SendNotification(absId, "Absence Sync Success", "Your emergency absence replacement has been formally synchronized and covered.", "Info");
                }
            }

            return response;
        }
        catch (Exception ex)
        {
            return ServiceResponse<bool>.Error(ex.Message);
        }
    }
}
