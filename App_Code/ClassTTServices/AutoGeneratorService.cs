using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

public class AutoGeneratorService : BaseTTService
{
    // Core algorithm structures
    private class SlotInfo
    {
        public int DayId { get; set; }
        public int PeriodNo { get; set; }
    }

    private int _iterationCount = 0;
    private const int MAX_ITERATIONS = 20000; 
    private List<ClassTimeTableModel> _bestPathCache = new List<ClassTimeTableModel>();

    public ServiceResponse<List<ClassTimeTableModel>> Generate(string batch, string cls, string div)
    {
        try
        {
            _iterationCount = 0; 
            _bestPathCache = new List<ClassTimeTableModel>(); 
            int acadYear = GetAcademicYear();

            var ttSvc = new ClassTimeTableService();
            var pkgRes = ttSvc.GetTimetableConfigPackage(batch, cls, div);
            if (!pkgRes.Success) return ServiceResponse<List<ClassTimeTableModel>>.Error("Failed to load config package.");
            var pkg = pkgRes.Data;

            if(pkg.Requirements == null || pkg.Requirements.Count == 0) {
                return ServiceResponse<List<ClassTimeTableModel>>.Error("No subjects have been mapped to this class yet. Please configure 'Division Subject Assignment' first.");
            }

            int totalRequirement = pkg.Requirements.Sum(r => r.TotalLecturesRequired);
            if (totalRequirement <= 0) {
                return ServiceResponse<List<ClassTimeTableModel>>.Error("Total Weekly Lecture Limits are set to 0. Please configure 'Subject Weekly Limits' rules first so the system knows how many lectures to generate.");
            }

            var layoutRes = GetPeriodLayout(batch, cls, div, acadYear);
            if (layoutRes.Count == 0) return ServiceResponse<List<ClassTimeTableModel>>.Error("Period configuration not defined for this class.");

            var globalAssignments = GetGlobalAssignments(acadYear, batch, cls, div);

            var resSvc = new ResourceMasterService();
            var resources = resSvc.GetAllResources().Data ?? new List<ResourceMasterModel>();
            var resourceCapMap = resources.ToDictionary(x => x.ResourceId, x => x.Capacity > 0 ? x.Capacity : 1);

            var currentSlots = new Dictionary<string, ClassTimeTableModel>();
            foreach (var p in pkg.ExistingPlacements)
            {
                string key = string.Format("{0}_{1}", p.DayId, p.PeriodNo);
                currentSlots[key] = p;
            }

            var remainingPool = new List<SubjectRequirementModel>();
            foreach (var req in pkg.Requirements)
            {
                int placedCount = pkg.ExistingPlacements.Count(x => x.SubjectId == req.SubjectId);
                int remain = req.TotalLecturesRequired - placedCount;
                if (remain > 0)
                {
                    remainingPool.Add(new SubjectRequirementModel
                    {
                        SubjectId = req.SubjectId,
                        SubjectName = req.SubjectName,
                        TeacherId = req.TeacherId,
                        TeacherName = req.TeacherName,
                        TotalLecturesRequired = remain
                    });
                }
            }

            remainingPool = remainingPool.OrderByDescending(r => {
                var cont = pkg.ContinuousRules.FirstOrDefault(c => c.SubjectId == r.SubjectId);
                return cont != null ? cont.ContinuousLectureCount : 1;
            }).ThenByDescending(r => r.TotalLecturesRequired).ToList();

            var freeSlots = new List<SlotInfo>();
            foreach (var dayL in layoutRes)
            {
                for (int p = 1; p <= dayL.PeriodCount; p++)
                {
                    string key = string.Format("{0}_{1}", dayL.DayNo, p);
                    if (!currentSlots.ContainsKey(key)) freeSlots.Add(new SlotInfo { DayId = dayL.DayNo, PeriodNo = p });
                }
            }

            var assignments = new List<ClassTimeTableModel>();
            bool success = RecursiveBacktrack(
                remainingPool,
                freeSlots.OrderBy(x => x.DayId).ThenBy(x => x.PeriodNo).ToList(),
                pkg,
                globalAssignments,
                resourceCapMap,
                layoutRes,
                assignments
            );

            if (!success && assignments.Count < _bestPathCache.Count)
            {
                assignments = _bestPathCache;
            }

            var finalResult = new List<ClassTimeTableModel>();
            finalResult.AddRange(pkg.ExistingPlacements);
            finalResult.AddRange(assignments);

            HydrateDisplayDetails(finalResult, layoutRes, batch, cls, div, acadYear);

            string msg = success ? "Generation fully successful!" : "Partially generated (" + assignments.Count + " slots filled). Remaining combinations are currently blocked by teacher/room constraints.";
            return ServiceResponse<List<ClassTimeTableModel>>.Ok(finalResult.OrderBy(x=>x.DayId).ThenBy(x=>x.PeriodNo).ToList(), msg);
        }
        catch (Exception ex) { return ServiceResponse<List<ClassTimeTableModel>>.Error(ex.Message); }
    }

