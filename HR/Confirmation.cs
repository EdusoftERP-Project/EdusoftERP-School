using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;

public partial class HR_Confirmation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }



    [WebMethod]
    public static string NewConfirmationLetterEntry(string ConfirmationId, string Confirmation_Date, string New_Total, string Increment, string Leave_Approved,string val)
    {
        string strResult = string.Empty;
        DateTime ConfirmDate = DateTime.Now;
        string qry = "";
        OperationClass operation = new OperationClass();

        if (val == "-1")
        {
            strResult = "-1";
        }
        else if (val == "1")
        {
            ConfirmDate = DateTime.ParseExact(Confirmation_Date, "dd/mm/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str1 = ConfirmDate.ToString("MM/dd/yyyy");
            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRConfirmationLetter WHERE ConfirmationId = '{0}')
BEGIN
	INSERT INTO tbl_HRConfirmationLetter 
	(ConfirmationId,Confirmation_Date, New_Total,Increment, Leave_Approved,Created_On, Created_By)
	  VALUES ({0}, '{1}', {2}, {3},'{4}',GETDATE(), '{5}')	
       SELECT @@IDENTITY
END
ELSE
BEGIN 
	SELECT '-1'
END",
    ConfirmationId,
    str1,
    New_Total,
    Increment,
    Leave_Approved,
     Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
        }
        else if (val == "2")
        {
            qry = string.Format(@"IF NOT EXISTS(SELECT Id FROM tbl_HRConfirmationLetter WHERE ConfirmationId = '{0}')
BEGIN
    UPDATE tbl_HRConfirmationLetter SET ConfirmationId = '{0}', ModifiedOn = GETDATE(), ModifiedBy = '{1}' WHERE Id = {2}
    SELECT '200'
END
ELSE
BEGIN
	SELECT '-1'
END",
    ConfirmationId,
    ConfirmDate,
    New_Total,
    Increment,
    Leave_Approved,
Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));

        }
        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }

   
    [WebMethod]

    public static string UpdateConfirmationLetter(string ConfirmationId, string Confirmation_Date, string New_Total, string Increment, string Leave_Approved, string val, string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";

        DateTime ConfirmDate = DateTime.Now;
        OperationClass operation = new OperationClass();

        ConfirmDate = DateTime.ParseExact(Confirmation_Date, "dd/mm/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string str1 = ConfirmDate.ToString("MM/dd/yyyy");
        qry = string.Format(@"IF EXISTS(select a.Name,a.Gender,a.MarritalStatus,Convert(varchar,b.Joining_Date,103) Joining_Date,c.Approved_By,d.Total,e.Id,e.New_Total,e.Increment,e.Leave_Approved
from tbl_HRInterviewMaster a,tbl_HROfferLatter b,
tbl_HRStaff c,tbl_HRStaffSalary d,tbl_HRConfirmationLetter e
where a.Id=b.Candidate_Id and b.Id=c.Staff_ID and c.Staff_ID=d.StaffSalaryId 
and d.StaffSalaryId=e.ConfirmationId  and e.ConfirmationId = '{0}' )
     BEGIN
     UPDATE tbl_HRConfirmationLetter

	SET ConfirmationId = '{0}', Confirmation_Date = '{1}', New_Total = {2}, Increment = {3}, Leave_Approved = '{4}', Modified_On = GETDATE(), Modified_By = '{5}'
	WHERE Id = '{6}';
	SELECT '200';
    END
    ELSE
    BEGIN
           SELECT '-1';
    END",
                 ConfirmationId,
                 str1,
                 New_Total,
                 Increment,
                 Leave_Approved,
     Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id);


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

      [WebMethod]
    public static List<string> ConfirmationletterDetails(string Name, string Post, string State)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
        if (State == "1")

        {
            sql = string.Format(@"select a.Name, a.Gender, a.MarritalStatus,a.Id as 'ConfirmationId',
Convert(varchar, b.Joining_Date,103) Joining_Date,
c.Approved_By,
d.Total,d.Basic,d.HR,d.Conveyance,d.Books,d.CCA,d.ChildEducation,d.Mediacal,d.Telephone,d.Bus,d.Others
from tbl_HRInterviewMaster a, 
tbl_HROfferLatter b,
tbl_HRStaff c,
tbl_HRStaffSalary d
          where a.Name like '{0}%' and a.post = '{1}' AND a.Id = b.Candidate_Id and b.Candidate_Id=c.Staff_ID and c.Staff_ID=d.StaffSalaryId  ", Name, Post);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {
                    if (row["Gender"].ToString() == "1")
                    {
                        FullName = "MR. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                                  + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                                 + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
                                 + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                                 + " | " + row["Others"].ToString()  + " | " + row["ConfirmationId"].ToString());
                    }
                    else
                    {
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                            FullName = "MRS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString() 
                                + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                               + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString() 
                               + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                               + " | " + row["Others"].ToString() + " | " + row["ConfirmationId"].ToString());
                        }
                        else
                        {
                            // Unmarried
                            FullName = "MISS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                                + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
                               + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
                               + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
                               + " | " + row["Others"].ToString()  + " | " + row["ConfirmationId"].ToString());
                        }
                    }
                   
                }
             }
        else
        {
            sql = string.Format(@"select a.Name,a.Gender,a.MarritalStatus,Convert(varchar, b.Joining_Date,103)Joining_Date,c.Approved_By,
e.New_Total,e.Increment,e.Leave_Approved,a.Id as 'Candidate_Id', e.Id as 'ConfirmationId',d.Total,d.Basic,d.HR,d.Conveyance,d.Books,d.CCA,d.ChildEducation,d.Mediacal,d.Telephone,d.Bus,d.Others 
from tbl_HRInterviewMaster a,tbl_HROfferLatter b,tbl_HRStaff c,tbl_HRStaffSalary d,tbl_HRConfirmationLetter e
where a.Name like '{0}%' and a.post = '{1}' And a.Id=b.Candidate_Id and b.Candidate_Id=c.Staff_ID and c.Staff_ID=d.StaffSalaryId AND d.StaffSalaryId = e.ConfirmationId", Name, Post, State);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName = "MR. " + row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
               + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
               + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
               + " | " + row["Others"].ToString() + " | " + row["Candidate_Id"].ToString() + " | " + row["New_Total"].ToString() 
+ " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName = "MRS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
               + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
               + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
               + " | " + row["Others"].ToString() + " | " + row["Candidate_Id"].ToString() + " | " + row["New_Total"].ToString()
+ " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = "MISS. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Joining_Date"].ToString() + " | " + row["Approved_By"].ToString() + " | " + row["Total"].ToString()
                + " | " + row["Basic"].ToString() + " | " + row["HR"].ToString() + " | " + row["Conveyance"].ToString()
               + " | " + row["Books"].ToString() + " | " + row["CCA"].ToString() + " | " + row["ChildEducation"].ToString()
               + " | " + row["Mediacal"].ToString() + " | " + row["Telephone"].ToString() + " | " + row["Bus"].ToString()
               + " | " + row["Others"].ToString() + " | " + row["Candidate_Id"].ToString() + " | " + row["New_Total"].ToString()
+ " | " + row["Increment"].ToString() + " | " + row["Leave_Approved"].ToString() + " | " + row["ConfirmationId"].ToString());
                    }
                }
            }
        }

       }

     catch (Exception ex)
        {

        }
        return ilist;
    }


      [WebMethod]
      public static string GetPostList(string Id)
      {
          string strResult = string.Empty;
          OperationClass operation = new OperationClass();
          DataTable dt = new DataTable();

          string qry = string.Format(@"SELECT distinct  Post FROM tbl_HRInterviewMaster ORDER BY Post;");
          dt = operation.GetTable4Command(qry);
          strResult = operation.ConvertDataTableTojSonString(dt);

          return strResult;
      }

}