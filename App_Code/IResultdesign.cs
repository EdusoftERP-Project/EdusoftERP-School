using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;


public interface IResultdesign
{
    string CSSResult(DataTable dt_is_logo_header);
    string HeadsResult(DataTable dt_is_logo_header, string semester, DataTable dt_student_data);
    string StudentdatialsResult(DataTable dt_student_data);
    string SignatureResult_I_VIII(string std, DataTable dt_student_data);
    string SignatureResult_IX_X(string std, DataTable dt_student_data, string reopen, string curdate);
    string GetCollageMarksHead();
    string GetCollageMarks(DataTable dt);
    string StudentdatialsCollageResult(DataRow row);
    string SignatureResultCollage(string std, DataRow row, DataTable dt_is_logo_header);
    string StudentdatialsforRemarkCollage(string reopen, string curdate,DataTable dt,DataTable dt_StudentRemark);
}