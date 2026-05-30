using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Linq;

public abstract class BaseTTService
{
    protected OperationClass op;
    protected BaseTTService() { op = new OperationClass(); }

    protected int GetAcademicYear()
    {
        if (HttpContext.Current.Session["Year"] == null) op.AcadmicYear();
        return Convert.ToInt32(HttpContext.Current.Session["Year"]);
    }

    protected int GetUserID()
    {
        return HttpContext.Current.Session["UserID"] != null ? Convert.ToInt32(HttpContext.Current.Session["UserID"]) : 0;
    }

    protected string FormatString(string val)
    {
        return string.IsNullOrEmpty(val) ? "" : val.Trim().Replace("'", "''");
    }

    protected int ParseIntSafe(object val, int fallback = 0)
    {
        if (val == null || val == DBNull.Value) return fallback;
        int res;
        if (int.TryParse(val.ToString().Trim(), out res)) return res;
        return fallback;
    }
}

public class SubjectTypeNewService : BaseTTService
{
    public ServiceResponse<string> SaveSubjectType(SubjectTypeNewModel model)
    {
        try
        {
            if (model.ID == 0)
            {
                string check = string.Format("SELECT COUNT(*) FROM tblsubject_type WHERE LOWER(subject_type_name) = LOWER('{0}')", FormatString(model.TypeName));
                if (Convert.ToInt32(op.ExecuteScalar4Command(check)) > 0) return ServiceResponse<string>.Error("Name already exists.");
                
                string sql = string.Format("INSERT INTO tblsubject_type (subject_type_name, description, status, created_at) VALUES ('{0}', '{1}', {2}, GETDATE()); SELECT SCOPE_IDENTITY();", 
                    FormatString(model.TypeName), FormatString(model.Description), model.IsActive ? 1 : 0);
                return ServiceResponse<string>.Ok(op.ExecuteScalar4Command(sql), "Saved successfully!");
            }
            else
            {
                string sql = string.Format("UPDATE tblsubject_type SET subject_type_name='{0}', description='{1}', status={2} WHERE subject_type_id={3}", 
                    FormatString(model.TypeName), FormatString(model.Description), model.IsActive ? 1 : 0, model.ID);
                op.ExecuteScalar4Command(sql);
                return ServiceResponse<string>.Ok(model.ID.ToString(), "Updated successfully!");
            }
        }
        catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectTypeNewModel>> GetAllSubjectTypes()
    {
        try
        {
            DataTable dt = op.GetTable4Command("SELECT * FROM tblsubject_type ORDER BY subject_type_id DESC");
            var list = new List<SubjectTypeNewModel>();
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SubjectTypeNewModel {
                        ID = Convert.ToInt32(r["subject_type_id"]), TypeName = Convert.ToString(r["subject_type_name"]),
                        Description = Convert.ToString(r["description"]), IsActive = Convert.ToBoolean(r["status"]), CreatedOn = Convert.ToDateTime(r["created_at"])
                    });
                }
            }
            return ServiceResponse<List<SubjectTypeNewModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectTypeNewModel>>.Error(ex.Message); }
    }

    public ServiceResponse<bool> DeleteSubjectType(int id)
    {
        try { op.ExecuteScalar4Command(string.Format("DELETE FROM tblsubject_type WHERE subject_type_id={0}", id)); return ServiceResponse<bool>.Ok(true, "Deleted."); }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }
}

public class SubjectMasterNewService : BaseTTService
{
    public SubjectMasterNewService() : base()
    {
        try
        {
            // Auto-migrate DB: Check and dynamically inject column if absent
            string migrationSql = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[tblSubjectMasternew]') AND name = 'subject_short_name') " +
                                 "BEGIN ALTER TABLE [tblSubjectMasternew] ADD [subject_short_name] NVARCHAR(50) NULL; END";
            op.ExecuteScalar4Command(migrationSql);
        }
        catch { }
    }