    private bool RecursiveBacktrack(
        List<SubjectRequirementModel> requirements,
        List<SlotInfo> availableSlots,
        TimetableConfigPackage pkg,
        List<ClassTimeTableModel> globalAllocations,
        Dictionary<int, int> resourceCaps,
        List<PeriodConfigModel> layouts,
        List<ClassTimeTableModel> currentPath)
    {
        _iterationCount++;
        
        if (currentPath.Count > _bestPathCache.Count)
        {
            _bestPathCache = currentPath.ToList(); 
        }

        if (_iterationCount > MAX_ITERATIONS) return false; 

        if (requirements.All(r => r.TotalLecturesRequired <= 0)) return true;

        var nextReq = requirements.FirstOrDefault(r => r.TotalLecturesRequired > 0);
        if (nextReq == null) return true;

        var contRule = pkg.ContinuousRules.FirstOrDefault(c => c.SubjectId == nextReq.SubjectId);
        int blockCount = contRule != null ? contRule.ContinuousLectureCount : 1;
        if (blockCount < 1) blockCount = 1;

        if (blockCount > nextReq.TotalLecturesRequired) blockCount = 1;

       
        for (int i = 0; i < availableSlots.Count; i++)
        {
            var startSlot = availableSlots[i];

            var blockCandidate = new List<SlotInfo>();
            bool fits = true;
            for(int b=0; b<blockCount; b++)
            {
                var targetSlot = availableSlots.FirstOrDefault(s => s.DayId == startSlot.DayId && s.PeriodNo == startSlot.PeriodNo + b);
                if(targetSlot == null)
                {
                    fits = false; break;
                }
                blockCandidate.Add(targetSlot);
            }

            if (!fits) continue;

            bool allValid = true;
            foreach(var s in blockCandidate)
            {
                if(!IsValidPlacement(nextReq, s, pkg, globalAllocations, resourceCaps, layouts, currentPath))
                {
                    allValid = false;
                    break;
                }
            }

            if (allValid)
            {
                var tempPlacements = new List<ClassTimeTableModel>();
                foreach(var s in blockCandidate)
                {
                    var n = new ClassTimeTableModel
                    {
                        SubjectId = nextReq.SubjectId,
                        SubjectName = nextReq.SubjectName,
                        TeacherId = nextReq.TeacherId,
                        TeacherName = nextReq.TeacherName,
                        DayId = s.DayId,
                        PeriodNo = s.PeriodNo
                    };
                    var resMap = pkg.ResourceMappings.FirstOrDefault(rm => rm.SubjectId == nextReq.SubjectId);
                    if(resMap != null) {
                        n.ResourceId = resMap.ResourceId;
                        n.ResourceName = resMap.ResourceName;
                    }
                    currentPath.Add(n);
                    tempPlacements.Add(n);
                }
                nextReq.TotalLecturesRequired -= blockCount;

                var remainingSlots = availableSlots.Where(slot => !blockCandidate.Contains(slot)).ToList();

                if (RecursiveBacktrack(requirements, remainingSlots, pkg, globalAllocations, resourceCaps, layouts, currentPath))
                {
                    return true;
                }

                nextReq.TotalLecturesRequired += blockCount;
                foreach(var t in tempPlacements) currentPath.Remove(t);
            }
        }

        return false;
    }

