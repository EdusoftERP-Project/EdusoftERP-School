using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;

public partial class class_TT_LocationWiseReport : System.Web.UI.Page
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
    public static ServiceResponse<List<LocationItem>> GetLocations()
    {
        try
        {
            var op = new OperationClass();
            string q = "SELECT DISTINCT Resource_Id, Resource_Name FROM tblresource_master WHERE Status=1 ORDER BY Resource_Name ASC";
            DataTable dt = op.GetTable4Command(q);
            var list = new List<LocationItem>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new LocationItem
                    {
                        Id = Convert.ToInt32(dr["Resource_Id"]),
                        Name = dr["Resource_Name"].ToString()
                    });
                }
            }
            return ServiceResponse<List<LocationItem>>.Ok(list);
        }
        catch (Exception ex)
        {
            return ServiceResponse<List<LocationItem>>.Error(ex.Message);
        }
    }

    [WebMethod]
    public static ServiceResponse<List<string>> GetLocationBatches(int resourceId)
    {
        try
        {
            var op = new OperationClass();
            int year = GetAcademicYear();
            string q = string.Format(@"
                SELECT DISTINCT BatchCode 
                FROM tblClassTimeTableMaster 
                WHERE Resource_Id = {0} AND Status = 1 AND AcademicYear = {1}
                ORDER BY BatchCode", resourceId, year);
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
    public static ServiceResponse<List<string>> GetLocationClasses(int resourceId, string batchCode)
    {
        try
        {
            var op = new OperationClass();
            int year = GetAcademicYear();
            string filter = string.IsNullOrEmpty(batchCode) ? "" : string.Format(" AND BatchCode = '{0}'", batchCode.Replace("'", "''"));
            string q = string.Format(@"
                SELECT DISTINCT Class_Name 
                FROM tblClassTimeTableMaster 
                WHERE Resource_Id = {0} AND Status = 1 AND AcademicYear = {2} {1}
                ORDER BY Class_Name", resourceId, filter, year);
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
    public static ServiceResponse<List<string>> GetLocationDivisions(int resourceId, string batchCode, string className)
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
                WHERE Resource_Id = {0} AND Status = 1 AND AcademicYear = {2} {1}
                ORDER BY Division", resourceId, filter, year);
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
    public static ServiceResponse<List<ClassTimeTableModel>> GetLocationSchedule(int resourceId, string batchCode, string className, string division)
    {
        try
        {
            var op = new OperationClass();
            int year = GetAcademicYear();
            string filter = "";
            if (!string.IsNullOrEmpty(batchCode)) filter += string.Format(" AND BatchCode = '{0}'", batchCode.Replace("'", "''"));
            if (!string.IsNullOrEmpty(className)) filter += string.Format(" AND Class_Name = '{0}'", className.Replace("'", "''"));
            if (!string.IsNullOrEmpty(division)) filter += string.Format(" AND Division = '{0}'", division.Replace("'", "''"));

            string qClasses = string.Format(@"
                SELECT DISTINCT BatchCode, Class_Name, Division 
                FROM tblClassTimeTableMaster 
                WHERE Resource_Id = {0} AND Status = 1 AND AcademicYear = {2} {1}", resourceId, filter, year);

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

                    var res = ttService.GetTimetableConfigPackage(b, c, d);
                    if (res != null && res.Success && res.Data != null && res.Data.ExistingPlacements != null)
                    {
                        var locPlacements = res.Data.ExistingPlacements
                            .Where(p => p.ResourceId == resourceId)
                            .ToList();
                        
                        consolidatedPlacements.AddRange(locPlacements);
                    }
                }
            }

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

public class LocationItem
{
    public int Id { get; set; }
    public string Name { get; set; }
}