    public ServiceResponse<string> SaveSubject(SubjectMasterNewModel model)
    {
        try
        {
            int userId = GetUserID();
            string shortName = string.IsNullOrEmpty(model.SubjectShortName) ? "" : FormatString(model.SubjectShortName);

            if (model.ID == 0)
            {
                string check = string.Format("SELECT COUNT(1) FROM tblSubjectMasternew WHERE LOWER(subject_name) = LOWER('{0}')", FormatString(model.SubjectName));
                if (Convert.ToInt32(op.ExecuteScalar4Command(check)) > 0) return ServiceResponse<string>.Error("Subject name already exists!");
                
                string sql = string.Format("INSERT INTO tblSubjectMasternew (subject_name, subject_short_name, subject_type_id, status, CreatedBy, CreatedOn) VALUES ('{0}', '{1}', {2}, {3}, {4}, GETDATE()); SELECT SCOPE_IDENTITY();", 
                    FormatString(model.SubjectName), shortName, model.SubjectTypeId, model.Status ? 1 : 0, userId);
                return ServiceResponse<string>.Ok(op.ExecuteScalar4Command(sql), "Subject saved successfully!");
            }
            else
            {
                string sql = string.Format("UPDATE tblSubjectMasternew SET subject_name='{0}', subject_short_name='{1}', subject_type_id={2}, status={3}, ModifiedBy={4}, ModifiedOn=GETDATE() WHERE subject_id={5}", 
                    FormatString(model.SubjectName), shortName, model.SubjectTypeId, model.Status ? 1 : 0, userId, model.ID);
                op.ExecuteScalar4Command(sql);
                return ServiceResponse<string>.Ok(model.ID.ToString(), "Subject updated successfully!");
            }
        }
        catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveSubjects(List<SubjectMasterNewModel> models)
    {
        if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No data.");
        try
        {
            int userId = GetUserID(); int count = 0;
            foreach (var m in models)
            {
                if (Convert.ToInt32(op.ExecuteScalar4Command(string.Format("SELECT COUNT(1) FROM tblSubjectMasternew WHERE LOWER(subject_name)=LOWER('{0}')", FormatString(m.SubjectName)))) > 0) continue;
                string shortName = string.IsNullOrEmpty(m.SubjectShortName) ? "" : FormatString(m.SubjectShortName);
                op.ExecuteScalar4Command(string.Format("INSERT INTO tblSubjectMasternew (subject_name, subject_short_name, subject_type_id, status, CreatedBy, CreatedOn) VALUES ('{0}', '{1}', {2}, {3}, {4}, GETDATE())", 
                    FormatString(m.SubjectName), shortName, m.SubjectTypeId, m.Status ? 1 : 0, userId));
                count++;
            }
            return ServiceResponse<string>.Ok(count.ToString(), count + " subjects saved successfully!");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectMasterNewModel>> GetAllSubjects()
    {
        try
        {
            DataTable dt = op.GetTable4Command("SELECT sm.*, st.subject_type_name FROM tblSubjectMasternew sm INNER JOIN tblsubject_type st ON sm.subject_type_id = st.subject_type_id ORDER BY sm.subject_name ASC");
            var list = new List<SubjectMasterNewModel>();
            bool hasShortNameCol = dt.Columns.Contains("subject_short_name");
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new SubjectMasterNewModel {
                    ID = Convert.ToInt32(dr["subject_id"]), 
                    SubjectName = Convert.ToString(dr["subject_name"]),
                    SubjectShortName = hasShortNameCol ? Convert.ToString(dr["subject_short_name"]) : "",
                    SubjectTypeId = Convert.ToInt32(dr["subject_type_id"]), 
                    SubjectTypeName = Convert.ToString(dr["subject_type_name"]),
                    Status = Convert.ToBoolean(dr["status"]), 
                    CreatedOn = Convert.ToDateTime(dr["CreatedOn"]), 
                    CreatedBy = Convert.ToInt32(dr["CreatedBy"])
                });
            }
            return ServiceResponse<List<SubjectMasterNewModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectMasterNewModel>>.Error(ex.Message); }
    }

    public ServiceResponse<bool> DeleteSubject(int id)
    {
        try { op.ExecuteScalar4Command(string.Format("DELETE FROM tblSubjectMasternew WHERE subject_id = {0}", id)); return ServiceResponse<bool>.Ok(true, "Deleted successfully!"); }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }
}

public class SubjectAssignTeacherService : BaseTTService
{
    public ServiceResponse<string> SaveAssignments(List<SubjectAssignTeacherModel> models)
    {
        try
        {
            int userId = GetUserID();
            op.ExecuteScalar4Command("DELETE FROM tblSubjectAssignTeacherNew");
            
            int count = 0;
            if (models != null)
            {
                foreach (var m in models)
                {
                    if (m.TeacherID > 0 && m.SubjectID > 0)
                    {
                        op.ExecuteScalar4Command(string.Format("INSERT INTO tblSubjectAssignTeacherNew (subject_id, teacher_id, status, CreatedBy, CreatedOn) VALUES ({0}, {1}, 1, {2}, GETDATE())",
                            m.SubjectID, m.TeacherID, userId));
                        count++;
                    }
                }
            }
            return ServiceResponse<string>.Ok(count.ToString(), "Global staff allocation successfully committed.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectAssignTeacherModel>> GetAllAssignments()
    {
        try
        {
            // INNER JOIN with subject and teacher metadata to feed views cleanly
            string query = @"SELECT m.subject_teacher_mapping_id as ID, m.subject_id, m.teacher_id, 
                                    s.subject_name, t.Teacher_Name
                             FROM tblSubjectAssignTeacherNew m
                             INNER JOIN tblSubjectMasterNew s ON m.subject_id = s.subject_id
                             INNER JOIN tblTeacherMaster t ON m.teacher_id = t.Teacher_Code
                             WHERE s.status = 1";
            
            DataTable dt = op.GetTable4Command(query);
            var list = new List<SubjectAssignTeacherModel>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new SubjectAssignTeacherModel {
                    ID = Convert.ToInt32(dr["ID"]), 
                    SubjectID = Convert.ToInt32(dr["subject_id"]),
                    SubjectName = Convert.ToString(dr["subject_name"]),
                    TeacherID = Convert.ToInt32(dr["teacher_id"]), 
                    TeacherName = Convert.ToString(dr["Teacher_Name"])
                });
            }
            return ServiceResponse<List<SubjectAssignTeacherModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectAssignTeacherModel>>.Error(ex.Message); }
    }

    public ServiceResponse<bool> DeleteAssignment(int id)
    {
        try { op.ExecuteScalar4Command(string.Format("DELETE FROM tblSubjectAssignTeacherNew WHERE subject_teacher_mapping_id={0}", id)); return ServiceResponse<bool>.Ok(true, "Deleted."); }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }

    public ServiceResponse<List<KeyValuePair<string, string>>> GetActiveTeachers()
    {
        try
        {
            DataTable dt = op.GetTable4Command("SELECT DISTINCT Teacher_Code, Teacher_Name FROM tblTeacherMaster WHERE ISNULL(iscancel, 0) = 0 AND Teacher_Name IS NOT NULL AND LTRIM(RTRIM(Teacher_Name)) <> '' ORDER BY Teacher_Name ASC");
            var list = new List<KeyValuePair<string, string>>();
            foreach (DataRow dr in dt.Rows)
            {
                string code = Convert.ToString(dr["Teacher_Code"]);
                string name = Convert.ToString(dr["Teacher_Name"]).ToUpper().Trim();
                // Standard industry best practice: Append ID for perfect differentiation when names overlap.
                string displayName = string.Format("{0} (#{1})", name, code);
                list.Add(new KeyValuePair<string, string>(code, displayName));
            }
            return ServiceResponse<List<KeyValuePair<string, string>>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<KeyValuePair<string, string>>>.Error(ex.Message); }
    }
}

public class PeriodConfigService : BaseTTService
{
    public ServiceResponse<string> SavePeriodConfigs(List<PeriodConfigModel> models)
    {
        if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No data.");
        try
        {
            int acadYear = GetAcademicYear(); int userId = GetUserID(); int count = 0;
            foreach (var m in models)
            {
                op.ExecuteScalar4Command(string.Format("DELETE FROM tblWeekDayPeriodSetup WHERE AcademicYear={0} AND LOWER(BatchCode)=LOWER('{1}') AND LOWER(ClassName)=LOWER('{2}') AND LOWER(Division)=LOWER('{3}') AND DayNo={4}", acadYear, FormatString(m.BatchCode), FormatString(m.ClassName), FormatString(m.Division), m.DayNo));
                if (m.PeriodCount > 0) {
                    op.ExecuteScalar4Command(string.Format("INSERT INTO tblWeekDayPeriodSetup (BatchCode, ClassName, Division, DayNo, DayName, PeriodCount, SchoolStartTime, AcademicYear, CreatedBy, CreatedOn) VALUES ('{0}','{1}','{2}',{3},'{4}',{5},'{6}',{7},{8},GETDATE())",
                        FormatString(m.BatchCode), FormatString(m.ClassName), FormatString(m.Division), m.DayNo, FormatString(m.DayName), m.PeriodCount, FormatString(m.SchoolStartTime), acadYear, userId));
                    count++;
                }
            }
            return ServiceResponse<string>.Ok(count.ToString(), "Saved.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<PeriodConfigModel>> GetAllPeriodConfigs()
    {
        try
        {
            int acadYear = GetAcademicYear();
            DataTable dt = op.GetTable4Command(string.Format("SELECT ID, BatchCode, ClassName, Division, DayNo, DayName, PeriodCount, CAST(SchoolStartTime AS VARCHAR(5)) AS SchoolStartTime, AcademicYear, CreatedOn, CreatedBy FROM tblWeekDayPeriodSetup WHERE AcademicYear={0} ORDER BY ID DESC", acadYear));
            var list = new List<PeriodConfigModel>();
            foreach (DataRow dr in dt.Rows) list.Add(new PeriodConfigModel { ID = Convert.ToInt32(dr["ID"]), BatchCode = Convert.ToString(dr["BatchCode"]), ClassName = Convert.ToString(dr["ClassName"]), Division = Convert.ToString(dr["Division"]), DayNo = Convert.ToInt32(dr["DayNo"]), DayName = Convert.ToString(dr["DayName"]), PeriodCount = Convert.ToInt32(dr["PeriodCount"]), SchoolStartTime = Convert.ToString(dr["SchoolStartTime"]), AcademicYear = Convert.ToInt32(dr["AcademicYear"]), CreatedOn = Convert.ToDateTime(dr["CreatedOn"]), CreatedBy = Convert.ToInt32(dr["CreatedBy"]) });
            return ServiceResponse<List<PeriodConfigModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<PeriodConfigModel>>.Error(ex.Message); }
    }

    public ServiceResponse<bool> DeletePeriodConfig(string batchCode, string className, string division)
    {
        try { op.ExecuteScalar4Command(string.Format("DELETE FROM tblWeekDayPeriodSetup WHERE AcademicYear={0} AND LOWER(BatchCode)=LOWER('{1}') AND LOWER(ClassName)=LOWER('{2}') AND LOWER(Division)=LOWER('{3}')", GetAcademicYear(), FormatString(batchCode), FormatString(className), FormatString(division))); return ServiceResponse<bool>.Ok(true, "Deleted."); }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }
}

public class SubjectPeriodService : BaseTTService
{
    public ServiceResponse<string> SaveSubjectPeriods(List<SubjectPeriodModel> models)
    {
        if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No data.");
        try
        {
            int acadYear = GetAcademicYear(); int userId = GetUserID(); int count = 0;
            foreach (var m in models) {
                op.ExecuteScalar4Command(string.Format("DELETE FROM tblSubjectPeriod WHERE AcademicYear={0} AND LOWER(BatchCode)=LOWER('{1}') AND LOWER(ClassName)=LOWER('{2}') AND LOWER(Division)=LOWER('{3}') AND SubjectID={4}", acadYear, FormatString(m.BatchCode), FormatString(m.ClassName), FormatString(m.Division), m.SubjectID));
                op.ExecuteScalar4Command(string.Format("INSERT INTO tblSubjectPeriod (BatchCode, ClassName, Division, SubjectID, PeriodDuration, AcademicYear, CreatedBy, CreatedOn) VALUES ('{0}','{1}','{2}',{3},{4},{5},{6},GETDATE())", FormatString(m.BatchCode), FormatString(m.ClassName), FormatString(m.Division), m.SubjectID, m.PeriodDuration, acadYear, userId));
                count++;
            }
            return ServiceResponse<string>.Ok(count.ToString(), "Saved.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectPeriodModel>> GetAllSubjectPeriods()
    {
        try
        {
            int acadYear = GetAcademicYear();
            DataTable dt = op.GetTable4Command(string.Format("SELECT p.ID, p.BatchCode, p.ClassName, p.Division, p.SubjectID, s.subject_name AS SubjectName, p.PeriodDuration, p.AcademicYear, p.CreatedOn, p.CreatedBy FROM tblSubjectPeriod p LEFT JOIN tblSubjectMasternew s ON p.SubjectID = s.subject_id WHERE p.AcademicYear={0} ORDER BY p.ID DESC", acadYear));
            var list = new List<SubjectPeriodModel>();
            foreach (DataRow dr in dt.Rows) list.Add(new SubjectPeriodModel { ID = Convert.ToInt32(dr["ID"]), BatchCode = Convert.ToString(dr["BatchCode"]), ClassName = Convert.ToString(dr["ClassName"]), Division = Convert.ToString(dr["Division"]), SubjectID = Convert.ToInt32(dr["SubjectID"]), SubjectName = dr["SubjectName"] == DBNull.Value ? "Unknown Subject" : Convert.ToString(dr["SubjectName"]), PeriodDuration = Convert.ToInt32(dr["PeriodDuration"]), AcademicYear = Convert.ToInt32(dr["AcademicYear"]), CreatedOn = Convert.ToDateTime(dr["CreatedOn"]), CreatedBy = Convert.ToInt32(dr["CreatedBy"]) });
            return ServiceResponse<List<SubjectPeriodModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectPeriodModel>>.Error(ex.Message); }
    }

    public ServiceResponse<bool> DeleteSubjectPeriod(string batchCode, string className, string division)
    {
        try { op.ExecuteScalar4Command(string.Format("DELETE FROM tblSubjectPeriod WHERE AcademicYear={0} AND LOWER(BatchCode)=LOWER('{1}') AND LOWER(ClassName)=LOWER('{2}') AND LOWER(Division)=LOWER('{3}')", GetAcademicYear(), FormatString(batchCode), FormatString(className), FormatString(division))); return ServiceResponse<bool>.Ok(true, "Deleted."); }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectMasterNewModel>> GetMappedSubjectsForClass(string batchCode, string className, string division)
    {
        try
        {
            int year = GetAcademicYear();
            string sql = string.Format(@"
                SELECT DISTINCT s.subject_id, s.subject_name 
                FROM tblDivision_Subject_Assignment a
                INNER JOIN tblSubjectMasterNew s ON a.subject_id = s.subject_id
                WHERE a.acadmic_year = {0} 
                AND LOWER(a.BatchCode) = LOWER('{1}') 
                AND LOWER(a.ClassName) = LOWER('{2}')
                AND LOWER(a.Division) = LOWER('{3}')
                AND a.status = 1 
                ORDER BY s.subject_name ASC", year, FormatString(batchCode), FormatString(className), FormatString(division));

            DataTable dt = op.GetTable4Command(sql);
            var list = new List<SubjectMasterNewModel>();
            foreach(DataRow r in dt.Rows)
            {
                list.Add(new SubjectMasterNewModel {
                    ID = Convert.ToInt32(r["subject_id"]),
                    SubjectName = Convert.ToString(r["subject_name"])
                });
            }
            return ServiceResponse<List<SubjectMasterNewModel>>.Ok(list);
        }
        catch(Exception ex) { return ServiceResponse<List<SubjectMasterNewModel>>.Error(ex.Message); }
    }
}

public class SubjectTeacherCountService : BaseTTService
{
    public ServiceResponse<string> SaveCounts(List<SubjectTeacherCountModel> models)
    {
        if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No data to save.");
        try
        {
            int userId = GetUserID();
            foreach (var m in models)
            {
                string checkSql = string.Format("SELECT COUNT(1) FROM subject_teacher_count WHERE subject_id = {0}", m.SubjectID);
                int exists = Convert.ToInt32(op.ExecuteScalar4Command(checkSql));
                if (exists > 0)
                {
                    string upd = string.Format("UPDATE subject_teacher_count SET teacher_count={0}, ModifiedBy={1}, ModifiedOn=GETDATE() WHERE subject_id={2}", m.TeacherCount, userId, m.SubjectID);
                    op.ExecuteScalar4Command(upd);
                }
                else
                {
                    string ins = string.Format("INSERT INTO subject_teacher_count (subject_id, teacher_count, status, CreatedBy, CreatedOn) VALUES ({0}, {1}, 1, {2}, GETDATE())", m.SubjectID, m.TeacherCount, userId);
                    op.ExecuteScalar4Command(ins);
                }
            }
            return ServiceResponse<string>.Ok("ok", "Teacher counts updated successfully.");
        }
        catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectTeacherCountModel>> GetAllTeacherCounts()
    {
        try
        {
            string query = @"SELECT s.subject_id, s.subject_name, ISNULL(c.id, 0) as count_id, ISNULL(c.teacher_count, 1) as teacher_count
                             FROM tblSubjectMasternew s
                             LEFT JOIN subject_teacher_count c ON s.subject_id = c.subject_id
                             ORDER BY s.subject_name ASC";
            DataTable dt = op.GetTable4Command(query);
            var list = new List<SubjectTeacherCountModel>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new SubjectTeacherCountModel {
                    ID = Convert.ToInt32(r["count_id"]),
                    SubjectID = Convert.ToInt32(r["subject_id"]),
                    SubjectName = Convert.ToString(r["subject_name"]),
                    TeacherCount = Convert.ToInt32(r["teacher_count"])
                });
            }
            return ServiceResponse<List<SubjectTeacherCountModel>>.Ok(list);
        }
        catch (Exception ex) { return ServiceResponse<List<SubjectTeacherCountModel>>.Error(ex.Message); }
    }
   
}

public class DivisionAssignmentService : BaseTTService
{
    public ServiceResponse<List<ClassMasterComboModel>> GetClassMasterCombos()
    {
        try
        {
            int year = GetAcademicYear();
            // EXACT query specified by USER but using dynamic Session Year
            string query = string.Format("SELECT BatchCode, Class_Name, Division FROM tblclassmaster WHERE Acadmic_year={0} AND ISNULL(Division,'') <> '' GROUP BY BatchCode, Class_Name, Division, CLASS_ID ORDER BY CLASS_ID", year);
            DataTable dt = op.GetTable4Command(query);
            var list = new List<ClassMasterComboModel>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new ClassMasterComboModel {
                    BatchCode = Convert.ToString(dr["BatchCode"]),
                    ClassName = Convert.ToString(dr["Class_Name"]),
                    Division = Convert.ToString(dr["Division"])
                });
            }
            return ServiceResponse<List<ClassMasterComboModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<ClassMasterComboModel>>.Error(ex.Message); }
    }

    public ServiceResponse<List<string>> GetBatchCodes()
    {
        try
        {
            int year = GetAcademicYear();
            string q = string.Format("SELECT DISTINCT BatchCode FROM tblclassmaster WHERE Acadmic_year={0} AND ISNULL(BatchCode,'')<>'' ORDER BY BatchCode ASC", year);
            DataTable dt = op.GetTable4Command(q);
            var list = new List<string>();
            if (dt != null) foreach (DataRow r in dt.Rows) list.Add(r["BatchCode"].ToString());
            return ServiceResponse<List<string>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<string>>.Error(ex.Message); }
    }

    public ServiceResponse<List<string>> GetClassNames(string batchCode)
    {
        try
        {
            int year = GetAcademicYear();
            string q = string.Format("SELECT DISTINCT Class_Name FROM tblclassmaster WHERE Acadmic_year={0} AND BatchCode='{1}' AND ISNULL(Class_Name,'')<>'' ORDER BY Class_Name ASC", year, FormatString(batchCode));
            DataTable dt = op.GetTable4Command(q);
            var list = new List<string>();
            if (dt != null) foreach (DataRow r in dt.Rows) list.Add(r["Class_Name"].ToString());
            return ServiceResponse<List<string>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<string>>.Error(ex.Message); }
    }

    public ServiceResponse<List<string>> GetDivisions(string batchCode, string className)
    {
        try
        {
            string query = string.Format("SELECT DISTINCT Division FROM tblclassmaster WHERE BatchCode = '{0}' AND Class_Name = '{1}' AND ISNULL(Division,'') <> '' ORDER BY Division ASC", batchCode, className);
            DataTable dt = op.GetTable4Command(query);
            var list = new List<string>();
            foreach (DataRow dr in dt.Rows) list.Add(Convert.ToString(dr["Division"]));
            return ServiceResponse<List<string>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<string>>.Error(ex.Message); }
    }

    public ServiceResponse<List<DivisionSubjectAssignmentModel>> GetDivisionSubjectAssignments()
    {
        try
        {
            int year = GetAcademicYear();
            string query = string.Format(@"SELECT a.Id, a.BatchCode, a.ClassName, a.Division, a.subject_id, s.subject_name, a.acadmic_year
                             FROM tblDivision_Subject_Assignment a
                             INNER JOIN tblSubjectMasterNew s ON a.subject_id = s.subject_id
                             WHERE a.status = 1 AND a.acadmic_year = {0}", year);
            DataTable dt = op.GetTable4Command(query);
            var list = new List<DivisionSubjectAssignmentModel>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new DivisionSubjectAssignmentModel {
                    Id = Convert.ToInt32(r["Id"]),
                    BatchCode = Convert.ToString(r["BatchCode"]),
                    ClassName = Convert.ToString(r["ClassName"]),
                    Division = Convert.ToString(r["Division"]),
                    SubjectID = Convert.ToInt32(r["subject_id"]),
                    SubjectName = Convert.ToString(r["subject_name"]),
                    AcadmicYear = Convert.ToInt32(r["acadmic_year"])
                });
            }
            return ServiceResponse<List<DivisionSubjectAssignmentModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<DivisionSubjectAssignmentModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveDivisionSubjectAssignments(List<DivisionSubjectAssignmentModel> models)
    {
        try
        {
            if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No data provided.");

            int userId = GetUserID();
            int year = GetAcademicYear();
            string b = models[0].BatchCode;
            string c = models[0].ClassName;
            string d = models[0].Division;

            // Clean house for this specific hierarchical bucket first within current academic year
            string del = string.Format("DELETE FROM tblDivision_Subject_Assignment WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND acadmic_year={3}", b, c, d, year);
            op.ExecuteScalar4Command(del);

            int ins = 0;
            foreach(var m in models) {
                if (m.SubjectID <= 0) continue;
                string q = string.Format(@"INSERT INTO tblDivision_Subject_Assignment 
                           (BatchCode, ClassName, Division, subject_id, status, acadmic_year, CreatedBy, CreatedOn)
                           VALUES ('{0}', '{1}', '{2}', {3}, 1, {4}, {5}, GETDATE())",
                           m.BatchCode, m.ClassName, m.Division, m.SubjectID, year, userId);
                op.ExecuteScalar4Command(q);
                ins++;
            }

            return ServiceResponse<string>.Ok("Committed successful sync of " + ins + " mappings.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveAllDivisionSubjectAssignments(List<DivisionSubjectAssignmentModel> models)
    {
        try
        {
            int userId = GetUserID();
            int year = GetAcademicYear();

            // DANGEROUS BUT HIGH-INTEGRITY ACTION: Wipe entire year for complete atomic re-sync
            string del = string.Format("DELETE FROM tblDivision_Subject_Assignment WHERE acadmic_year={0}", year);
            op.ExecuteScalar4Command(del);

            int ins = 0;
            if (models != null && models.Count > 0)
            {
                foreach(var m in models) {
                    if (m.SubjectID <= 0) continue;
                    string q = string.Format(@"INSERT INTO tblDivision_Subject_Assignment 
                               (BatchCode, ClassName, Division, subject_id, status, acadmic_year, CreatedBy, CreatedOn)
                               VALUES ('{0}', '{1}', '{2}', {3}, 1, {4}, {5}, GETDATE())",
                               FormatString(m.BatchCode), FormatString(m.ClassName), FormatString(m.Division), m.SubjectID, year, userId);
                    op.ExecuteScalar4Command(q);
                    ins++;
                }
            }
            return ServiceResponse<string>.Ok("Atomic sync finished. " + ins + " mappings established across academic environment.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<string> DeleteDivisionSubjectAssignment(string batch, string className, string div)
    {
        try
        {
            int year = GetAcademicYear();
            string q = string.Format("DELETE FROM tblDivision_Subject_Assignment WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND acadmic_year={3}", batch, className, div, year);
            op.ExecuteScalar4Command(q);
            return ServiceResponse<string>.Ok("Assignments purged successfully.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<DivisionTeacherAssignmentModel>> GetDivisionTeacherAssignments()
    {
        try
        {
            int year = GetAcademicYear();
            string q = string.Format(@"
                SELECT a.*, s.subject_name as SubjectName, t.Teacher_Name as TeacherName
                FROM tblDivision_Teacher_Assignment a
                LEFT JOIN tblSubjectMasterNew s ON a.subject_id = s.subject_id
                LEFT JOIN tblTeacherMaster t ON a.teacher_id = t.Teacher_Code
                WHERE a.acadmic_year = {0}", year);
            DataTable dt = op.GetTable4Command(q);
            var list = new List<DivisionTeacherAssignmentModel>();
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new DivisionTeacherAssignmentModel
                    {
                        ID = Convert.ToInt32(r["id"]),
                        BatchCode = Convert.ToString(r["BatchCode"]),
                        ClassName = Convert.ToString(r["ClassName"]),
                        Division = Convert.ToString(r["Division"]),
                        SubjectID = Convert.ToInt32(r["subject_id"]),
                        SubjectName = r["SubjectName"] != DBNull.Value ? r["SubjectName"].ToString() : "Unknown",
                        TeacherID = Convert.ToInt32(r["teacher_id"]),
                        TeacherName = r["TeacherName"] != DBNull.Value ? r["TeacherName"].ToString() : "Unspecified",
                        AcadmicYear = Convert.ToInt32(r["acadmic_year"])
                    });
                }
            }
            return ServiceResponse<List<DivisionTeacherAssignmentModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<DivisionTeacherAssignmentModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveDivisionTeacherAssignments(List<DivisionTeacherAssignmentModel> models, string batch, string className, string div)
    {
        try
        {
            int year = GetAcademicYear();
            int userId = GetUserID();
            string clean = string.Format("DELETE FROM tblDivision_Teacher_Assignment WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND acadmic_year={3}", 
                                       FormatString(batch), FormatString(className), FormatString(div), year);
            op.ExecuteScalar4Command(clean);

            int ins = 0;
            if (models != null)
            {
                foreach (var m in models)
                {
                    if (m.SubjectID <= 0 || m.TeacherID <= 0) continue;
                    string q = string.Format(@"INSERT INTO tblDivision_Teacher_Assignment 
                               (BatchCode, ClassName, Division, subject_id, teacher_id, acadmic_year, created_by, created_on)
                               VALUES ('{0}', '{1}', '{2}', {3}, {4}, {5}, {6}, GETDATE())",
                               FormatString(batch), FormatString(className), FormatString(div), m.SubjectID, m.TeacherID, year, userId);
                    op.ExecuteScalar4Command(q);
                    ins++;
                }
            }
            return ServiceResponse<string>.Ok("Successfully committed " + ins + " teacher assignments to this context.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectWeeklyLimitModel>> GetSubjectWeeklyLimits(string batch, string className, string div)
    {
        try
        {
            int year = GetAcademicYear();
            string q = string.Format(@"
                SELECT 
                    m.subject_id, 
                    s.subject_name,
                    w.max_lectures_per_week
                FROM tblDivision_Subject_Assignment m
                INNER JOIN tblSubjectMasterNew s ON m.subject_id = s.subject_id
                LEFT JOIN tblsubject_weekly_lecture_limit w ON m.subject_id = w.subject_id 
                    AND w.BatchCode = '{0}' AND w.ClassName = '{1}' AND w.Division = '{2}' AND w.AcademicYear = {3}
                WHERE m.BatchCode='{0}' AND m.ClassName='{1}' AND m.Division='{2}' AND m.acadmic_year={3} AND m.status = 1
                ORDER BY s.subject_name ASC", FormatString(batch), FormatString(className), FormatString(div), year);

            DataTable dt = op.GetTable4Command(q);
            var list = new List<SubjectWeeklyLimitModel>();
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SubjectWeeklyLimitModel
                    {
                        BatchCode = batch,
                        ClassName = className,
                        Division = div,
                        SubjectID = Convert.ToInt32(r["subject_id"]),
                        SubjectName = r["subject_name"].ToString(),
                        MaxLecturesPerWeek = r["max_lectures_per_week"] != DBNull.Value ? Convert.ToInt32(r["max_lectures_per_week"]) : 0,
                        AcademicYear = year
                    });
                }
            }
            return ServiceResponse<List<SubjectWeeklyLimitModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectWeeklyLimitModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveSubjectWeeklyLimits(List<SubjectWeeklyLimitModel> models)
    {
        try
        {
            if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No limits to save.");
            int year = GetAcademicYear();
            int userId = GetUserID();
            
            // Because they all share the same batch/class/division in a single transaction
            string batch = models[0].BatchCode;
            string className = models[0].ClassName;
            string div = models[0].Division;

            string clean = string.Format("DELETE FROM tblsubject_weekly_lecture_limit WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}", 
                                       FormatString(batch), FormatString(className), FormatString(div), year);
            op.ExecuteScalar4Command(clean);

            int ins = 0;
            foreach (var m in models)
            {
                if (m.SubjectID <= 0 || m.MaxLecturesPerWeek <= 0) continue;
                string q = string.Format(@"INSERT INTO tblsubject_weekly_lecture_limit 
                           (BatchCode, ClassName, Division, subject_id, max_lectures_per_week, AcademicYear, created_by, created_on)
                           VALUES ('{0}', '{1}', '{2}', {3}, {4}, {5}, {6}, GETDATE())",
                           FormatString(m.BatchCode), FormatString(m.ClassName), FormatString(m.Division), m.SubjectID, m.MaxLecturesPerWeek, year, userId);
                op.ExecuteScalar4Command(q);
                ins++;
            }
            return ServiceResponse<string>.Ok("Successfully saved " + ins + " subject lecture limits.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectDaywiseLectureRuleModel>> GetSubjectDaywiseRules(string batch, string className, string div)
    {
        try
        {
            int year = GetAcademicYear();
            string q = string.Format(@"
                SELECT 
                    m.subject_id, 
                    s.subject_name,
                    w.day_id,
                    w.lecture_count
                FROM tblDivision_Subject_Assignment m
                INNER JOIN tblSubjectMasterNew s ON m.subject_id = s.subject_id
                LEFT JOIN tblsubject_daywise_lecture_rule w ON m.subject_id = w.subject_id 
                    AND w.BatchCode = '{0}' AND w.ClassName = '{1}' AND w.Division = '{2}' AND w.AcademicYear = {3}
                WHERE m.BatchCode='{0}' AND m.ClassName='{1}' AND m.Division='{2}' AND m.acadmic_year={3} AND m.status = 1
                ORDER BY s.subject_name ASC, w.day_id ASC", FormatString(batch), FormatString(className), FormatString(div), year);

            DataTable dt = op.GetTable4Command(q);
            var list = new List<SubjectDaywiseLectureRuleModel>();
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SubjectDaywiseLectureRuleModel
                    {
                        BatchCode = batch,
                        ClassName = className,
                        Division = div,
                        SubjectID = Convert.ToInt32(r["subject_id"]),
                        SubjectName = r["subject_name"].ToString(),
                        DayID = r["day_id"] != DBNull.Value ? Convert.ToInt32(r["day_id"]) : 0,
                        LectureCount = r["lecture_count"] != DBNull.Value ? Convert.ToInt32(r["lecture_count"]) : 0,
                        AcademicYear = year
                    });
                }
            }
            return ServiceResponse<List<SubjectDaywiseLectureRuleModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectDaywiseLectureRuleModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveSubjectDaywiseRules(List<SubjectDaywiseLectureRuleModel> models)
    {
        try
        {
            if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No rules to save.");
            int year = GetAcademicYear();
            int userId = GetUserID();
            
            string batch = models[0].BatchCode;
            string className = models[0].ClassName;
            string div = models[0].Division;

            string clean = string.Format("DELETE FROM tblsubject_daywise_lecture_rule WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}", 
                                       FormatString(batch), FormatString(className), FormatString(div), year);
            op.ExecuteScalar4Command(clean);

            int ins = 0;
            foreach (var m in models)
            {
                if (m.SubjectID <= 0 || m.DayID <= 0 || m.LectureCount < 0) continue;
                string q = string.Format(@"INSERT INTO tblsubject_daywise_lecture_rule 
                           (BatchCode, ClassName, Division, subject_id, day_id, lecture_count, AcademicYear, CreatedBy, CreatedOn)
                           VALUES ('{0}', '{1}', '{2}', {3}, {4}, {5}, {6}, {7}, GETDATE())",
                           FormatString(m.BatchCode), FormatString(m.ClassName), FormatString(m.Division), m.SubjectID, m.DayID, m.LectureCount, year, userId);
                op.ExecuteScalar4Command(q);
                ins++;
            }

            // SMART SYNC: Automatically recalculate and update master tblsubject_weekly_lecture_limit based on these daily assignments
            // First, clear the old weekly records for the same context
            string cleanWeekly = string.Format("DELETE FROM tblsubject_weekly_lecture_limit WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}", 
                                       FormatString(batch), FormatString(className), FormatString(div), year);
            op.ExecuteScalar4Command(cleanWeekly);

            // Calculate aggregated sums grouped by subject
            var sums = models.GroupBy(x => x.SubjectID)
                             .Select(g => new { SubjectID = g.Key, Total = g.Sum(s => s.LectureCount) })
                             .ToList();

            foreach (var s in sums)
            {
                if (s.Total <= 0) continue;
                string insertWeekly = string.Format(@"INSERT INTO tblsubject_weekly_lecture_limit 
                           (BatchCode, ClassName, Division, subject_id, max_lectures_per_week, AcademicYear, created_by, created_on)
                           VALUES ('{0}', '{1}', '{2}', {3}, {4}, {5}, {6}, GETDATE())",
                           FormatString(batch), FormatString(className), FormatString(div), s.SubjectID, s.Total, year, userId);
                op.ExecuteScalar4Command(insertWeekly);
            }

            return ServiceResponse<string>.Ok("Successfully saved " + ins + " daywise rules, and automatically refreshed master weekly limits.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectContinuousLectureRuleModel>> GetSubjectContinuousRules(string batch, string className, string div)
    {
        try
        {
            int year = GetAcademicYear();
            // Find candidate subjects from Daywise table that have ANY day with lecture_count > 1
            string q = string.Format(@"
                SELECT 
                    subCandidates.subject_id,
                    sm.subject_name,
                    ISNULL(c.Continuous_Lecture_Count, 1) AS Continuous_Lecture_Count
                FROM (
                    SELECT subject_id 
                    FROM tblsubject_daywise_lecture_rule 
                    WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}
                    GROUP BY subject_id
                    HAVING MAX(lecture_count) > 1
                ) subCandidates
                INNER JOIN tblSubjectMasterNew sm ON subCandidates.subject_id = sm.subject_id
                LEFT JOIN tblsubject_continuous_lecture_rule c ON subCandidates.subject_id = c.Subject_Id
                    AND c.BatchCode = '{0}' AND c.Class_Name = '{1}' AND c.Division = '{2}' AND c.AcademicYear = {3}
                ORDER BY sm.subject_name ASC", FormatString(batch), FormatString(className), FormatString(div), year);

            DataTable dt = op.GetTable4Command(q);
            var list = new List<SubjectContinuousLectureRuleModel>();
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SubjectContinuousLectureRuleModel
                    {
                        BatchCode = batch,
                        ClassName = className,
                        Division = div,
                        SubjectId = Convert.ToInt32(r["subject_id"]),
                        SubjectName = r["subject_name"].ToString(),
                        ContinuousLectureCount = Convert.ToInt32(r["Continuous_Lecture_Count"]),
                        AcademicYear = year
                    });
                }
            }
            return ServiceResponse<List<SubjectContinuousLectureRuleModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectContinuousLectureRuleModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveSubjectContinuousRules(List<SubjectContinuousLectureRuleModel> models)
    {
        try
        {
            if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No rules to save.");
            int year = GetAcademicYear();
            int userId = GetUserID();
            string batch = models[0].BatchCode;
            string className = models[0].ClassName;
            string div = models[0].Division;

            string clean = string.Format("DELETE FROM tblsubject_continuous_lecture_rule WHERE BatchCode='{0}' AND Class_Name='{1}' AND Division='{2}' AND AcademicYear={3}", 
                                       FormatString(batch), FormatString(className), FormatString(div), year);
            op.ExecuteScalar4Command(clean);

            int ins = 0;
            foreach (var m in models)
            {
                if (m.SubjectId <= 0 || m.ContinuousLectureCount < 1) continue;
                string q = string.Format(@"INSERT INTO tblsubject_continuous_lecture_rule 
                           (BatchCode, Class_Name, Division, Subject_Id, Continuous_Lecture_Count, AcademicYear, CreatedBy, CreatedOn)
                           VALUES ('{0}', '{1}', '{2}', {3}, {4}, {5}, {6}, GETDATE())",
                           FormatString(m.BatchCode), FormatString(m.ClassName), FormatString(m.Division), m.SubjectId, m.ContinuousLectureCount, year, userId);
                op.ExecuteScalar4Command(q);
                ins++;
            }
            return ServiceResponse<string>.Ok("Successfully saved " + ins + " continuous lecture rules.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }
}

public class ResourceMasterService : BaseTTService
{
    public ServiceResponse<List<ResourceMasterModel>> GetAllResources()
    {
        try
        {
            string q = "SELECT Resource_Id, Resource_Name, Resource_Type, Capacity, Status FROM tblresource_master WHERE Status=1 ORDER BY Resource_Name ASC";
            DataTable dt = op.GetTable4Command(q);
            var list = new List<ResourceMasterModel>();
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ResourceMasterModel
                    {
                        ResourceId = Convert.ToInt32(r["Resource_Id"]),
                        ResourceName = r["Resource_Name"].ToString(),
                        ResourceType = r["Resource_Type"] != DBNull.Value ? r["Resource_Type"].ToString() : "",
                        Capacity = r["Capacity"] != DBNull.Value ? Convert.ToInt32(r["Capacity"]) : 0,
                        Status = Convert.ToBoolean(r["Status"])
                    });
                }
            }
            return ServiceResponse<List<ResourceMasterModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<ResourceMasterModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveResource(ResourceMasterModel m)
    {
        try
        {
            if (string.IsNullOrEmpty(m.ResourceName)) return ServiceResponse<string>.Error("Resource name required.");
            int userId = GetUserID();
            string q = "";
            if (m.ResourceId > 0)
            {
                q = string.Format("UPDATE tblresource_master SET Resource_Name='{0}', Resource_Type='{1}', Capacity={2}, ModifiedBy={3}, ModifiedOn=GETDATE() WHERE Resource_Id={4}",
                    FormatString(m.ResourceName), FormatString(m.ResourceType), m.Capacity, userId, m.ResourceId);
            }
            else
            {
                q = string.Format("INSERT INTO tblresource_master (Resource_Name, Resource_Type, Capacity, Status, CreatedBy, CreatedOn) VALUES ('{0}', '{1}', {2}, 1, {3}, GETDATE())",
                    FormatString(m.ResourceName), FormatString(m.ResourceType), m.Capacity, userId);
            }
            op.ExecuteScalar4Command(q);
            return ServiceResponse<string>.Ok(m.ResourceId > 0 ? "Successfully updated resource." : "Successfully created resource.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<string> DeleteResource(int id)
    {
        try
        {
            int userId = GetUserID();
            string q = string.Format("UPDATE tblresource_master SET Status=0, ModifiedBy={0}, ModifiedOn=GETDATE() WHERE Resource_Id={1}", userId, id);
            op.ExecuteScalar4Command(q);
            return ServiceResponse<string>.Ok("Resource successfully deleted.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectResourceMappingModel>> GetSubjectResourceMappings()
    {
        try
        {
            int year = GetAcademicYear();
            string q = string.Format(@"
                SELECT m.Id, m.Subject_Id, s.subject_name, m.Resource_Id, r.Resource_Name 
                FROM tblsubject_resource_mapping m
                INNER JOIN tblSubjectMasterNew s ON m.Subject_Id = s.subject_id
                INNER JOIN tblresource_master r ON m.Resource_Id = r.Resource_Id
                WHERE m.Status=1 AND m.AcademicYear={0}", year);

            DataTable dt = op.GetTable4Command(q);
            var list = new List<SubjectResourceMappingModel>();
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SubjectResourceMappingModel
                    {
                        Id = Convert.ToInt32(r["Id"]),
                        SubjectId = Convert.ToInt32(r["Subject_Id"]),
                        SubjectName = r["subject_name"].ToString(),
                        ResourceId = Convert.ToInt32(r["Resource_Id"]),
                        ResourceName = r["Resource_Name"].ToString(),
                        AcademicYear = year
                    });
                }
            }
            return ServiceResponse<List<SubjectResourceMappingModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectResourceMappingModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveSubjectResourceMapping(SubjectResourceMappingModel m)
    {
        try
        {
            int year = GetAcademicYear();
            int userId = GetUserID();
            string clean = string.Format("DELETE FROM tblsubject_resource_mapping WHERE Subject_Id={0} AND AcademicYear={1}", m.SubjectId, year);
            op.ExecuteScalar4Command(clean);

            string ins = string.Format("INSERT INTO tblsubject_resource_mapping (Subject_Id, Resource_Id, Status, AcademicYear, CreatedBy, CreatedOn) VALUES ({0}, {1}, 1, {2}, {3}, GETDATE())",
                m.SubjectId, m.ResourceId, year, userId);
            op.ExecuteScalar4Command(ins);
            return ServiceResponse<string>.Ok("Mapping saved successfully.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<string> DeleteSubjectResourceMapping(int id)
    {
        try
        {
            op.ExecuteScalar4Command("DELETE FROM tblsubject_resource_mapping WHERE Id=" + id);
            return ServiceResponse<string>.Ok("Mapping deleted.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<SubjectMasterNewModel>> GetAllSubjects()
    {
        try
        {
            string q = "SELECT subject_id, subject_name FROM tblSubjectMasterNew WHERE status=1 ORDER BY subject_name ASC";
            DataTable dt = op.GetTable4Command(q);
            var list = new List<SubjectMasterNewModel>();
            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SubjectMasterNewModel { ID = Convert.ToInt32(r["subject_id"]), SubjectName = r["subject_name"].ToString() });
                }
            }
            return ServiceResponse<List<SubjectMasterNewModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<SubjectMasterNewModel>>.Error(ex.Message); }
    }
}

public class TeacherAvailabilityService : BaseTTService
{
    public ServiceResponse<List<TeacherAvailabilityRuleModel>> GetAllTeacherAvailability()
    {
        try
        {
            // 1. Get Master Teachers list
            string qT = "SELECT DISTINCT Teacher_Code, Teacher_Name FROM tblTeacherMaster WHERE ISNULL(iscancel,0)=0 AND Teacher_Name IS NOT NULL AND LTRIM(RTRIM(Teacher_Name)) <> '' ORDER BY Teacher_Name ASC";
            DataTable dtT = op.GetTable4Command(qT);
            
            // 2. Get current saved rule states
            string qR = "SELECT Teacher_Id, Day_Id, Is_Available FROM tblteacher_availability_rule WHERE Status=1";
            DataTable dtR = op.GetTable4Command(qR);
            
            var rulesDict = new Dictionary<string, bool>();
            if (dtR != null)
            {
                foreach (DataRow r in dtR.Rows)
                {
                    string key = string.Format("{0}_{1}", r["Teacher_Id"], r["Day_Id"]);
                    rulesDict[key] = Convert.ToBoolean(r["Is_Available"]);
                }
            }

            var list = new List<TeacherAvailabilityRuleModel>();
            string[] dayNames = { "", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" }; // Start day 1

            if (dtT != null)
            {
                foreach (DataRow dr in dtT.Rows)
                {
                    int tid = Convert.ToInt32(dr["Teacher_Code"]);
                    string tname = dr["Teacher_Name"].ToString().Trim();
                    
                    // Generate 6 days (Mon-Sat) 1 to 6
                    for (int d = 1; d <= 6; d++)
                    {
                        string key = string.Format("{0}_{1}", tid, d);
                        bool isAvail = true; // Default assumption
                        if (rulesDict.ContainsKey(key)) isAvail = rulesDict[key];

                        list.Add(new TeacherAvailabilityRuleModel
                        {
                            TeacherId = tid,
                            TeacherName = tname,
                            DayId = d,
                            DayName = dayNames[d],
                            IsAvailable = isAvail
                        });
                    }
                }
            }
            return ServiceResponse<List<TeacherAvailabilityRuleModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<TeacherAvailabilityRuleModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveAvailability(List<TeacherAvailabilityRuleModel> list)
    {
        try
        {
            if (list == null || list.Count == 0) return ServiceResponse<string>.Error("No data passed.");
            int userId = GetUserID();

            // Group by Teacher so we can perform clean sweep per active payload
            var tGroups = list.GroupBy(x => x.TeacherId).ToList();

            foreach (var g in tGroups)
            {
                int tid = g.Key;
                // Clean existing
                op.ExecuteScalar4Command("DELETE FROM tblteacher_availability_rule WHERE Teacher_Id=" + tid);
                foreach (var r in g)
                {
                    string ins = string.Format("INSERT INTO tblteacher_availability_rule (Teacher_Id, Day_Id, Is_Available, Status, CreatedBy, CreatedOn) VALUES ({0}, {1}, {2}, 1, {3}, GETDATE())",
                        tid, r.DayId, r.IsAvailable ? 1 : 0, userId);
                    op.ExecuteScalar4Command(ins);
                }
            }
            return ServiceResponse<string>.Ok("Teacher Availability updated successfully.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }
}

public class TeacherConstraintService : BaseTTService
{
    public ServiceResponse<List<TeacherConstraintRuleModel>> GetAllTeacherConstraints()
    {
        try
        {
            string q = @"SELECT c.Id, c.Teacher_Id, t.Teacher_Name, c.Rule_Type, ISNULL(c.Rule_Value, 0) AS Rule_Value 
                         FROM tblteacher_constraint_rule c
                         INNER JOIN tblTeacherMaster t ON c.Teacher_Id = t.Teacher_Code
                         WHERE c.Status=1 ORDER BY c.Id DESC";
            DataTable dt = op.GetTable4Command(q);
            var list = new List<TeacherConstraintRuleModel>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new TeacherConstraintRuleModel
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        TeacherId = Convert.ToInt32(dr["Teacher_Id"]),
                        TeacherName = dr["Teacher_Name"].ToString(),
                        RuleType = dr["Rule_Type"].ToString(),
                        RuleValue = Convert.ToInt32(dr["Rule_Value"])
                    });
                }
            }
            return ServiceResponse<List<TeacherConstraintRuleModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<TeacherConstraintRuleModel>>.Error(ex.Message); }
    }

    public ServiceResponse<string> SaveTeacherConstraint(TeacherConstraintRuleModel m)
    {
        try
        {
            int userId = GetUserID();
            // Prevent duplicate of same rule type for same teacher, exclude current record if editing
            string check = string.Format("SELECT COUNT(1) FROM tblteacher_constraint_rule WHERE Teacher_Id={0} AND Rule_Type='{1}' AND Status=1 AND Id<>{2}", 
                m.TeacherId, FormatString(m.RuleType), m.Id);
            
            if (Convert.ToInt32(op.ExecuteScalar4Command(check)) > 0) 
                return ServiceResponse<string>.Error("Rule already exists for this teacher.");

            string q = "";
            if (m.Id > 0)
            {
                q = string.Format("UPDATE tblteacher_constraint_rule SET Teacher_Id={0}, Rule_Type='{1}', ModifiedBy={2}, ModifiedOn=GETDATE() WHERE Id={3}",
                    m.TeacherId, FormatString(m.RuleType), userId, m.Id);
            }
            else
            {
                q = string.Format("INSERT INTO tblteacher_constraint_rule (Teacher_Id, Rule_Type, Rule_Value, Status, CreatedBy, CreatedOn) VALUES ({0}, '{1}', 1, 1, {2}, GETDATE())", 
                    m.TeacherId, FormatString(m.RuleType), userId);
            }
            
            op.ExecuteScalar4Command(q);
            return ServiceResponse<string>.Ok(m.Id > 0 ? "Rule updated successfully." : "Rule created successfully.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<string> DeleteConstraint(int id)
    {
        try
        {
            op.ExecuteScalar4Command("DELETE FROM tblteacher_constraint_rule WHERE Id=" + id);
            return ServiceResponse<string>.Ok("Deleted successfully.");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }
}

public class ClassTimeTableService : BaseTTService
{
    public ServiceResponse<List<TimetableSummaryModel>> GetTimetableSummaries()
    {
        try
        {
            string q = @"SELECT BatchCode, Class_Name, Division, COUNT(Id) as TotalPeriods 
                         FROM tblClassTimeTableMaster 
                         WHERE Status=1 AND AcademicYear=" + GetAcademicYear() + 
                       " GROUP BY BatchCode, Class_Name, Division ORDER BY Class_Name, Division";
            DataTable dt = op.GetTable4Command(q);
            var list = new List<TimetableSummaryModel>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new TimetableSummaryModel
                    {
                        BatchCode = dr["BatchCode"].ToString(),
                        ClassName = dr["Class_Name"].ToString(),
                        Division = dr["Division"].ToString(),
                        TotalPeriods = ParseIntSafe(dr["TotalPeriods"])
                    });
                }
            }
            return ServiceResponse<List<TimetableSummaryModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<TimetableSummaryModel>>.Error(ex.Message); }
    }

    public ServiceResponse<List<ClassTimeTableModel>> GetClassTimetable(string batch, string cls, string div)
    {
        try
        {
            string q = string.Format(@"SELECT tt.*, s.Subject_Name, ISNULL(s.subject_short_name, '') as SubjectShortName, t.Teacher_Name, r.Resource_Name
                                       FROM tblClassTimeTableMaster tt
                                       LEFT JOIN tblSubjectMasternew s ON tt.Subject_Id = s.subject_id
                                       LEFT JOIN tblTeacherMaster t ON tt.Teacher_Id = t.Teacher_Code
                                       LEFT JOIN tblresource_master r ON tt.Resource_Id = r.Resource_Id
                                       WHERE tt.BatchCode='{0}' AND tt.Class_Name='{1}' AND tt.Division='{2}' 
                                       AND tt.Status=1 AND tt.AcademicYear={3}",
                                       FormatString(batch), FormatString(cls), FormatString(div), GetAcademicYear());
            DataTable dt = op.GetTable4Command(q);
            var list = new List<ClassTimeTableModel>();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(new ClassTimeTableModel
                    {
                        Id = ParseIntSafe(dr["Id"]),
                        BatchCode = dr["BatchCode"].ToString(),
                        ClassName = dr["Class_Name"].ToString(),
                        Division = dr["Division"].ToString(),
                        DayId = ParseIntSafe(dr["Day_Id"]),
                        PeriodNo = ParseIntSafe(dr["Period_No"]),
                        SubjectId = ParseIntSafe(dr["Subject_Id"]),
                        SubjectName = dr["Subject_Name"].ToString(),
                        SubjectShortName = dr.Table.Columns.Contains("SubjectShortName") ? dr["SubjectShortName"].ToString() : "",
                        TeacherId = ParseIntSafe(dr["Teacher_Id"]),
                        TeacherName = dr["Teacher_Name"].ToString(),
                        ResourceId = dr["Resource_Id"] != DBNull.Value ? ParseIntSafe(dr["Resource_Id"]) : (int?)null,
                        ResourceName = dr["Resource_Name"] != DBNull.Value ? dr["Resource_Name"].ToString() : ""
                    });
                }
            }
            return ServiceResponse<List<ClassTimeTableModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<ClassTimeTableModel>>.Error(ex.Message); }
    }

    public ServiceResponse<TimetableConfigPackage> GetTimetableConfigPackage(string batch, string cls, string div)
    {
        try
        {
            var pkg = new TimetableConfigPackage();
            string b = FormatString(batch); string c = FormatString(cls); string d = FormatString(div);
            int ay = GetAcademicYear();

       
            string qReq = string.Format(@"
                SELECT 
                    sa.subject_id, 
                    sm.subject_name, 
                    ISNULL(w.max_lectures_per_week, 0) AS TotalLectures,
                    ISNULL(ta.teacher_id, 0) AS TeacherId, 
                    ISNULL(tm.Teacher_Name, 'N/A') AS TeacherName
                FROM tblDivision_Subject_Assignment sa
                INNER JOIN tblSubjectMasterNew sm ON sa.subject_id = sm.subject_id
                LEFT JOIN tblsubject_weekly_lecture_limit w ON sa.subject_id = w.subject_id AND w.BatchCode = sa.BatchCode AND w.ClassName = sa.ClassName AND w.Division = sa.Division AND w.AcademicYear = sa.acadmic_year
                LEFT JOIN tblDivision_Teacher_Assignment ta ON sa.subject_id = ta.subject_id AND ta.BatchCode = sa.BatchCode AND ta.ClassName = sa.ClassName AND ta.Division = sa.Division AND ta.acadmic_year = sa.acadmic_year
                LEFT JOIN tblTeacherMaster tm ON ta.teacher_id = tm.Teacher_Code
                WHERE sa.BatchCode='{0}' AND sa.ClassName='{1}' AND sa.Division='{2}' AND sa.status=1 AND sa.acadmic_year={3}",
                b, c, d, ay);
            
            DataTable dtReq = op.GetTable4Command(qReq);
            pkg.Requirements = new List<SubjectRequirementModel>();
            if (dtReq != null) {
                foreach(DataRow r in dtReq.Rows) {
                    pkg.Requirements.Add(new SubjectRequirementModel {
                        SubjectId = ParseIntSafe(r["subject_id"]), 
                        SubjectName = r["subject_name"].ToString(),
                        TotalLecturesRequired = ParseIntSafe(r["TotalLectures"]),
                        TeacherId = ParseIntSafe(r["TeacherId"]), 
                        TeacherName = r["TeacherName"].ToString()
                    });
                }
            }

           
            string qDay = string.Format("SELECT * FROM tblsubject_daywise_lecture_rule WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}", b, c, d, ay);
            DataTable dtDay = op.GetTable4Command(qDay);
            pkg.DaywiseRules = new List<SubjectDaywiseLectureRuleModel>();
            if (dtDay != null) {
                foreach(DataRow r in dtDay.Rows) {
                    pkg.DaywiseRules.Add(new SubjectDaywiseLectureRuleModel { 
                        SubjectID = ParseIntSafe(r["subject_id"]), 
                        DayID = ParseIntSafe(r["day_id"]),
                        LectureCount = ParseIntSafe(r["lecture_count"]) 
                    });
                }
            }


            string qCont = string.Format("SELECT * FROM tblsubject_continuous_lecture_rule WHERE BatchCode='{0}' AND Class_Name='{1}' AND Division='{2}' AND AcademicYear={3}", b, c, d, ay);
            DataTable dtCont = op.GetTable4Command(qCont);
            pkg.ContinuousRules = new List<SubjectContinuousLectureRuleModel>();
            if(dtCont != null) {
                foreach(DataRow r in dtCont.Rows) {
                    pkg.ContinuousRules.Add(new SubjectContinuousLectureRuleModel {
                        SubjectId = ParseIntSafe(r["Subject_Id"]), 
                        ContinuousLectureCount = ParseIntSafe(r["Continuous_Lecture_Count"])
                    });
                }
            }

 
            var svcAvail = new TeacherAvailabilityService();
            pkg.TeacherAvailability = svcAvail.GetAllTeacherAvailability().Data ?? new List<TeacherAvailabilityRuleModel>();

            var svcConst = new TeacherConstraintService();
            pkg.TeacherConstraints = svcConst.GetAllTeacherConstraints().Data ?? new List<TeacherConstraintRuleModel>();

  
            var svcRes = new ResourceMasterService();
            pkg.ResourceMappings = svcRes.GetSubjectResourceMappings().Data ?? new List<SubjectResourceMappingModel>();

            pkg.ExistingPlacements = GetClassTimetable(batch, cls, div).Data ?? new List<ClassTimeTableModel>();
            
            var repSvc = new TeacherReplacementService();
            var allRep = repSvc.GetAllReplacementRequests().Data ?? new List<TeacherReplacementModel>();
            pkg.Replacements = allRep.Where(r => r.OriginalBatchCode == b && r.OriginalClass == c && r.OriginalDivision == d && (r.Status == "Accepted" || r.Status == "Approved" || r.Status == "Assigned" || r.Status == "Pending")).ToList();

            string qGlobal = string.Format(@"
                SELECT tt.BatchCode, tt.Class_Name, tt.Division, tt.Day_Id, tt.Period_No, tt.Teacher_Id, ISNULL(tm.Teacher_Name, '') as TeacherName 
                FROM tblClassTimeTableMaster tt
                LEFT JOIN tblTeacherMaster tm ON tt.Teacher_Id = tm.Teacher_Code
                WHERE tt.AcademicYear={0} AND tt.Status=1
                AND NOT (tt.BatchCode='{1}' AND tt.Class_Name='{2}' AND tt.Division='{3}')",
                ay, b, c, d);
            DataTable dtGlobal = op.GetTable4Command(qGlobal);
            pkg.GlobalPlacements = new List<ClassTimeTableModel>();
            if (dtGlobal != null) {
                foreach(DataRow r in dtGlobal.Rows) {
                    pkg.GlobalPlacements.Add(new ClassTimeTableModel {
                        BatchCode = r["BatchCode"].ToString(),
                        ClassName = r["Class_Name"].ToString(),
                        Division = r["Division"].ToString(),
                        DayId = ParseIntSafe(r["Day_Id"]),
                        PeriodNo = ParseIntSafe(r["Period_No"]),
                        TeacherId = ParseIntSafe(r["Teacher_Id"]),
                        TeacherName = r["TeacherName"].ToString()
                    });
                }
            }

      
            string qLay = string.Format("SELECT DayNo, DayName, PeriodCount, CAST(SchoolStartTime AS VARCHAR(5)) as SchoolStartTime FROM tblWeekDayPeriodSetup WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}", b, c, d, ay);
            DataTable dtLay = op.GetTable4Command(qLay);
            pkg.Layout = new List<PeriodConfigModel>();
            if (dtLay != null) {
                foreach(DataRow r in dtLay.Rows) {
                    pkg.Layout.Add(new PeriodConfigModel {
                        DayNo = ParseIntSafe(r["DayNo"]),
                        DayName = r["DayName"].ToString(),
                        PeriodCount = ParseIntSafe(r["PeriodCount"]),
                        SchoolStartTime = r["SchoolStartTime"].ToString()
                    });
                }
            }
            
            // Populate Recess Configuration details
            string qRec = string.Format("SELECT Day_Id as DayId, Period_No as PeriodNo, recess_minutes as RecessMinutes FROM tbl_recess_details WHERE BatchCode='{0}' AND Class_Name='{1}' AND Division='{2}' AND AcademicYear={3}", b, c, d, ay);
            DataTable dtRec = op.GetTable4Command(qRec);
            pkg.RecessConfigs = new List<RecessConfigModel>();
            if (dtRec != null) {
                foreach(DataRow r in dtRec.Rows) {
                    pkg.RecessConfigs.Add(new RecessConfigModel {
                        DayId = ParseIntSafe(r["DayId"]),
                        PeriodNo = ParseIntSafe(r["PeriodNo"]),
                        RecessMinutes = ParseIntSafe(r["RecessMinutes"]),
                        BatchCode = b,
                        ClassName = c,
                        Division = d
                    });
                }
            }

            // SMART HYDRATION: Pre-compute LectureTime for visual grid cards
            string qDur = string.Format("SELECT TOP 1 PeriodDuration FROM tblSubjectPeriod WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}", b, c, d, ay);
            object resDur = op.ExecuteScalar4Command(qDur);
            int durationMinutes = resDur != null && resDur != DBNull.Value ? ParseIntSafe(resDur, 40) : 40;
            if (durationMinutes <= 0) durationMinutes = 40;

            foreach (var item in pkg.ExistingPlacements)
            {
                var layout = pkg.Layout.FirstOrDefault(l => l.DayNo == item.DayId);
                string startTime = layout != null && !string.IsNullOrEmpty(layout.SchoolStartTime) ? layout.SchoolStartTime : "08:00";

                DateTime startDt;
                if (!DateTime.TryParse(DateTime.Now.ToString("yyyy-MM-dd ") + startTime, out startDt)) {
                    startDt = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd ") + "08:00");
                }

                int priorRecessMinutes = pkg.RecessConfigs
                    .Where(r => r.DayId == item.DayId && r.PeriodNo < item.PeriodNo)
                    .Sum(r => r.RecessMinutes);

                DateTime lectureStart = startDt.AddMinutes((item.PeriodNo - 1) * durationMinutes + priorRecessMinutes);
                DateTime lectureEnd = lectureStart.AddMinutes(durationMinutes);

                item.LectureTime = string.Format("{0} - {1}", lectureStart.ToString("hh:mm tt"), lectureEnd.ToString("hh:mm tt"));
            }

            foreach (var rec in pkg.RecessConfigs)
            {
                var layout = pkg.Layout.FirstOrDefault(l => l.DayNo == rec.DayId);
                string startTime = layout != null && !string.IsNullOrEmpty(layout.SchoolStartTime) ? layout.SchoolStartTime : "08:00";

                DateTime startDt;
                if (!DateTime.TryParse(DateTime.Now.ToString("yyyy-MM-dd ") + startTime, out startDt)) {
                    startDt = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd ") + "08:00");
                }

                int priorRecessMinutes = pkg.RecessConfigs
                    .Where(r => r.DayId == rec.DayId && r.PeriodNo < rec.PeriodNo)
                    .Sum(r => r.RecessMinutes);

                DateTime recessStart = startDt.AddMinutes(rec.PeriodNo * durationMinutes + priorRecessMinutes);
                DateTime recessEnd = recessStart.AddMinutes(rec.RecessMinutes);

                rec.RecessTime = string.Format("{0} - {1}", recessStart.ToString("hh:mm tt"), recessEnd.ToString("hh:mm tt"));
            }

            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Session != null && System.Web.HttpContext.Current.Session["Sname"] != null) {
                pkg.SchoolName = Convert.ToString(System.Web.HttpContext.Current.Session["Sname"]);
            } else {
                pkg.SchoolName = "Academic Institution";
            }

            return ServiceResponse<TimetableConfigPackage>.Ok(pkg);
        } catch (Exception ex) { return ServiceResponse<TimetableConfigPackage>.Error(ex.Message); }
    }

    public ServiceResponse<bool> DeleteTimetable(string batch, string cls, string div)
    {
        try
        {
            string clean = string.Format("DELETE FROM tblClassTimeTableMaster WHERE BatchCode='{0}' AND Class_Name='{1}' AND Division='{2}' AND AcademicYear={3}",
                                         FormatString(batch), FormatString(cls), FormatString(div), GetAcademicYear());
            op.ExecuteScalar4Command(clean);
            return ServiceResponse<bool>.Ok(true, "Timetable deleted successfully.");
        }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }

    public ServiceResponse<bool> InitializeDefaultPeriods(string batch, string cls, string div, int periodCount, string startTime)
    {
        try
        {
            int ay = GetAcademicYear(); int uid = GetUserID();
            string b = FormatString(batch); string c = FormatString(cls); string d = FormatString(div);
            string t = FormatString(startTime);
            
            // Purge any partial layout
            op.ExecuteScalar4Command(string.Format("DELETE FROM tblWeekDayPeriodSetup WHERE AcademicYear={0} AND LOWER(BatchCode)=LOWER('{1}') AND LOWER(ClassName)=LOWER('{2}') AND LOWER(Division)=LOWER('{3}')", ay, b, c, d));
            
            string[] days = { "", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
            for(int i = 1; i <= 6; i++)
            {
                string sql = string.Format("INSERT INTO tblWeekDayPeriodSetup (BatchCode, ClassName, Division, DayNo, DayName, PeriodCount, SchoolStartTime, AcademicYear, CreatedBy, CreatedOn) VALUES ('{0}','{1}','{2}',{3},'{4}',{5},'{6}',{7},{8},GETDATE())",
                    b, c, d, i, days[i], periodCount, t, ay, uid);
                op.ExecuteScalar4Command(sql);
            }
            return ServiceResponse<bool>.Ok(true, "Default layout initialized successfully for 6 weekdays.");
        } catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }
}

public class RecessConfigService : BaseTTService
{
    public ServiceResponse<string> SaveRecessConfigs(List<RecessConfigModel> models)
    {
        if (models == null || models.Count == 0) return ServiceResponse<string>.Error("No data.");
        try
        {
            int acadYear = GetAcademicYear(); int userId = GetUserID(); int count = 0;
            
            string batch = models[0].BatchCode;
            string className = models[0].ClassName;
            string div = models[0].Division;
            
            string del = string.Format("DELETE FROM tbl_recess_details WHERE AcademicYear={0} AND LOWER(BatchCode)=LOWER('{1}') AND LOWER(Class_Name)=LOWER('{2}') AND LOWER(Division)=LOWER('{3}')",
                                        acadYear, FormatString(batch), FormatString(className), FormatString(div));
            op.ExecuteScalar4Command(del);
            
            foreach (var m in models)
            {
                if (m.RecessMinutes > 0)
                {
                    string ins = string.Format(@"INSERT INTO tbl_recess_details 
                                (BatchCode, Class_Name, Division, Day_Id, Period_No, recess_minutes, AcademicYear, CreatedBy, CreatedOn)
                                VALUES ('{0}','{1}','{2}',{3},{4},{5},{6},{7},GETDATE())",
                                FormatString(batch), FormatString(className), FormatString(div), m.DayId, m.PeriodNo, m.RecessMinutes, acadYear, userId);
                    op.ExecuteScalar4Command(ins);
                    count++;
                }
            }
            return ServiceResponse<string>.Ok(count.ToString(), "Saved recess details successfully!");
        } catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }

    public ServiceResponse<List<RecessConfigModel>> GetAllRecessConfigs()
    {
        try
        {
            int acadYear = GetAcademicYear();
            string query = string.Format(@"SELECT id, BatchCode, Class_Name, Division, Day_Id, Period_No, recess_minutes, AcademicYear, CreatedOn, CreatedBy 
                                         FROM tbl_recess_details WHERE AcademicYear={0} ORDER BY id DESC", acadYear);
            DataTable dt = op.GetTable4Command(query);
            var list = new List<RecessConfigModel>();
            
            string[] days = { "", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    int dayId = Convert.ToInt32(dr["Day_Id"]);
                    string dName = (dayId >= 1 && dayId <= 7) ? days[dayId] : "Unknown";
                    
                    list.Add(new RecessConfigModel
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        BatchCode = Convert.ToString(dr["BatchCode"]),
                        ClassName = Convert.ToString(dr["Class_Name"]),
                        Division = Convert.ToString(dr["Division"]),
                        DayId = dayId,
                        DayName = dName,
                        PeriodNo = Convert.ToInt32(dr["Period_No"]),
                        RecessMinutes = Convert.ToInt32(dr["recess_minutes"]),
                        AcademicYear = Convert.ToInt32(dr["AcademicYear"]),
                        CreatedOn = Convert.ToDateTime(dr["CreatedOn"]),
                        CreatedBy = Convert.ToInt32(dr["CreatedBy"])
                    });
                }
            }
            return ServiceResponse<List<RecessConfigModel>>.Ok(list);
        } catch (Exception ex) { return ServiceResponse<List<RecessConfigModel>>.Error(ex.Message); }
    }

    public ServiceResponse<bool> DeleteRecessConfig(string batchCode, string className, string division)
    {
        try
        {
            string q = string.Format("DELETE FROM tbl_recess_details WHERE AcademicYear={0} AND LOWER(BatchCode)=LOWER('{1}') AND LOWER(Class_Name)=LOWER('{2}') AND LOWER(Division)=LOWER('{3}')",
                                     GetAcademicYear(), FormatString(batchCode), FormatString(className), FormatString(division));
            op.ExecuteScalar4Command(q);
            return ServiceResponse<bool>.Ok(true, "Recess configuration deleted successfully.");
        }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }
}
