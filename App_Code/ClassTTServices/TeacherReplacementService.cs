using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Web;

public class TeacherReplacementService : BaseTTService
{
    public TeacherReplacementService() : base() { }

 
    public ServiceResponse<List<KeyValuePair<int, string>>> SuggestReplacements(int dayId, int periodNo, int subjectId)
    {
        try
        {
            int year = Convert.ToInt32(op.ExecuteScalar4Command("select Distinct Acadmic_year from tblclassmaster WHERE GETDATE() BETWEEN Start_school AND End_school group by Acadmic_year"));
            
            string qCapability = string.Format(@"
                SELECT DISTINCT teacher_id 
                FROM tblSubjectAssignTeacherNew 
                WHERE subject_id = {0} AND status = 1", subjectId);
            
            DataTable dtCapability = op.GetTable4Command(qCapability);
            var capableTeachers = new HashSet<int>();
            if (dtCapability != null)
            {
                foreach (DataRow r in dtCapability.Rows)
                    capableTeachers.Add(Convert.ToInt32(r["teacher_id"]));
            }

   
            string qBusy = string.Format(@"
                SELECT DISTINCT Teacher_Id 
                FROM tblClassTimeTableMaster 
                WHERE Day_Id = {0} AND Period_No = {1} AND AcademicYear = {2} AND Status = 1",
                dayId, periodNo, year);
            
            DataTable dtBusy = op.GetTable4Command(qBusy);
            var busyTeachers = new HashSet<int>();
            if (dtBusy != null)
            {
                foreach (DataRow r in dtBusy.Rows)
                    busyTeachers.Add(Convert.ToInt32(r["Teacher_Id"]));
            }

        
            string qUnavailable = string.Format(@"
                SELECT DISTINCT Teacher_Id 
                FROM tblteacher_availability_rule 
                WHERE Day_Id = {0} AND Is_Available = 0 AND Status = 1", dayId);
            
            DataTable dtUnavail = op.GetTable4Command(qUnavailable);
            var unavailTeachers = new HashSet<int>();
            if (dtUnavail != null)
            {
                foreach (DataRow r in dtUnavail.Rows)
                    unavailTeachers.Add(Convert.ToInt32(r["Teacher_Id"]));
            }

            // Check teachers who are absent today
            string qAbsentToday = @"
                SELECT DISTINCT AbsentTeacherId 
                FROM tblTeacherReplacementRequest 
                WHERE AbsentDate = CAST(GETDATE() AS DATE) AND Status <> 'Canceled'";
            DataTable dtAbsentToday = op.GetTable4Command(qAbsentToday);
            var absentTeachers = new HashSet<int>();
            if (dtAbsentToday != null)
            {
                foreach (DataRow r in dtAbsentToday.Rows)
                    absentTeachers.Add(Convert.ToInt32(r["AbsentTeacherId"]));
            }

      
            string qPool = @"
                SELECT DISTINCT t.Teacher_Code, t.Teacher_Name,
                    (SELECT COUNT(*) FROM tblClassTimeTableMaster tt WHERE tt.Teacher_Id = t.Teacher_Code AND tt.Status = 1) as WeeklyLoad,
                    (SELECT COUNT(*) FROM tblTeacherReplacementRequest req WHERE req.SuggestedTeacherId = t.Teacher_Code AND req.AbsentDate = CAST(GETDATE() AS DATE) AND req.Status NOT IN ('Rejected', 'Canceled')) as TodaySubs
                FROM tblTeacherMaster t
                WHERE ISNULL(t.iscancel,0) = 0 AND t.Teacher_Name IS NOT NULL AND LTRIM(RTRIM(t.Teacher_Name)) <> ''";

            DataTable dtPool = op.GetTable4Command(qPool);
            var candidates = new List<Tuple<int, string, double>>(); 

            if (dtPool != null)
            {
                foreach (DataRow r in dtPool.Rows)
                {
                    int tid = Convert.ToInt32(r["Teacher_Code"]);
                    string name = r["Teacher_Name"].ToString().Trim();
                    int load = Convert.ToInt32(r["WeeklyLoad"]);
                    int todaySubs = Convert.ToInt32(r["TodaySubs"]);

                  
                    if (busyTeachers.Contains(tid)) continue;

                    if (unavailTeachers.Contains(tid)) continue;

                    if (absentTeachers.Contains(tid)) continue;

                    double score = 1000.0;
                    if (capableTeachers.Contains(tid)) score += 50;
            
                    score -= (todaySubs * 200); 
         
                    score -= (load * 0.5);

                    candidates.Add(new Tuple<int, string, double>(tid, name, score));
                }
            }

           
            var orderedList = candidates.OrderByDescending(c => c.Item3)
                                        .Select(c => new KeyValuePair<int, string>(c.Item1, string.Format("{0} (Today's Subs: {1})", c.Item2, capableTeachers.Contains(c.Item1) ? "Qualified" : "Free")))
                                        .Take(8) 
                                        .ToList();

            return ServiceResponse<List<KeyValuePair<int, string>>>.Ok(orderedList);
        }
        catch (Exception ex)
        {
            return ServiceResponse<List<KeyValuePair<int, string>>>.Error(ex.Message);
        }
    }


    public ServiceResponse<string> MarkTeacherAbsent(int absentTeacherId, DateTime date, string comment)
    {
        try
        {
            int dayNo = (int)date.DayOfWeek;
            if (dayNo == 0) dayNo = 7; 
            
            int acadYear = Convert.ToInt32(op.ExecuteScalar4Command("select Distinct Acadmic_year from tblclassmaster WHERE GETDATE() BETWEEN Start_school AND End_school group by Acadmic_year")) ;
            int creatorId = GetUserID();

          
            string sqlLectures = string.Format(@"
                SELECT tt.*, s.Subject_Name 
                FROM tblClassTimeTableMaster tt
                INNER JOIN tblSubjectMasternew s ON tt.Subject_Id = s.subject_id
                WHERE tt.Teacher_Id = {0} AND tt.Day_Id = {1} AND tt.AcademicYear = {2} AND tt.Status = 1",
                absentTeacherId, dayNo, acadYear);

            DataTable dtLectures = op.GetTable4Command(sqlLectures);
            if (dtLectures == null || dtLectures.Rows.Count == 0)
                return ServiceResponse<string>.Error("No scheduled lectures found for this teacher on this date.");

            int requestCount = 0;
            foreach (DataRow r in dtLectures.Rows)
            {
                int period = Convert.ToInt32(r["Period_No"]);
                int subId = Convert.ToInt32(r["Subject_Id"]);
                string bCode = r["BatchCode"].ToString();
                string cls = r["Class_Name"].ToString();
                string div = r["Division"].ToString();

           
                string checkSql = string.Format("SELECT COUNT(1) FROM tblTeacherReplacementRequest WHERE AbsentTeacherId={0} AND AbsentDate='{1}' AND PeriodNo={2}",
                    absentTeacherId, date.ToString("yyyy-MM-dd"), period);
                
                if (Convert.ToInt32(op.ExecuteScalar4Command(checkSql)) > 0) continue;

                var suggestedList = SuggestReplacements(dayNo, period, subId).Data;
                int? suggestId = (suggestedList != null && suggestedList.Count > 0) ? (int?)suggestedList[0].Key : null;

          
                string ins = string.Format(@"
                    INSERT INTO tblTeacherReplacementRequest 
                    (AbsentTeacherId, AbsentDate, DayId, PeriodNo, OriginalSubjectId, OriginalBatchCode, OriginalClass, OriginalDivision, SuggestedTeacherId,AcceptedTeacherId, Status, Comments, AcademicYear, CreatedBy, CreatedOn)
                    VALUES ({0}, '{1}', {2}, {3}, {4}, '{5}', '{6}', '{7}', {8},{8}, 'Assigned', '{9}', {10}, {11}, GETDATE());
                    SELECT SCOPE_IDENTITY();",
                    absentTeacherId, date.ToString("yyyy-MM-dd"), dayNo, period, subId, FormatString(bCode), FormatString(cls), FormatString(div),
                    suggestId.HasValue ? suggestId.Value.ToString() : "NULL", FormatString(comment), acadYear, creatorId);

                int reqId = Convert.ToInt32(op.ExecuteScalar4Command(ins));

       
                if (suggestId.HasValue)
                {
                    SendNotification(suggestId.Value,"Substitute Lecture Assigned",
                        string.Format( "You have been assigned a substitute lecture for Class {0}-{1} on {2}, Period {3}, due to an emergency.",
   cls, div,date.ToString("dd/MM/yyyy"), period),"Alert","../SmartDashboard/Dashboard.aspx");
                }
                requestCount++;
            }

            return ServiceResponse<string>.Ok(requestCount.ToString(), string.Format("Marked absent. Generated {0} substitution requests.", requestCount));
        }
        catch (Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }


    public ServiceResponse<int> ProcessPeriodByPeriodReplacements()
    {
        try
        {
            // Load absent teachers
            string qAbsent = @"exec SP_GetAbsentTeachers";
            DataTable dtAbsent = op.GetTable4Command(qAbsent);
            var absentTeacherIds = new HashSet<int>();
            if (dtAbsent != null)
            {
                foreach (DataRow row in dtAbsent.Rows)
                {
                    int tid = 0;
                    if (int.TryParse(row["staff_id"].ToString(), out tid))
                        absentTeacherIds.Add(tid);
                }
            }

            if (absentTeacherIds.Count == 0) return ServiceResponse<int>.Ok(0, "No absent teachers currently.");

            // Setup timetable metadata just like reminders
            int acadYear = Convert.ToInt32(op.ExecuteScalar4Command("select Distinct Acadmic_year from tblclassmaster WHERE GETDATE() BETWEEN Start_school AND End_school group by Acadmic_year"));
            DateTime now = DateTime.Now;
            int dayNo = (int)now.DayOfWeek;
            if (dayNo == 0) dayNo = 7;

            string qTT = string.Format(@"
                SELECT tt.Id, tt.BatchCode, tt.Class_Name, tt.Division, tt.Period_No, tt.Teacher_Id, tt.Subject_Id, s.Subject_Name
                FROM tblClassTimeTableMaster tt
                INNER JOIN tblSubjectMasternew s ON tt.Subject_Id = s.subject_id
                WHERE tt.Status = 1 AND tt.Day_Id = {0} AND tt.AcademicYear = {1}", dayNo, acadYear);
            DataTable dtTT = op.GetTable4Command(qTT);
            if (dtTT == null || dtTT.Rows.Count == 0) return ServiceResponse<int>.Ok(0, "No lectures today.");

            string qLay = string.Format("SELECT BatchCode, ClassName, Division, CAST(SchoolStartTime AS VARCHAR(5)) as StartTime FROM tblWeekDayPeriodSetup WHERE AcademicYear = {0} AND DayNo = {1}", acadYear, dayNo);
            DataTable dtLay = op.GetTable4Command(qLay);

            string qRec = string.Format("SELECT BatchCode, Class_Name as ClassName, Division, Period_No as PeriodNo, recess_minutes as Recess FROM tbl_recess_details WHERE AcademicYear = {0} AND Day_Id = {1}", acadYear, dayNo);
            DataTable dtRec = op.GetTable4Command(qRec);

            string qDur = string.Format("SELECT BatchCode, ClassName, Division, PeriodDuration as Duration FROM tblSubjectPeriod WHERE AcademicYear = {0}", acadYear);
            DataTable dtDur = op.GetTable4Command(qDur);

            Func<string, string, string, string> makeKey = (b, c, d) => string.Format("{0}|{1}|{2}", (b != null ? b.Trim().ToLower() : ""), (c != null ? c.Trim().ToLower() : ""), (d != null ? d.Trim().ToLower() : ""));

            var mapLay = new Dictionary<string, string>();
            if (dtLay != null) foreach (DataRow dr in dtLay.Rows) mapLay[makeKey(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString())] = dr["StartTime"].ToString();

            var mapDur = new Dictionary<string, int>();
            if (dtDur != null) foreach (DataRow dr in dtDur.Rows) mapDur[makeKey(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString())] = Convert.ToInt32(dr["Duration"]);

            var listRec = new List<Tuple<string, int, int>>();
            if (dtRec != null) foreach (DataRow dr in dtRec.Rows) listRec.Add(new Tuple<string, int, int>(makeKey(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString()), Convert.ToInt32(dr["PeriodNo"]), Convert.ToInt32(dr["Recess"])));

            int processedCount = 0;

            foreach (DataRow row in dtTT.Rows)
            {
                int teacherId = Convert.ToInt32(row["Teacher_Id"]);
                
                // Only process if the original teacher is absent
                if (!absentTeacherIds.Contains(teacherId)) continue;

                int period = Convert.ToInt32(row["Period_No"]);
                int subId = Convert.ToInt32(row["Subject_Id"]);
                string bCode = row["BatchCode"].ToString();
                string cls = row["Class_Name"].ToString();
                string div = row["Division"].ToString();
                string sub = row["Subject_Name"].ToString();

                string key = makeKey(bCode, cls, div);
                string rawStart = mapLay.ContainsKey(key) ? mapLay[key] : "08:00";
                int dur = mapDur.ContainsKey(key) ? mapDur[key] : 40;
                if (dur <= 0) dur = 40;

                DateTime baseTime;
                if (!DateTime.TryParse(now.ToString("yyyy-MM-dd ") + rawStart, out baseTime)) baseTime = DateTime.Parse(now.ToString("yyyy-MM-dd 08:00"));

                int cumulativeRecess = listRec.Where(x => x.Item1 == key && x.Item2 < period).Sum(x => x.Item3);
                DateTime lectureStartTime = baseTime.AddMinutes(((period - 1) * dur) + cumulativeRecess);

                double diffMinutes = (lectureStartTime - now).TotalMinutes;

                // Check 30 minutes before the lecture (between 25 and 35 mins before)
                if (diffMinutes >= 25 && diffMinutes <= 35)
                {
                    // Ensure we haven't already assigned a substitute for this specific period
                    string checkSql = string.Format("SELECT COUNT(1) FROM tblTeacherReplacementRequest WHERE AbsentTeacherId={0} AND AbsentDate='{1}' AND PeriodNo={2}", teacherId, now.ToString("yyyy-MM-dd"), period);
                    if (Convert.ToInt32(op.ExecuteScalar4Command(checkSql)) > 0) continue;

                    var suggestedList = SuggestReplacements(dayNo, period, subId).Data;
                    int? suggestId = (suggestedList != null && suggestedList.Count > 0) ? (int?)suggestedList[0].Key : null;

                    string ins = string.Format(@"
                        INSERT INTO tblTeacherReplacementRequest 
                        (AbsentTeacherId, AbsentDate, DayId, PeriodNo, OriginalSubjectId, OriginalBatchCode, OriginalClass, OriginalDivision, SuggestedTeacherId, Status, Comments, AcademicYear, CreatedBy, CreatedOn)
                        VALUES ({0}, '{1}', {2}, {3}, {4}, '{5}', '{6}', '{7}', {8}, 'Assigned', 'Auto JIT Assignment 30 mins prior', {9}, {10}, GETDATE());",
                        teacherId, now.ToString("yyyy-MM-dd"), dayNo, period, subId, FormatString(bCode), FormatString(cls), FormatString(div),
                        suggestId.HasValue ? suggestId.Value.ToString() : "NULL", acadYear, 1);

                    op.ExecuteScalar4Command(ins);
                   

                    if (suggestId.HasValue)
                    {
                        // Fetch the substitute teacher's name
                        object tNameObj = op.ExecuteScalar4Command(string.Format("SELECT TOP 1 Teacher_Name FROM tblTeacherMaster WHERE Teacher_Code={0}", suggestId.Value));
                        string substituteName = tNameObj != null ? tNameObj.ToString() : suggestId.Value.ToString();

                        // Notify Substitute
                        SendNotification(suggestId.Value, "Substitute Lecture Assigned", string.Format("You have been assigned a substitute lecture for Class {0}-{1} on {2}, Period {3}, starting in 30 mins.", cls, div, now.ToString("dd/MM/yyyy"), period), "Alert", "../SmartDashboard/Dashboard.aspx");
                        
                        // Notify Absent Teacher
                        SendNotification(teacherId, "Lecture Replaced", string.Format("Your lecture for Class {0}-{1}, Period {3} is being taken by {2}.", cls, div, substituteName, period), "Info", "");
                    }

                    processedCount++;
                }
            }

            return ServiceResponse<int>.Ok(processedCount, string.Format("Processed {0} Just-In-Time assignments.", processedCount));
        }
        catch (Exception ex) { return ServiceResponse<int>.Error(ex.Message); }
    }


    public ServiceResponse<bool> UpdateReplacementRequestStatus(int requestId, int teacherId, string newStatus, string rejectReason = "", string rejectRemarks = "")
    {
        try
        {
            int userId = GetUserID();
            string check = string.Format("SELECT Id, Status, AbsentTeacherId, SuggestedTeacherId, AcceptedTeacherId, AbsentDate, DayId, PeriodNo, OriginalSubjectId, OriginalBatchCode, OriginalClass, OriginalDivision FROM tblTeacherReplacementRequest WHERE Id = {0}", requestId);
            DataTable dt = op.GetTable4Command(check);
            
            if (dt == null || dt.Rows.Count == 0) return ServiceResponse<bool>.Error("Request not found.");
            
            string currentStatus = dt.Rows[0]["Status"].ToString();
            if (currentStatus == "Approved" || currentStatus == "Canceled")
                return ServiceResponse<bool>.Error("Request is already finalized.");

            if (newStatus == "Rejected" && teacherId <= 0)
            {
                if (dt.Rows[0]["SuggestedTeacherId"] != DBNull.Value)
                    teacherId = Convert.ToInt32(dt.Rows[0]["SuggestedTeacherId"]);
                else if (dt.Rows[0]["AcceptedTeacherId"] != DBNull.Value)
                    teacherId = Convert.ToInt32(dt.Rows[0]["AcceptedTeacherId"]);
            }

            int absentTeacherId = Convert.ToInt32(dt.Rows[0]["AbsentTeacherId"]);
            string absentDateStr = Convert.ToDateTime(dt.Rows[0]["AbsentDate"]).ToString("yyyy-MM-dd");
            int dayNo = Convert.ToInt32(dt.Rows[0]["DayId"]);
            int periodNo = Convert.ToInt32(dt.Rows[0]["PeriodNo"]);
            int originalSubjectId = Convert.ToInt32(dt.Rows[0]["OriginalSubjectId"]);

         
            try { op.ExecuteScalar4Command("ALTER TABLE tblTeacherReplacementLog ADD Reason NVARCHAR(100), Remarks NVARCHAR(250)"); } catch { }

            string upd = "";
            if (newStatus == "Accepted")
            {
                upd = string.Format("UPDATE tblTeacherReplacementRequest SET Status='Accepted', AcceptedTeacherId={0}, ModifiedBy={1}, ModifiedOn=GETDATE() WHERE Id={2}",
                    teacherId, userId, requestId);
                
                op.ExecuteScalar4Command(string.Format("INSERT INTO tblTeacherReplacementLog (RequestId, TeacherId, Status, RespondedOn) VALUES ({0},{1},'Accepted',GETDATE())", requestId, teacherId));
                
            
                object accNameObj = op.ExecuteScalar4Command(string.Format("SELECT TOP 1 Teacher_Name FROM tblTeacherMaster WHERE Teacher_Code={0}", teacherId));
                string acceptedTeacherName = accNameObj != null ? accNameObj.ToString() : teacherId.ToString();
                
                SendNotification(absentTeacherId, "Replacement Accepted", string.Format("Your lecture for class {0}-{1} on {2} has been taken by {3}.", dt.Rows[0]["OriginalClass"], dt.Rows[0]["OriginalDivision"], absentDateStr, acceptedTeacherName), "Success", "../class_TT/CreateClassTT.aspx");
            }
            else if (newStatus == "Rejected")
            {
                if (string.IsNullOrEmpty(rejectReason)) return ServiceResponse<bool>.Error("Reject reason is mandatory.");

                upd = string.Format("UPDATE tblTeacherReplacementRequest SET Status='Rejected', Comments='{0}', ModifiedBy={1}, ModifiedOn=GETDATE() WHERE Id={2}", FormatString(rejectReason), userId, requestId);
                op.ExecuteScalar4Command(string.Format("INSERT INTO tblTeacherReplacementLog (RequestId, TeacherId, Status, RespondedOn, Reason, Remarks) VALUES ({0},{1},'Rejected',GETDATE(),'{2}','{3}')", 
                    requestId, teacherId, FormatString(rejectReason), FormatString(rejectRemarks)));

             
                op.ExecuteScalar4Command(upd); 

                // Step 1: Re-check Original Teacher
                bool isOriginalPresent = false;
                try
                {
                    string checkOrigPresent = string.Format(@"exec Sp_GetAvailableTeachers {0}", absentTeacherId);
                    var origStatusObj = op.ExecuteScalar4Command(checkOrigPresent);
                    if (origStatusObj != null) 
                    {
                        string statusStr = origStatusObj.ToString().Trim();
                        isOriginalPresent = !string.IsNullOrEmpty(statusStr);
                    }
                }
                catch { isOriginalPresent = false; }

                if (isOriginalPresent)
                {
  
                    op.ExecuteScalar4Command(string.Format("UPDATE tblTeacherReplacementRequest SET Status='Canceled', Comments='Assigned back to original teacher as they became present' WHERE Id={0}", requestId));
                    
                    SendNotification(absentTeacherId, "Lecture Re-assigned", "Since you are marked present, your original lecture has been restored.", "Info", "../SmartDashboard/Dashboard.aspx");
                }
                else
                {
                    
                    var suggestions = SuggestReplacements(dayNo, periodNo, originalSubjectId).Data;
                    
             
                    string rejectedSql = string.Format("SELECT TeacherId FROM tblTeacherReplacementLog WHERE RequestId={0} AND Status='Rejected'", requestId);
                    DataTable dtRej = op.GetTable4Command(rejectedSql);
                    var rejectedTeachers = new HashSet<int>();
                    if (dtRej != null) {
                        foreach (DataRow r in dtRej.Rows) rejectedTeachers.Add(Convert.ToInt32(r["TeacherId"]));
                    }

                    int? nextSuggestId = null;
                    if (suggestions != null)
                    {
                        foreach(var s in suggestions)
                        {
                            if (!rejectedTeachers.Contains(s.Key) && s.Key != teacherId)
                            {
                                nextSuggestId = s.Key;
                                break;
                            }
                        }
                    }

                    if (nextSuggestId.HasValue)
                    {
                        // Update current request with new suggested teacher and make it Assigned again
                        string updateNext = string.Format("UPDATE tblTeacherReplacementRequest SET Status='Assigned', SuggestedTeacherId={0}, ModifiedBy={1}, ModifiedOn=GETDATE() WHERE Id={2}", 
                            nextSuggestId.Value, userId, requestId);
                        op.ExecuteScalar4Command(updateNext);

                        SendNotification(nextSuggestId.Value, "Substitute Lecture Assigned",
                            string.Format("You have been assigned a substitute lecture for Class {0}-{1} on {2}, Period {3}, because previous teacher rejected.",
                            dt.Rows[0]["OriginalClass"], dt.Rows[0]["OriginalDivision"], absentDateStr, periodNo), "Alert", "../SmartDashboard/Dashboard.aspx");
                    }
                    else
                    {
                        op.ExecuteScalar4Command(string.Format("UPDATE tblTeacherReplacementRequest SET Status='Pending', SuggestedTeacherId=NULL, Comments='No more free teachers available' WHERE Id={0}", requestId));
                    }
                }
                
                return ServiceResponse<bool>.Ok(true, "Request Rejected. System logic processed successfully.");
            }
            else if (newStatus == "Approved")
            {
                upd = string.Format("UPDATE tblTeacherReplacementRequest SET Status='Approved', ModifiedBy={0}, ModifiedOn=GETDATE() WHERE Id={1}", userId, requestId);
            }

            if (newStatus != "Rejected") op.ExecuteScalar4Command(upd);
            
            return ServiceResponse<bool>.Ok(true, "Request " + newStatus + " successfully.");
        }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }

 
    public ServiceResponse<TeacherDashboardViewModel> GetTeacherDashboardData(int teacherId)
    {
        try
        {
            var model = new TeacherDashboardViewModel();
            int acadYear = GetAcademicYear();
            int dayNo = (int)DateTime.Now.DayOfWeek;
            if (dayNo == 0) dayNo = 7;

          
            string sqlLectures = string.Format(@"
                SELECT tt.*, s.Subject_Name, ISNULL(s.subject_short_name, '') as SubjectShortName, r.Resource_Name
                FROM tblClassTimeTableMaster tt
                INNER JOIN tblSubjectMasternew s ON tt.Subject_Id = s.subject_id
                LEFT JOIN tblresource_master r ON tt.Resource_Id = r.Resource_Id
                WHERE tt.Teacher_Id = {0} AND tt.Day_Id = {1} AND tt.AcademicYear = {2} AND tt.Status = 1
                ORDER BY tt.Period_No ASC", teacherId, dayNo, acadYear);

            DataTable dtLectures = op.GetTable4Command(sqlLectures);
            model.TodayLectures = new List<ClassTimeTableModel>();
            if (dtLectures != null)
            {
                foreach (DataRow r in dtLectures.Rows)
                {
                    model.TodayLectures.Add(new ClassTimeTableModel
                    {
                        Id = Convert.ToInt32(r["Id"]),
                        PeriodNo = Convert.ToInt32(r["Period_No"]),
                        SubjectName = r["Subject_Name"].ToString(),
                        SubjectShortName = r["SubjectShortName"].ToString(),
                        ClassName = r["Class_Name"].ToString(),
                        Division = r["Division"].ToString(),
                        ResourceName = r["Resource_Name"] != DBNull.Value ? r["Resource_Name"].ToString() : ""
                    });
                }
            }

          
            string sqlRequests = string.Format(@"
                SELECT req.*, t.Teacher_Name as AbsentTeacher, s.Subject_Name
                FROM tblTeacherReplacementRequest req
                INNER JOIN tblTeacherMaster t ON req.AbsentTeacherId = t.Teacher_Code
                INNER JOIN tblSubjectMasternew s ON req.OriginalSubjectId = s.subject_id
                WHERE req.SuggestedTeacherId = {0} AND req.Status IN ('Assigned', 'Pending') AND req.AbsentDate >= CAST(GETDATE() AS DATE)
                ORDER BY req.AbsentDate ASC, req.PeriodNo ASC", teacherId);

            DataTable dtReq = op.GetTable4Command(sqlRequests);
            model.ActiveReplacementRequests = new List<TeacherReplacementModel>();
            if (dtReq != null)
            {
                foreach (DataRow r in dtReq.Rows)
                {
                    model.ActiveReplacementRequests.Add(new TeacherReplacementModel
                    {
                        Id = Convert.ToInt32(r["Id"]),
                        AbsentTeacherName = r["AbsentTeacher"].ToString(),
                        AbsentDate = Convert.ToDateTime(r["AbsentDate"]).ToString("dd MMM yyyy"),
                        PeriodNo = Convert.ToInt32(r["PeriodNo"]),
                        OriginalClass = r["OriginalClass"].ToString(),
                        OriginalDivision = r["OriginalDivision"].ToString(),
                        OriginalSubjectName = r["Subject_Name"].ToString(),
                        Status = "Assigned"
                    });
                }
            }

      
            string sqlNotif = string.Format(@"
                SELECT TOP 5 * FROM tblTeacherNotificationTT 
                WHERE TeacherId = {0} 
                ORDER BY IsRead ASC, CreatedOn DESC", teacherId);

            DataTable dtNotif = op.GetTable4Command(sqlNotif);
            model.TopNotifications = new List<TeacherNotificationModel>();
            if (dtNotif != null)
            {
                foreach (DataRow r in dtNotif.Rows)
                {
                    model.TopNotifications.Add(new TeacherNotificationModel
                    {
                        NotificationId = Convert.ToInt32(r["NotificationId"]),
                        Title = r["Title"].ToString(),
                        Message = r["Message"].ToString(),
                        NotificationType = r["NotificationType"].ToString(),
                        IsRead = Convert.ToBoolean(r["IsRead"]),
                        CreatedOn = Convert.ToDateTime(r["CreatedOn"]).ToString("g")
                    });
                }
            }

            model.TotalLecturesToday = model.TodayLectures.Count;
            model.PendingApprovalsCount = model.ActiveReplacementRequests.Count;
            
            string countNotif = string.Format("SELECT COUNT(1) FROM tblTeacherNotificationTT WHERE TeacherId={0} AND IsRead=0", teacherId);
            model.TotalNotificationsCount = Convert.ToInt32(op.ExecuteScalar4Command(countNotif));

            return ServiceResponse<TeacherDashboardViewModel>.Ok(model);
        }
        catch (Exception ex) { return ServiceResponse<TeacherDashboardViewModel>.Error(ex.Message); }
    }


    public ServiceResponse<bool> SendNotification(int teacherId, string title, string msg, string type = "Info", string link = "")
    {
        try
        {
            int acadYear = 0;

            object resYr = op.ExecuteScalar4Command("select Acadmic_year from tblclassmaster WHERE GETDATE() BETWEEN Start_school AND End_school group by Acadmic_year");
            acadYear = resYr != null && resYr != DBNull.Value ? Convert.ToInt32(resYr) : 0;


            DataTable dtstaff = op.GetTable4Command(string.Format(@"SELECT Distinct Mobile_no,post,staff_id FROM tblTeacherMASTER WHERE Teacher_Code={0}", teacherId.ToString()));



            string ins = string.Format(@"
                INSERT INTO tblTeacherNotificationTT (TeacherId, Title, Message, NotificationType, LinkUrl, IsRead, CreatedOn)
                VALUES ({0}, '{1}', '{2}', '{3}', '{4}', 0, GETDATE())",
                teacherId, FormatString(title), FormatString(msg), FormatString(type), FormatString(link));
            
            op.ExecuteScalar4Command(ins);
             ins = string.Format(@" INSERT INTO tblTeacherNotification 
                       ( Subject, Messg,IsActive, CreatedOn, CreatedBy,ForDepartment,ForStaff, ForDesignation, IsMobileUpload,Acadmic_year)
                          VALUES('{1}','{2}',1,getdate(),1,'{7}','{6}', '{7}', 0, {5});",
                teacherId, FormatString(title), FormatString(msg), FormatString(type), FormatString(link), acadYear, dtstaff.Rows[0][2], dtstaff.Rows[0][1]);
            
            op.ExecuteScalar4Command(ins);

           
            try
            {
       
                DataTable deviceDt = new DataTable();
                deviceDt = op.GetTable4Command(string.Format(@" Exec SkApi_SendNoticeNotificationStaffdata @Acadmic_Year={0} , @Forstaff='{1}',@ForDepartment='{2}'", acadYear, dtstaff.Rows[0][0], dtstaff.Rows[0][1]));

              
                if (deviceDt != null && deviceDt.Rows.Count > 0)
                {
                
                    string senderAndModelParams = "Notice=Notice&SenderModule=Teacher";
                    Notification.SendNotificationdata(title, msg, deviceDt, senderAndModelParams);
                }
            }
            catch (Exception pushEx)
            {
               
            }

            return ServiceResponse<bool>.Ok(true);
        }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }

    public ServiceResponse<bool> MarkNotificationAsRead(int id)
    {
        try
        {
            op.ExecuteScalar4Command(string.Format("UPDATE tblTeacherNotificationTT SET IsRead=1 WHERE NotificationId={0}", id));
            return ServiceResponse<bool>.Ok(true);
        }
        catch (Exception ex) { return ServiceResponse<bool>.Error(ex.Message); }
    }


    public ServiceResponse<List<TeacherReplacementModel>> GetAllReplacementRequests()
    {
        try
        {
            int year = GetAcademicYear();
            string q = string.Format(@"
                SELECT 
                    r.Id,r.AbsentTeacherId,r.SuggestedTeacherId,r.AcceptedTeacherId,r.OriginalClass,r.OriginalDivision,r.OriginalSubjectId, r.OriginalBatchCode,r.DayId,
                    r.PeriodNo, r.AbsentDate, r.Status,  r.Comments,
                    r.AcademicYear, r.CreatedOn, tA.Teacher_Name as AbsentTeacher,  tS.Teacher_Name as SuggestedTeacher, tAc.Teacher_Name as AcceptedTeacher, s.Subject_Name
                FROM tblTeacherReplacementRequest r
                INNER JOIN tblTeacherMaster tA ON r.AbsentTeacherId = tA.Teacher_Code
                LEFT JOIN tblTeacherMaster tS ON r.SuggestedTeacherId = tS.Teacher_Code
                LEFT JOIN tblTeacherMaster tAc ON r.AcceptedTeacherId = tAc.Teacher_Code
                INNER JOIN tblSubjectMasternew s ON r.OriginalSubjectId = s.subject_id
                WHERE r.AcademicYear = {0} AND CAST(r.AbsentDate AS DATE) = CAST(GETDATE() AS DATE)

                UNION ALL

                SELECT 
                    -l.LogId as Id, r.AbsentTeacherId, l.TeacherId as SuggestedTeacherId, NULL as AcceptedTeacherId, r.OriginalClass,r.OriginalDivision,
                    r.OriginalSubjectId, r.OriginalBatchCode, r.DayId,r.PeriodNo,r.AbsentDate, 'Rejected' as Status, l.Reason as Comments,
                    r.AcademicYear, l.RespondedOn as CreatedOn, tA.Teacher_Name as AbsentTeacher,  tRej.Teacher_Name as SuggestedTeacher,  NULL as AcceptedTeacher,  s.Subject_Name
                FROM tblTeacherReplacementLog l
                INNER JOIN tblTeacherReplacementRequest r ON l.RequestId = r.Id
                INNER JOIN tblTeacherMaster tA ON r.AbsentTeacherId = tA.Teacher_Code
                INNER JOIN tblTeacherMaster tRej ON l.TeacherId = tRej.Teacher_Code
                INNER JOIN tblSubjectMasternew s ON r.OriginalSubjectId = s.subject_id
                WHERE l.Status = 'Rejected' AND r.AcademicYear = {0} AND CAST(r.AbsentDate AS DATE) = CAST(GETDATE() AS DATE)

                ORDER BY AbsentDate DESC, PeriodNo ASC, Id DESC", year);

            DataTable dt = op.GetTable4Command(q);
            var list = new List<TeacherReplacementModel>();
            if (dt != null)
            {
                // Fetch layouts, durations, and recess config to pre-calculate period times
                string qLay = string.Format("SELECT BatchCode, ClassName, Division, DayNo, SchoolStartTime FROM tblWeekDayPeriodSetup WHERE AcademicYear = {0}", year);
                DataTable dtLay = op.GetTable4Command(qLay);

                string qRec = string.Format("SELECT BatchCode, Class_Name as ClassName, Division, Day_Id as DayId, Period_No as PeriodNo, recess_minutes as Recess FROM tbl_recess_details WHERE AcademicYear = {0}", year);
                DataTable dtRec = op.GetTable4Command(qRec);

                string qDur = string.Format("SELECT BatchCode, ClassName, Division, PeriodDuration as Duration FROM tblSubjectPeriod WHERE AcademicYear = {0}", year);
                DataTable dtDur = op.GetTable4Command(qDur);

                Func<string, string, string, int, string> makeKey = (b, c, d, dy) => string.Format("{0}|{1}|{2}|{3}", 
                    (b != null ? b.Trim().ToLower() : ""), 
                    (c != null ? c.Trim().ToLower() : ""), 
                    (d != null ? d.Trim().ToLower() : ""),
                    dy
                );

                Func<string, string, string, string> makeKeyClass = (b, c, d) => string.Format("{0}|{1}|{2}", 
                    (b != null ? b.Trim().ToLower() : ""), 
                    (c != null ? c.Trim().ToLower() : ""), 
                    (d != null ? d.Trim().ToLower() : "")
                );

                var mapLay = new Dictionary<string, string>();
                if (dtLay != null)
                {
                    foreach (DataRow dr in dtLay.Rows)
                        mapLay[makeKey(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString(), Convert.ToInt32(dr["DayNo"]))] = dr["SchoolStartTime"].ToString();
                }

                var mapDur = new Dictionary<string, int>();
                if (dtDur != null)
                {
                    foreach (DataRow dr in dtDur.Rows)
                        mapDur[makeKeyClass(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString())] = Convert.ToInt32(dr["Duration"]);
                }

                var listRec = new List<Tuple<string, int, int>>();
                if (dtRec != null)
                {
                    foreach (DataRow dr in dtRec.Rows)
                    {
                        listRec.Add(new Tuple<string, int, int>(
                            makeKey(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString(), Convert.ToInt32(dr["DayId"])),
                            Convert.ToInt32(dr["PeriodNo"]),
                            Convert.ToInt32(dr["Recess"])
                        ));
                    }
                }

                foreach (DataRow row in dt.Rows)
                {
                    string bCode = row["OriginalBatchCode"].ToString();
                    string cls = row["OriginalClass"].ToString();
                    string div = row["OriginalDivision"].ToString();
                    int dayId = Convert.ToInt32(row["DayId"]);
                    int period = Convert.ToInt32(row["PeriodNo"]);

                    string key = makeKey(bCode, cls, div, dayId);
                    string keyClass = makeKeyClass(bCode, cls, div);

                    string rawStart = mapLay.ContainsKey(key) ? mapLay[key] : "08:00";
                    int dur = mapDur.ContainsKey(keyClass) ? mapDur[keyClass] : 40;
                    if (dur <= 0) dur = 40;

                    DateTime absDate = Convert.ToDateTime(row["AbsentDate"]);
                    DateTime baseTime;
                    if (!DateTime.TryParse(absDate.ToString("yyyy-MM-dd") + " " + rawStart, out baseTime)) 
                        baseTime = DateTime.Parse(absDate.ToString("yyyy-MM-dd") + " 08:00");

                    int cumulativeRecess = listRec
                        .Where(x => x.Item1 == key && x.Item2 < period)
                        .Sum(x => x.Item3);

                    DateTime lectureStart = baseTime.AddMinutes(((period - 1) * dur) + cumulativeRecess);
                    DateTime lectureEnd = lectureStart.AddMinutes(dur);

                    string periodTimeStr = string.Format("{0} - {1}", lectureStart.ToString("hh:mm tt"), lectureEnd.ToString("hh:mm tt"));
                    bool isLectureOver = lectureEnd < DateTime.Now;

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
                        PeriodTime = periodTimeStr,
                        IsLectureOver = isLectureOver
                    });
                }
            }
            return ServiceResponse<List<TeacherReplacementModel>>.Ok(list);
        }
        catch (Exception ex) { return ServiceResponse<List<TeacherReplacementModel>>.Error(ex.Message); }
    }


    public ServiceResponse<int> ProcessUpcomingLectureReminders()
    {
        try
        {
          
            string initSql = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tblLectureReminderLogTT]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE [dbo].[tblLectureReminderLogTT] (
                        [LogId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [TimetableId] INT NOT NULL,
                        [ReminderDate] DATE NOT NULL,
                        [PeriodNo] INT NOT NULL,
                        [TeacherId] INT NOT NULL,
                        [SentOn] DATETIME NOT NULL DEFAULT GETDATE()
                    );
                    CREATE NONCLUSTERED INDEX [IX_LectureReminderLogTT_Lookup] 
                    ON [dbo].[tblLectureReminderLogTT] ([ReminderDate], [TimetableId]);
                END";
            op.ExecuteScalar4Command(initSql);

     
            int acadYear = 0;
          
                object resYr = op.ExecuteScalar4Command("select Acadmic_year from tblclassmaster WHERE GETDATE() BETWEEN Start_school AND End_school group by Acadmic_year");
                acadYear = resYr != null && resYr != DBNull.Value ? Convert.ToInt32(resYr) : 0;

            if (acadYear == 0) return ServiceResponse<int>.Error("Unable to identify active Academic Year.");

            DateTime now = DateTime.Now;
            int dayNo = (int)now.DayOfWeek;
            if (dayNo == 0) dayNo = 7;

          
          
            string qTT = string.Format(@"
                SELECT tt.Id, tt.BatchCode, tt.Class_Name, tt.Division, tt.Period_No, tt.Teacher_Id, tt.Resource_Id, 
                       r.Resource_Name, s.Subject_Name
                FROM tblClassTimeTableMaster tt
                INNER JOIN tblSubjectMasternew s ON tt.Subject_Id = s.subject_id
                LEFT JOIN tblresource_master r ON tt.Resource_Id = r.Resource_Id
                WHERE tt.Status = 1 AND tt.Day_Id = {0} AND tt.AcademicYear = {1}", dayNo, acadYear);
            DataTable dtTT = op.GetTable4Command(qTT);
            if (dtTT == null || dtTT.Rows.Count == 0) return ServiceResponse<int>.Ok(0, "No lectures scheduled today.");

         
            string qLay = string.Format(@"
                SELECT BatchCode, ClassName, Division, CAST(SchoolStartTime AS VARCHAR(5)) as StartTime
                FROM tblWeekDayPeriodSetup WHERE AcademicYear = {0} AND DayNo = {1}", acadYear, dayNo);
            DataTable dtLay = op.GetTable4Command(qLay);

          
            string qRec = string.Format(@"
                SELECT BatchCode, Class_Name as ClassName, Division, Period_No as PeriodNo, recess_minutes as Recess
                FROM tbl_recess_details WHERE AcademicYear = {0} AND Day_Id = {1}", acadYear, dayNo);
            DataTable dtRec = op.GetTable4Command(qRec);

          
            string qDur = string.Format(@"
                SELECT BatchCode, ClassName, Division, PeriodDuration as Duration
                FROM tblSubjectPeriod WHERE AcademicYear = {0}", acadYear);
            DataTable dtDur = op.GetTable4Command(qDur);

      
            string qProcessed = string.Format(@"
                SELECT TimetableId FROM tblLectureReminderLogTT 
                WHERE ReminderDate = '{0}'", now.ToString("yyyy-MM-dd"));
            DataTable dtProc = op.GetTable4Command(qProcessed);
            var notifiedIds = new HashSet<int>();
            if (dtProc != null)
            {
                foreach (DataRow dr in dtProc.Rows)
                    notifiedIds.Add(Convert.ToInt32(dr["TimetableId"]));
            }

            int sentCount = 0;

            
            Func<string, string, string, string> makeKey = (b, c, d) => string.Format("{0}|{1}|{2}", 
                (b != null ? b.Trim().ToLower() : ""), 
                (c != null ? c.Trim().ToLower() : ""), 
                (d != null ? d.Trim().ToLower() : "")
            );

            var mapLay = new Dictionary<string, string>();
            if (dtLay != null)
            {
                foreach (DataRow dr in dtLay.Rows)
                    mapLay[makeKey(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString())] = dr["StartTime"].ToString();
            }

            var mapDur = new Dictionary<string, int>();
            if (dtDur != null)
            {
                foreach (DataRow dr in dtDur.Rows)
                    mapDur[makeKey(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString())] = Convert.ToInt32(dr["Duration"]);
            }

            var listRec = new List<Tuple<string, int, int>>();
            if (dtRec != null)
            {
                foreach (DataRow dr in dtRec.Rows)
                {
                    listRec.Add(new Tuple<string, int, int>(
                        makeKey(dr["BatchCode"].ToString(), dr["ClassName"].ToString(), dr["Division"].ToString()),
                        Convert.ToInt32(dr["PeriodNo"]),
                        Convert.ToInt32(dr["Recess"])
                    ));
                }
            }

         
            foreach (DataRow row in dtTT.Rows)
            {
                int ttId = Convert.ToInt32(row["Id"]);
                if (notifiedIds.Contains(ttId)) continue; 

                string b = row["BatchCode"].ToString();
                string c = row["Class_Name"].ToString();
                string d = row["Division"].ToString();
                int period = Convert.ToInt32(row["Period_No"]);
                int teacherId = Convert.ToInt32(row["Teacher_Id"]);
                
                string loc = row["Resource_Name"] != DBNull.Value ? row["Resource_Name"].ToString() : "";
                string sub = row["Subject_Name"].ToString();

                string key = makeKey(b, c, d);

                string rawStart = mapLay.ContainsKey(key) ? mapLay[key] : "08:00";
                int dur = mapDur.ContainsKey(key) ? mapDur[key] : 40;
                if (dur <= 0) dur = 40;

                DateTime baseTime;
                if (!DateTime.TryParse(now.ToString("yyyy-MM-dd ") + rawStart, out baseTime))
                    baseTime = DateTime.Parse(now.ToString("yyyy-MM-dd 08:00"));

                
                int cumulativeRecess = listRec
                    .Where(x => x.Item1 == key && x.Item2 < period)
                    .Sum(x => x.Item3);

                DateTime lectureStartTime = baseTime.AddMinutes(((period - 1) * dur) + cumulativeRecess);

                double diffMinutes = (lectureStartTime - now).TotalMinutes;

                if (diffMinutes >= 3.5 && diffMinutes <= 6.5)
                {
                    // Check if this lecture has a replacement assigned today
                    string checkRepl = string.Format(@"
                        SELECT TOP 1 SuggestedTeacherId
                        FROM tblTeacherReplacementRequest 
                        WHERE AbsentTeacherId = {0} 
                        AND AbsentDate = '{1}' 
                        AND PeriodNo = {2} 
                        AND Status IN ('Assigned', 'Accepted', 'Approved')", 
                        teacherId, now.ToString("yyyy-MM-dd"), period);
                    
                    object replObj = op.ExecuteScalar4Command(checkRepl);
                    bool isReplacement = (replObj != null && replObj != DBNull.Value);
                    
                    int targetTeacherId = teacherId;
                    if (isReplacement)
                    {
                        targetTeacherId = Convert.ToInt32(replObj);
                    }

                    string cleanLoc = string.IsNullOrEmpty(loc.Trim()) ? "--" : loc.Trim();
                    string title = isReplacement ? "Upcoming Substitute Lecture" : "Upcoming Lecture Reminder";
                    string bodyType = isReplacement ? "SUBSTITUTE lecture" : "lecture";
                    string body = string.Format("Reminder: Your {0} starts in 5 minutes.\nStd: {1} | Div: {2}\nSubject: {3}\nLocation: {4}", bodyType, c, d, sub, cleanLoc);
                    
                    SendNotification(targetTeacherId, title, body, "Alert", "../SmartDashboard/Dashboard.aspx");

                   
                    string audit = string.Format(@"
                        INSERT INTO tblLectureReminderLogTT (TimetableId, ReminderDate, PeriodNo, TeacherId, SentOn)
                        VALUES ({0}, '{1}', {2}, {3}, GETDATE())",
                        ttId, now.ToString("yyyy-MM-dd"), period, teacherId);
                    op.ExecuteScalar4Command(audit);

                    sentCount++;
                }
            }

            return ServiceResponse<int>.Ok(sentCount, string.Format("Processed and dispatched {0} alerts.", sentCount));
        }
        catch (Exception ex)
        {
            return ServiceResponse<int>.Error(ex.Message);
        }
    }
}

