using System;
using System.Collections.Generic;

public class SubjectMasterNewModel
{
    public int ID { get; set; }
    public string SubjectName { get; set; }
    public string SubjectShortName { get; set; }
    public int SubjectTypeId { get; set; }
    public string SubjectTypeName { get; set; } // Auxiliary display field
    public bool Status { get; set; }
    
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public int? ModifiedBy { get; set; }
}

public class ServiceResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }

    public static ServiceResponse<T> Ok(T data, string message = "Success")
    {
        return new ServiceResponse<T> { Success = true, Message = message, Data = data };
    }

    public static ServiceResponse<T> Error(string message)
    {
        return new ServiceResponse<T> { Success = false, Message = message, Data = default(T) };
    }
}

public class SubjectAssignTeacherModel
{
    public int ID { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; } // View Helper
    public int TeacherID { get; set; }
    public string TeacherName { get; set; } // View Helper
    public bool Status { get; set; }
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
}

public class DivisionSubjectAssignmentModel
{
    public int Id { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; } // Auxiliary helper field
    public int AcadmicYear { get; set; }
    public bool Status { get; set; }
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
}

public class ClassMasterComboModel
{
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
}

public class PeriodConfigModel
{
    public int ID { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int DayNo { get; set; }
    public string DayName { get; set; }
    public int PeriodCount { get; set; }
    public string SchoolStartTime { get; set; }
    public int AcademicYear { get; set; }
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
}

public class SubjectPeriodModel
{
    public int ID { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int PeriodDuration { get; set; }
    public int AcademicYear { get; set; }
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
}

public class SubjectTypeNewModel
{
    public int ID { get; set; }
    public string TypeName { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public int AcademicYear { get; set; }
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
}

public class SubjectTeacherCountModel
{
    public int ID { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int TeacherCount { get; set; }
    public bool Status { get; set; }
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
}

public class DivisionTeacherAssignmentModel
{
    public int ID { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; } // Visualization Helper
    public int TeacherID { get; set; }
    public string TeacherName { get; set; } // Visualization Helper
    public int AcadmicYear { get; set; }
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
}

public class SubjectWeeklyLimitModel
{
    public int ID { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int MaxLecturesPerWeek { get; set; }
    public bool Status { get; set; }
    public int AcademicYear { get; set; }
}

public class SubjectDaywiseLectureRuleModel
{
    public int ID { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; } // Visual
    public int DayID { get; set; }
    public int LectureCount { get; set; }
    public bool Status { get; set; }
    public int AcademicYear { get; set; }
}

public class SubjectContinuousLectureRuleModel
{
    public int Id { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; } // mapped to Class_Name in SQL table
    public string Division { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public int ContinuousLectureCount { get; set; }
    public int AcademicYear { get; set; }
}

public class ResourceMasterModel
{
    public int ResourceId { get; set; }
    public string ResourceName { get; set; }
    public string ResourceType { get; set; }
    public int Capacity { get; set; }
    public bool Status { get; set; }
}

public class SubjectResourceMappingModel
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public int ResourceId { get; set; }
    public string ResourceName { get; set; }
    public int AcademicYear { get; set; }
}

public class TeacherAvailabilityRuleModel
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public string TeacherName { get; set; }
    public int DayId { get; set; }
    public string DayName { get; set; }
    public bool IsAvailable { get; set; }
    public bool Status { get; set; }
}

public class TeacherConstraintRuleModel
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public string TeacherName { get; set; }
    public string RuleType { get; set; }
    public int RuleValue { get; set; }
    public bool Status { get; set; }
}

public class ClassTimeTableModel
{
    public int Id { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int DayId { get; set; }
    public string DayName { get; set; }
    public int PeriodNo { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public string SubjectShortName { get; set; }
    public int TeacherId { get; set; }
    public string TeacherName { get; set; }
    public int? ResourceId { get; set; }
    public string ResourceName { get; set; }
    public int AcademicYear { get; set; }
    public string LectureTime { get; set; } // Display field
}

public class TimetableSummaryModel
{
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int TotalPeriods { get; set; }
}

// Composite Packaging for Rule Resolution
public class TimetableConfigPackage
{
    public List<SubjectRequirementModel> Requirements { get; set; }
    public List<SubjectDaywiseLectureRuleModel> DaywiseRules { get; set; }
    public List<TeacherAvailabilityRuleModel> TeacherAvailability { get; set; }
    public List<TeacherConstraintRuleModel> TeacherConstraints { get; set; }
    public List<SubjectResourceMappingModel> ResourceMappings { get; set; }
    public List<SubjectContinuousLectureRuleModel> ContinuousRules { get; set; }
    public List<ClassTimeTableModel> ExistingPlacements { get; set; }
    public List<TeacherReplacementModel> Replacements { get; set; }
    public List<ClassTimeTableModel> GlobalPlacements { get; set; }
    public List<PeriodConfigModel> Layout { get; set; }
    public List<RecessConfigModel> RecessConfigs { get; set; }
    public string SchoolName { get; set; }
}

public class SubjectRequirementModel
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public int TotalLecturesRequired { get; set; }
    public int TeacherId { get; set; }
    public string TeacherName { get; set; }
}

public class RecessConfigModel
{
    public int Id { get; set; }
    public string BatchCode { get; set; }
    public string ClassName { get; set; }
    public string Division { get; set; }
    public int DayId { get; set; }
    public string DayName { get; set; }
    public int PeriodNo { get; set; }
    public int RecessMinutes { get; set; }
    public int AcademicYear { get; set; }
    public string RecessTime { get; set; } // Display field computed server-side
    public DateTime CreatedOn { get; set; }
    public int CreatedBy { get; set; }
}

public class TeacherReplacementModel
{
    public int Id { get; set; }
    public int AbsentTeacherId { get; set; }
    public string AbsentTeacherName { get; set; }
    public string AbsentDate { get; set; }
    public int DayId { get; set; }
    public string DayName { get; set; }
    public int PeriodNo { get; set; }
    public int OriginalSubjectId { get; set; }
    public string OriginalSubjectName { get; set; }
    public string OriginalBatchCode { get; set; }
    public string OriginalClass { get; set; }
    public string OriginalDivision { get; set; }
    public int? SuggestedTeacherId { get; set; }
    public string SuggestedTeacherName { get; set; }
    public int? AcceptedTeacherId { get; set; }
    public string AcceptedTeacherName { get; set; }
    public string Status { get; set; } // Pending, Accepted, Rejected, Approved, Canceled
    public string Comments { get; set; }
    public int AcademicYear { get; set; }
    public string CreatedOn { get; set; }
    public string PeriodTime { get; set; } // Display field for lecture time
    public bool IsLectureOver { get; set; } // Check if the lecture time has ended
}

public class TeacherNotificationModel
{
    public int NotificationId { get; set; }
    public int TeacherId { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public string NotificationType { get; set; } // Info, Alert, Success, Danger
    public string LinkUrl { get; set; }
    public bool IsRead { get; set; }
    public string CreatedOn { get; set; }
}

public class TeacherDashboardViewModel
{
    public List<ClassTimeTableModel> TodayLectures { get; set; }
    public List<TeacherReplacementModel> ActiveReplacementRequests { get; set; }
    public List<TeacherNotificationModel> TopNotifications { get; set; }
    public int TotalLecturesToday { get; set; }
    public int PendingApprovalsCount { get; set; }
    public int TotalNotificationsCount { get; set; }
}