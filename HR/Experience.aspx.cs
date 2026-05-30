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
using System.Threading;
using System.IO;

public partial class HR_Experience : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }

    }



    [WebMethod]
    public static string NewExperienceEntry(string ExperienceId, string Start_Date, string End_Date, string val)
    {
        string strResult = string.Empty;
        string qry = "";
        OperationClass operation = new OperationClass();
        DateTime StartDate = DateTime.Now;
        DateTime EndDate = DateTime.Now;

        if (val == "-1")
        {
            strResult = "-1";
        }
        else if (val == "1")
        {

            StartDate = DateTime.ParseExact(Start_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str = StartDate.ToString("MM/dd/yyyy");
            EndDate = DateTime.ParseExact(End_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            string str1 = EndDate.ToString("MM/dd/yyyy");
            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRExperience WHERE StaffID = '{0}')
BEGIN
	INSERT INTO tbl_HRExperience 
	(StaffID, Start_Date, End_Date,Created_On, Created_By)
	  VALUES ({0}, '{1}', '{2}', GETDATE(), '{3}')	
       SELECT @@IDENTITY
END
ELSE
BEGIN 
	SELECT '-1'
END",
    ExperienceId,
     str,
     str1,
   
     Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
        }
        else if (val == "2")
        {
            qry = string.Format(@"IF NOT EXISTS(SELECT Id FROM tbl_HRExperience WHERE StaffID = '{0}')
BEGIN
    UPDATE tbl_HRExperience SET StaffID = '{0}', ModifiedOn = GETDATE(), ModifiedBy = '{1}' WHERE Id = {2}
    SELECT '200'
END
ELSE
BEGIN
	SELECT '-1'
END",
     ExperienceId,
     StartDate,
     EndDate,
Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));

        }
        strResult = operation.ExecuteScalar4Command(qry);
        return strResult;
    }


    [WebMethod]
    public static string UpdateExperienceDetails(string ExperienceId, string Start_Date, string End_Date, string val, string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";

        DateTime StartDate = DateTime.Now;
        DateTime EndDate = DateTime.Now;
        OperationClass operation = new OperationClass();

        StartDate = DateTime.ParseExact(Start_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string str = StartDate.ToString("MM/dd/yyyy");
        EndDate = DateTime.ParseExact(End_Date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        string str1 = EndDate.ToString("MM/dd/yyyy");

        qry = string.Format(@"IF EXISTS(Select a.Name, a.Gender, a.MarritalStatus, Convert(varchar, Start_Date,103) Start_Date, b.Id ,Convert(varchar, End_Date,103)End_Date  from tbl_HRInterviewMasternew a,tbl_HRExperience b
where a.Id=b.ExperienceId and b.ExperienceId = '{0}' )
     BEGIN
     UPDATE tbl_HRExperience

	SET ExperienceId = '{0}', Start_Date = '{1}', End_Date = '{2}', Modified_On = GETDATE(), Modified_By = '{3}'
	WHERE Id = '{4}';
	SELECT '200';
    END
    ELSE
    BEGIN
           SELECT '-1';
    END",
       ExperienceId,
     str,
     str1,
     Convert.ToInt32(HttpContext.Current.Session["UserID"]), Id);


        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

 

    [WebMethod]
    public static List<string> DisplayCandidateExperience(string Name, string Post, string State)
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
                sql = string.Format(@"Select a.Id, a.Name, a.Gender, a.MarritalStatus from tbl_HRInterviewMasternew a,tbl_HROfferLatter b where name like '{0}%' and Post='{1}'and b.AppointmentLetter_Issued in(select Id from tbl_HROfferLatter)and a.Id=b.Candidate_Id", Name, Post);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {

                    if (row["Gender"].ToString() == "1")
                    {
                        // Male 
                        FullName = "MR. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Id"].ToString());
                    }
                    else
                    {
                        // Female
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                            FullName = "MRS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Id"].ToString());
                        }
                        else
                        {
                            // Unmarried
                            FullName = "MISS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Id"].ToString());
                        }
                    }

                }
            }

            else
            {
                sql = string.Format(@"select a.Name, a.Gender, a.MarritalStatus,
Convert(varchar, Start_Date,103) Start_Date, 
Convert(varchar, b.End_Date,103) End_Date, 
a.Id as 'Candidate_Id', b.Id as 'StaffID'
from tbl_HRInterviewMasternew a, tbl_HRExperience b
where a.Name like '{0}%' and a.post = '{1}' AND a.Id = b.StaffID  ", Name, Post, State);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {

                    if (row["Gender"].ToString() == "1")
                    {
                        // Male 
                        FullName = "MR. " + row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Start_Date"].ToString() + " | " + row["Candidate_Id"].ToString() + " | "
                       + row["End_Date"].ToString() + " | " + row["StaffID"].ToString());
                    }
                    else
                    {
                        // Female
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                            FullName = "MRS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Start_Date"].ToString() + " | " + row["Candidate_Id"].ToString() + " | "
                       + row["End_Date"].ToString() + " | " + row["StaffID"].ToString());
                           }
                        else
                        {
                            // Unmarried
                            FullName = "MISS. " + row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Start_Date"].ToString() + " | " + row["Candidate_Id"].ToString() + " | "
                          + row["End_Date"].ToString() + " | " + row["StaffID"].ToString());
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
}