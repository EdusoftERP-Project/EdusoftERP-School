using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class TeachersLogin_StudentAttendance : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static IList<BusinessEntities> GetAttRecord(string BatchID, string Semester, string SubjectCode, string Month)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation=new OperationClass();

        DataTable dt1 = new DataTable();
        DataTable dtmain = new DataTable();

        string condition = "";
        string condition1 = "";

        condition += "and a.Batch_ID="+BatchID+" and semester="+Semester+" and subjectcode='"+SubjectCode+"' and Month_Status="+Month+" ";

        string selectStaement = string.Format(@"SELECT distinct StudentCode from tblstudentAttendance a,tblstudentmaster b
where a.StudentCode=Student_Code {0}",condition);

        DataTable dt = operation.GetTable4Command(selectStaement);

        if (dt.Rows.Count > 0)
        {
            for (int z = 0; z < dt.Rows.Count; z++)
            {
                condition1="and StudentCode="+dt.Rows[z][0] +"";
                selectStaement = string.Format(@"SELECT count(AttendenceDate)as TotalDays,a.StudentCode,
(select count(Present) from tblstudentAttendance  where Present='P' {0})as PresentDays, 
(select count(Present) from tblstudentAttendance  where Present='A' {0})as AbsentDays,
Surname+' '+Name+' '+Father_Name as Name from tblstudentAttendance a,tblstudentmaster b where a.StudentCode=b.student_code {0} group by StudentCode,Surname,Name,Father_Name", condition1);

                dt1 = operation.GetTable4Command(selectStaement);
                dtmain.Merge(dt1);
            }
            
            foreach (DataRow row in dtmain.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Name = Convert.ToString(row["Name"]);
                business.StudentCode = Convert.ToString(row["StudentCode"]);
                business.Subject = SubjectCode;
                business.ContactNo = Convert.ToString(row["TotalDays"]);
                business.FatherMobile = Convert.ToString(row["PresentDays"]);
                business.MotherMobile = Convert.ToString(row["AbsentDays"]);
                ilist.Add(business);
            }
        }


        


        return ilist;
    }

}