    private bool IsValidPlacement(
        SubjectRequirementModel req,
        SlotInfo slot,
        TimetableConfigPackage pkg,
        List<ClassTimeTableModel> globalAllocations,
        Dictionary<int, int> resourceCaps,
        List<PeriodConfigModel> layouts,
        List<ClassTimeTableModel> currentPath)
    {
       
        var avail = pkg.TeacherAvailability.FirstOrDefault(a => a.TeacherId == req.TeacherId && a.DayId == slot.DayId);
        if (avail != null && !avail.IsAvailable) return false;

       
        if (req.TeacherId > 0 && currentPath.Any(a => a.DayId == slot.DayId && a.PeriodNo == slot.PeriodNo && a.TeacherId == req.TeacherId)) return false;
      
        if (req.TeacherId > 0 && globalAllocations.Any(a => a.DayId == slot.DayId && a.PeriodNo == slot.PeriodNo && a.TeacherId == req.TeacherId)) return false;

       
        var dayRule = pkg.DaywiseRules.FirstOrDefault(r => r.SubjectID == req.SubjectId && r.DayID == slot.DayId);
        int maxForDay = dayRule != null ? dayRule.LectureCount : 999; 
        
        if (dayRule != null && maxForDay == 0) return false;
        
        int currentCountInDay = pkg.ExistingPlacements.Count(p => p.DayId == slot.DayId && p.SubjectId == req.SubjectId) +
                                currentPath.Count(p => p.DayId == slot.DayId && p.SubjectId == req.SubjectId);
        if (currentCountInDay >= maxForDay) return false;

       
        var resMap = pkg.ResourceMappings.FirstOrDefault(rm => rm.SubjectId == req.SubjectId);
        if (resMap != null)
        {
            int resourceId = resMap.ResourceId;
            int capacity = resourceCaps.ContainsKey(resourceId) ? resourceCaps[resourceId] : 1;
            
            int usage = globalAllocations.Count(a => a.DayId == slot.DayId && a.PeriodNo == slot.PeriodNo && a.ResourceId == resourceId);
       
            if (usage >= capacity) return false;
        }

       
        var constraints = pkg.TeacherConstraints.Where(c => c.TeacherId == req.TeacherId).ToList();
        var dayLayout = layouts.FirstOrDefault(l => l.DayNo == slot.DayId);
        int totalPeriodsToday = dayLayout != null ? dayLayout.PeriodCount : 8;

        foreach(var rule in constraints)
        {
            string type = rule.RuleType.ToUpper().Trim();
            if (type == "FIRST_LECTURE" && slot.PeriodNo == 1) return false; // Constraint means period forbidden
            if (type == "LAST_LECTURE" && slot.PeriodNo == totalPeriodsToday) return false;
            
            if (type == "MAX_DAILY_LECTURES" && rule.RuleValue > 0)
            {
                int dailyTotal = globalAllocations.Count(a => a.DayId == slot.DayId && a.TeacherId == req.TeacherId) +
                                 currentPath.Count(a => a.DayId == slot.DayId && a.TeacherId == req.TeacherId) +
                                 pkg.ExistingPlacements.Count(a => a.DayId == slot.DayId && a.TeacherId == req.TeacherId);
                
                if (dailyTotal >= rule.RuleValue) return false;
            }
        }

        return true;
    }

    private List<PeriodConfigModel> GetPeriodLayout(string batch, string cls, string div, int year)
    {
        string q = string.Format(@"SELECT ID, DayNo, DayName, PeriodCount, CAST(SchoolStartTime AS VARCHAR(5)) as SchoolStartTime 
                                   FROM tblWeekDayPeriodSetup 
                                   WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}
                                   ORDER BY DayNo ASC", batch, cls, div, year);
        DataTable dt = op.GetTable4Command(q);
        var list = new List<PeriodConfigModel>();
        if(dt!=null) {
            foreach(DataRow r in dt.Rows) {
                list.Add(new PeriodConfigModel {
                    DayNo = ParseIntSafe(r["DayNo"]),
                    DayName = r["DayName"].ToString(),
                    PeriodCount = ParseIntSafe(r["PeriodCount"]),
                    SchoolStartTime = r["SchoolStartTime"].ToString()
                });
            }
        }
        return list;
    }

    private List<ClassTimeTableModel> GetGlobalAssignments(int year, string excludeBatch, string excludeCls, string excludeDiv)
    {
        string q = string.Format(@"SELECT tt.Day_Id, tt.Period_No, tt.Teacher_Id, tt.Resource_Id 
                                   FROM tblClassTimeTableMaster tt
                                   WHERE tt.AcademicYear={0} AND tt.Status=1
                                   AND NOT (tt.BatchCode='{1}' AND tt.Class_Name='{2}' AND tt.Division='{3}')",
                                   year, excludeBatch, excludeCls, excludeDiv);
        DataTable dt = op.GetTable4Command(q);
        var list = new List<ClassTimeTableModel>();
        if(dt!=null) {
            foreach(DataRow r in dt.Rows) {
                list.Add(new ClassTimeTableModel {
                    DayId = ParseIntSafe(r["Day_Id"]),
                    PeriodNo = ParseIntSafe(r["Period_No"]),
                    TeacherId = ParseIntSafe(r["Teacher_Id"]),
                    ResourceId = r["Resource_Id"] == DBNull.Value || string.IsNullOrEmpty(r["Resource_Id"].ToString().Trim()) ? (int?)null : ParseIntSafe(r["Resource_Id"])
                });
            }
        }
        return list;
    }

