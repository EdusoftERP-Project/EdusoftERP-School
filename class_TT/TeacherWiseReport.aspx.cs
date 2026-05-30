using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

public partial class class_TT_TeacherWiseReport : System.Web.UI.Page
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
    public static ServiceResponse<List<TeacherItem>> GetTeachers()
    {
        try
        {
            var op = new OperationClass();
            // Use standard Teacher Master table consistently matching ClassTimetable schema
            string q = "SELECT DISTINCT Teacher_Code, Teacher_Name FROM tblTeacherMaster WHERE ISNULL(iscancel, 0) = 0 AND Teacher_Name IS NOT NULL AND LTRIM(RTRIM(Teacher_Name)) <> '' ORDER BY Teacher_Name ASC";
            DataTable dt = op.GetTable4Command(q);
            var list = new List<TeacherItem>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new TeacherItem
                    {
                        Id = Convert.ToInt32(dr["Teacher_Code"]),
                        Name = dr["Teacher_Name"].ToString()
                    });
                }
            }
            return ServiceResponse<List<TeacherItem>>.Ok(list);
        }
        catch (Exception ex)
        {
            return ServiceResponse<List<TeacherItem>>.Error(ex.Message);
        }
    }

    [WebMethod]
    public static ServiceResponse<List<string>> GetTeacherBatches(int teacherId)
    {
        try
        {
            var op = new OperationClass();
            int year = GetAcademicYear();
            string q = string.Format(@"
                SELECT DISTINCT BatchCode 
                FROM tblClassTimeTableMaster 
                WHERE Teacher_Id = {0} AND Status = 1 AND AcademicYear = {1}
                ORDER BY BatchCode", teacherId, year);
            DataTable dt = op.GetTable4Command(q);
            var list = new List<string>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(dr["BatchCode"].ToString());
                }
            }
            return ServiceResponse<List<string>>.Ok(list);
        }
        catch (Exception ex)
        {
            return ServiceResponse<List<string>>.Error(ex.Message);
        }
    }

    [WebMethod]
    public static ServiceResponse<List<string>> GetTeacherClasses(int teacherId, string batchCode)
    {
        try
        {
            var op = new OperationClass();
            int year = GetAcademicYear();
            string filter = string.IsNullOrEmpty(batchCode) ? "" : string.Format(" AND BatchCode = '{0}'", batchCode.Replace("'", "''"));
            string q = string.Format(@"
                SELECT DISTINCT Class_Name 
                FROM tblClassTimeTableMaster 
                WHERE Teacher_Id = {0} AND Status = 1 AND AcademicYear = {2} {1}
                ORDER BY Class_Name", teacherId, filter, year);
            DataTable dt = op.GetTable4Command(q);
            var list = new List<string>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(dr["Class_Name"].ToString());
                }
            }
            return ServiceResponse<List<string>>.Ok(list);
        }
        catch (Exception ex)
        {
            return ServiceResponse<List<string>>.Error(ex.Message);
        }
    }

    [WebMethod]
    public static ServiceResponse<List<string>> GetTeacherDivisions(int teacherId, string batchCode, string className)
    {
        try
        {
            var op = new OperationClass();
            int year = GetAcademicYear();
            string filter = "";
            if (!string.IsNullOrEmpty(batchCode)) filter += string.Format(" AND BatchCode = '{0}'", batchCode.Replace("'", "''"));
            if (!string.IsNullOrEmpty(className)) filter += string.Format(" AND Class_Name = '{0}'", className.Replace("'", "''"));

            string q = string.Format(@"
                SELECT DISTINCT Division 
                FROM tblClassTimeTableMaster 
                WHERE Teacher_Id = {0} AND Status = 1 AND AcademicYear = {2} {1}
                ORDER BY Division", teacherId, filter, year);
            DataTable dt = op.GetTable4Command(q);
            var list = new List<string>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(dr["Division"].ToString());
                }
            }
            return ServiceResponse<List<string>>.Ok(list);
        }
        catch (Exception ex)
        {
            return ServiceResponse<List<string>>.Error(ex.Message);
        }
    }

    [WebMethod]
    public static ServiceResponse<List<ClassTimeTableModel>> GetTeacherSchedule(int teacherId, string batchCode, string className, string division)
    {
        try
        {
            var op = new OperationClass();
            int year = GetAcademicYear();
            // Get distinct classes (Batch, Class, Div) taught by teacher matching filters
            string filter = "";
            if (!string.IsNullOrEmpty(batchCode)) filter += string.Format(" AND BatchCode = '{0}'", batchCode.Replace("'", "''"));
            if (!string.IsNullOrEmpty(className)) filter += string.Format(" AND Class_Name = '{0}'", className.Replace("'", "''"));
            if (!string.IsNullOrEmpty(division)) filter += string.Format(" AND Division = '{0}'", division.Replace("'", "''"));

            string qClasses = string.Format(@"
                SELECT DISTINCT BatchCode, Class_Name, Division 
                FROM tblClassTimeTableMaster 
                WHERE Teacher_Id = {0} AND Status = 1 AND AcademicYear = {2} {1}", teacherId, filter, year);

            DataTable dtClasses = op.GetTable4Command(qClasses);
            var consolidatedPlacements = new List<ClassTimeTableModel>();
            var ttService = new ClassTimeTableService();

            if (dtClasses != null)
            {
                foreach (DataRow r in dtClasses.Rows)
                {
                    string b = r["BatchCode"].ToString();
                    string c = r["Class_Name"].ToString();
                    string d = r["Division"].ToString();

                    // Leverage core layout hydrated engine!
                    var res = ttService.GetTimetableConfigPackage(b, c, d);
                    if (res != null && res.Success && res.Data != null && res.Data.ExistingPlacements != null)
                    {
                        var classPlacements = res.Data.ExistingPlacements
                            .Where(p => p.TeacherId == teacherId)
                            .ToList();
                        
                        consolidatedPlacements.AddRange(classPlacements);
                    }
                }
            }

            // Sort by Day then Period to provide natural chronological sequencing
            var sortedList = consolidatedPlacements
                .OrderBy(x => x.DayId)
                .ThenBy(x => x.PeriodNo)
                .ToList();

            return ServiceResponse<List<ClassTimeTableModel>>.Ok(sortedList);
        }
        catch (Exception ex)
        {
            return ServiceResponse<List<ClassTimeTableModel>>.Error(ex.Message);
        }
    }
}

public class TeacherItem
{
    public int Id { get; set; }
    public string Name { get; set; }
}

