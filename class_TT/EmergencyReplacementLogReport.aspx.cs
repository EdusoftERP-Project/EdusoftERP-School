using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

public partial class class_TT_EmergencyReplacementLogReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    private static int GetAcademicYear()
    {
        if (HttpContext.Current.Session["Year"] == null)
        {
            var op = new OperationClass();
            op.AcadmicYear();
        }
        return Convert.ToInt32(HttpContext.Current.Session["Year"]);
    }

    [WebMethod]
    public static ServiceResponse<List<TeacherReplacementModel>> GetEmergencyReplacementLogs(string fromDateStr, string toDateStr, string statusFilter)
    {
        try
        {
            DateTime fromDate = DateTime.Now.Date;
            DateTime toDate = DateTime.Now.Date;
            
            if (!string.IsNullOrEmpty(fromDateStr))
                DateTime.TryParse(fromDateStr, out fromDate);
            if (!string.IsNullOrEmpty(toDateStr))
                DateTime.TryParse(toDateStr, out toDate);

            int year = GetAcademicYear();
            var op = new OperationClass();

            string statusCond = "";
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                statusCond = string.Format(" AND r.Status = '{0}'", statusFilter.Replace("'", "''"));
            }

            string q = string.Format(@"
                SELECT 
                    r.Id, r.AbsentTeacherId, r.SuggestedTeacherId, r.AcceptedTeacherId, r.OriginalClass, r.OriginalDivision, r.OriginalSubjectId, r.OriginalBatchCode, r.DayId,
                    r.PeriodNo, r.AbsentDate, r.Status, r.Comments,
                    r.AcademicYear, r.CreatedOn, tA.Teacher_Name as AbsentTeacher, tS.Teacher_Name as SuggestedTeacher, tAc.Teacher_Name as AcceptedTeacher, s.Subject_Name
                FROM tblTeacherReplacementRequest r
                INNER JOIN tblTeacherMaster tA ON r.AbsentTeacherId = tA.Teacher_Code
                LEFT JOIN tblTeacherMaster tS ON r.SuggestedTeacherId = tS.Teacher_Code
                LEFT JOIN tblTeacherMaster tAc ON r.AcceptedTeacherId = tAc.Teacher_Code
                INNER JOIN tblSubjectMasternew s ON r.OriginalSubjectId = s.subject_id
                WHERE r.AcademicYear = {0} 
                  AND CAST(r.AbsentDate AS DATE) >= '{1}' 
                  AND CAST(r.AbsentDate AS DATE) <= '{2}' {3}

                UNION ALL

                SELECT 
                    -l.LogId as Id, r.AbsentTeacherId, l.TeacherId as SuggestedTeacherId, NULL as AcceptedTeacherId, r.OriginalClass, r.OriginalDivision,
                    r.OriginalSubjectId, r.OriginalBatchCode, r.DayId, r.PeriodNo, r.AbsentDate, 'Rejected' as Status, l.Reason as Comments,
                    r.AcademicYear, l.RespondedOn as CreatedOn, tA.Teacher_Name as AbsentTeacher, tRej.Teacher_Name as SuggestedTeacher, NULL as AcceptedTeacher, s.Subject_Name
                FROM tblTeacherReplacementLog l
                INNER JOIN tblTeacherReplacementRequest r ON l.RequestId = r.Id
                INNER JOIN tblTeacherMaster tA ON r.AbsentTeacherId = tA.Teacher_Code
                INNER JOIN tblTeacherMaster tRej ON l.TeacherId = tRej.Teacher_Code
                INNER JOIN tblSubjectMasternew s ON r.OriginalSubjectId = s.subject_id
                WHERE l.Status = 'Rejected' AND r.AcademicYear = {0} 
                  AND CAST(r.AbsentDate AS DATE) >= '{1}' 
                  AND CAST(r.AbsentDate AS DATE) <= '{2}' {4}

                ORDER BY AbsentDate DESC, PeriodNo ASC, Id DESC", 
                year, 
                fromDate.ToString("yyyy-MM-dd"), 
                toDate.ToString("yyyy-MM-dd"), 
                statusCond,
                (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All" && statusFilter != "Rejected") ? " AND 1=0" : (statusFilter == "Rejected" ? "" : "") 
            );

            DataTable dt = op.GetTable4Command(q);
            var list = new List<TeacherReplacementModel>();

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    DateTime absDate = Convert.ToDateTime(row["AbsentDate"]);

                    list.Add(new TeacherReplacementModel
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        AbsentTeacherName = row["AbsentTeacher"].ToString(),
                        AbsentDate = absDate.ToString("dd MMM yyyy"),
                        PeriodNo = Convert.ToInt32(row["PeriodNo"]),
                        OriginalClass = row["OriginalClass"].ToString(),
                        OriginalDivision = row["OriginalDivision"].ToString(),
                        OriginalSubjectName = row["Subject_Name"].ToString(),
                        SuggestedTeacherName = row["SuggestedTeacher"] != DBNull.Value ? row["SuggestedTeacher"].ToString() : "Open Pool",
                        AcceptedTeacherName = row["AcceptedTeacher"] != DBNull.Value ? row["AcceptedTeacher"].ToString() : "--",
                        Status = row["Status"].ToString(),
                        Comments = row["Comments"] != DBNull.Value ? row["Comments"].ToString() : "",
                        PeriodTime = "Period " + row["PeriodNo"].ToString() // Fallback to simpler time rendering
                    });
                }
            }

            return ServiceResponse<List<TeacherReplacementModel>>.Ok(list);
        }
        catch (Exception ex)
        {
            return ServiceResponse<List<TeacherReplacementModel>>.Error(ex.Message);
        }
    }
}