    private void HydrateDisplayDetails(List<ClassTimeTableModel> list, List<PeriodConfigModel> layouts, string batch, string cls, string div, int year)
    {
     
        string qDur = string.Format("SELECT TOP 1 PeriodDuration FROM tblSubjectPeriod WHERE BatchCode='{0}' AND ClassName='{1}' AND Division='{2}' AND AcademicYear={3}", batch, cls, div, year);
        object res = op.ExecuteScalar4Command(qDur);
        int durationMinutes = ParseIntSafe(res, 40);
        if (durationMinutes <= 0) durationMinutes = 40;

        // Fetch Recess details to calculate correct staggered lecture times
        string qRec = string.Format("SELECT Day_Id as DayId, Period_No as PeriodNo, recess_minutes as RecessMinutes FROM tbl_recess_details WHERE BatchCode='{0}' AND Class_Name='{1}' AND Division='{2}' AND AcademicYear={3}", batch, cls, div, year);
        DataTable dtRec = op.GetTable4Command(qRec);
        var recessList = new List<RecessConfigModel>();
        if (dtRec != null) {
            foreach(DataRow r in dtRec.Rows) {
                recessList.Add(new RecessConfigModel {
                    DayId = ParseIntSafe(r["DayId"]),
                    PeriodNo = ParseIntSafe(r["PeriodNo"]),
                    RecessMinutes = ParseIntSafe(r["RecessMinutes"])
                });
            }
        }

        // Fetch subject resource/location mappings for automatic allocation
        var svcRes = new ResourceMasterService();
        var mappings = svcRes.GetSubjectResourceMappings().Data ?? new List<SubjectResourceMappingModel>();

        foreach(var item in list)
        {
            item.BatchCode = batch;
            item.ClassName = cls;
            item.Division = div;
            item.AcademicYear = year;

            // Auto-map the resource/location based on subject assignment if empty
            if (item.ResourceId == null || item.ResourceId <= 0)
            {
                var m = mappings.FirstOrDefault(x => x.SubjectId == item.SubjectId);
                if (m != null)
                {
                    item.ResourceId = m.ResourceId;
                    item.ResourceName = m.ResourceName;
                }
            }

            var layout = layouts.FirstOrDefault(l => l.DayNo == item.DayId);
            string startTime = layout != null && !string.IsNullOrEmpty(layout.SchoolStartTime) ? layout.SchoolStartTime : "08:00";

            DateTime startDt;
            if (!DateTime.TryParse(DateTime.Now.ToString("yyyy-MM-dd ") + startTime, out startDt)) {
                startDt = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd ") + "08:00");
            }

            int priorRecessMinutes = recessList
                .Where(r => r.DayId == item.DayId && r.PeriodNo < item.PeriodNo)
                .Sum(r => r.RecessMinutes);

            DateTime lectureStart = startDt.AddMinutes((item.PeriodNo - 1) * durationMinutes + priorRecessMinutes);
            DateTime lectureEnd = lectureStart.AddMinutes(durationMinutes);

            item.LectureTime = string.Format("{0} - {1}", lectureStart.ToString("hh:mm tt"), lectureEnd.ToString("hh:mm tt"));
            
            string[] days = { "", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            if(item.DayId > 0 && item.DayId < days.Length) item.DayName = days[item.DayId];
        }
    }

    public ServiceResponse<string> SaveTimetable(List<ClassTimeTableModel> list, string batch, string cls, string div)
    {
        try
        {
            int year = GetAcademicYear();
            int user = GetUserID();
            
            string clean = string.Format("DELETE FROM tblClassTimeTableMaster WHERE BatchCode='{0}' AND Class_Name='{1}' AND Division='{2}' AND AcademicYear={3}",
                                         FormatString(batch), FormatString(cls), FormatString(div), year);
            op.ExecuteScalar4Command(clean);

            int inserted = 0;
            foreach(var m in list)
            {
                if(m.SubjectId <= 0) continue;
                
                // CONFLICT RESOLVE: Evict ANY other allocation of this teacher at the identical time to prevent double booking
                if(m.TeacherId > 0) {
                    string evict = string.Format(@"DELETE FROM tblClassTimeTableMaster 
                                                 WHERE Teacher_Id={0} AND Day_Id={1} AND Period_No={2} AND AcademicYear={3}",
                                                 m.TeacherId, m.DayId, m.PeriodNo, year);
                    op.ExecuteScalar4Command(evict);
                }

                string resVal = m.ResourceId.HasValue ? m.ResourceId.Value.ToString() : "NULL";
                
                string q = string.Format(@"INSERT INTO tblClassTimeTableMaster 
                           (BatchCode, Class_Name, Division, Day_Id, Period_No, Subject_Id, Teacher_Id, Resource_Id, AcademicYear, Status, CreatedBy, CreatedOn)
                           VALUES ('{0}', '{1}', '{2}', {3}, {4}, {5}, {6}, {7}, {8}, 1, {9}, GETDATE())",
                           FormatString(batch), FormatString(cls), FormatString(div),
                           m.DayId, m.PeriodNo, m.SubjectId, m.TeacherId, resVal, year, user);
                op.ExecuteScalar4Command(q);
                inserted++;
            }
            
            return ServiceResponse<string>.Ok(inserted.ToString(), "Successfully committed timetable layout to records.");
        }
        catch(Exception ex) { return ServiceResponse<string>.Error(ex.Message); }
    }
}
