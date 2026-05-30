using System;
using System.Web.UI;

public partial class class_TT_ProcessReminders : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Clear();
        Response.ContentType = "application/json";
        try
        {
            var service = new TeacherReplacementService();
            
            var assignResult = service.ProcessPeriodByPeriodReplacements();

            var result = service.ProcessUpcomingLectureReminders();
            
            if (result.Success || assignResult.Success)
            {
                string msg = string.Format("Assignment: {0} | Reminders: {1}", 
                    assignResult.Success ? assignResult.Message : "Failed", 
                    result.Success ? result.Message : "Failed");
                Response.Write("{\"Status\":\"Success\",\"Message\":\"" + msg + "\"}");
            }
            else
            {
                Response.Write("{\"Status\":\"Error\",\"Message\":\"" + result.Message.Replace("\"", "'") + "\"}");
            }
        }
        catch (Exception ex)
        {
            Response.Write("{\"Status\":\"Exception\",\"Message\":\"" + ex.Message.Replace("\"", "'") + "\"}");
        }
        Response.End();
    }
}
