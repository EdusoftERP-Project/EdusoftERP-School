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

public partial class HR_Staff : System.Web.UI.Page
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
    public static string NewStaffEntry(string Staff_ID, string DOB, string Approved_By, string Documents, string val, string landline,string Blood, string Age, string Name, string Qualification, string Address, string Email)
    {
        string strResult = string.Empty;
        string qry = "";
        OperationClass operation = new OperationClass();
        string DateofBirth = "";
        DateTime DateofJoin = DateTime.Now;

        if (DOB == "" || DOB == null)
        {
            DOB = "01/01/1999";
            // DOB = DateTime.Now.ToString("dd/mm/yyyy");
        }
        DateTime date = new DateTime();
        if (DOB != "null" && DOB != "" && DOB != "dd/MM/yyyy" && DOB != null)
        {
            date = DateTime.ParseExact(DOB, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            DateofBirth = date.ToString("MM/dd/yyyy");
        }
        else
        {
            DateofBirth = null;
        }
       // DateofBirth = DateTime.ParseExact(DOB, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        if (val == "-1")
        {
            strResult = "-1";
        }
        else if (val == "1")
        {
          


            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRStaff WHERE  Staff_ID = '{0}')
BEGIN
	INSERT INTO tbl_HRStaff 
	(Staff_ID,DOB, Approved_By, Documents,Created_On, Created_By,BloodGroup,LandlineNo,Age,Name,Qualification,Address,Email,IsActive)
	  VALUES ('{0}', '{1}', '{2}','{3}', GETDATE(), '{4}','{5}','{6}',{7},'{8}','{9}','{10}','{11}',1)	
  select '10'
end else 
begin 
select -1
end",
        Staff_ID,
        DateofBirth,
        Approved_By.ToUpper(),
        Documents,
        Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), Blood, landline, Age, Name, Qualification, Address, Email);
        
        
        
        }
        else if (val == "2")
        {
            qry = string.Format(@"IF EXISTS(SELECT Id FROM tbl_HRStaff WHERE Staff_ID = '{0}')
BEGIN
    UPDATE tbl_HRStaff SET DOB='{1}',Approved_By='{2}',Documents='{3}', Modified_On = GETDATE(), Modified_By = '{4}',BloodGroup='{5}',LandlineNo='{6}',Age={7},Name='{8}', Qualification='{9}', Address='{10}', Email='{11}' where Staff_ID = '{0}'
  select '201'
end else 
begin 
select -1
end",
     Staff_ID,
    DateofBirth,
     Approved_By.ToUpper(),
     Documents,
Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), Blood, landline, Age, Name, Qualification, Address, Email);

        }
        strResult = operation.ExecuteScalar4Command(qry);

        if (strResult == "10")
        {
            //string staffuser = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2)) + +  (SUBSTRING(ContactNo,6,4)) from tbl_HRInterviewMAster where ID='{0}'", Staff_ID));
            string staffuser = operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(ContactNo,1,10))from tbl_HRInterviewMAster where ID='{0}'", Staff_ID));
            string staffpass= operation.ExecuteScalar4Command(string.Format(@"select (SUBSTRING(Name,1,2) + +  CONVERT(VARCHAR, DATEPART(mi,GETDATE()))+ +CONVERT(varchar,DATEPART(S,GETDATE()))++SUBSTRING(Address,1,2)) AS 'PASSWORD' from tbl_HRInterviewMAster where ID='{0}'", Staff_ID));
            string insertpass = string.Format(@"update tbl_HRStaff set StaffPassword='{0}',StaffUser='{2}' where Staff_ID='{1}' ", staffpass, Staff_ID,staffuser);
            strResult = operation.ExecuteScalar4Command(insertpass);
            strResult =staffuser+' '+staffpass;
        }

        if (strResult == null)
        {
            strResult = "-10";
        }
        return strResult;
    }

    [WebMethod]
    public static string DisplayHRInformation()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Id, isnull(convert(varchar,Interview_Date,103),'')Interview_Date,Name, Address,ContactNo,Gender, Email,Reference,Post,Experience,Education,
        Appointmentmode,MarritalStatus from tbl_HRInterviewMaster where id in (select Staff_Id from tbl_HRStaff)");
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;

    }


    [WebMethod]
    public static string EditHR2(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select Id, isnull(convert(varchar,Interview_Date,103),'')Interview_Date , Name, Address, ContactNo, Gender, Email, Reference, Post, Experience,Education, Appointmentmode,MarritalStatus from tbl_HRInterviewMaster where Id='{0}';", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string EditHR4(string Id)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //qry = string.Format(@"select isnull(convert(varchar,DOB,103),'')DOB,Approved_By,Documents,Created_On,Created_By,Report_Order,COANo,BloodGroup,Aadhar_No,Pan_No,IN_Time,OUT_Time, isnull(convert(varchar,Joining_Date,103),'')Joining_Date from tbl_HRStaff where Staff_Id='{0}';", Id);
        qry = string.Format(@"select isnull(convert(varchar,DOB,103),'')DOB,Approved_By,Documents,Created_On,Created_By,BloodGroup,LandlineNo,Age from tbl_HRStaff where Staff_Id='{0}';", Id);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static List<string> EditStaff(string Name, string Post)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id',a.Experience
FROM tbl_HRInterviewMaster a
where a.Name like '{0}%' and a.post = '{1}'", Name, Post);
                dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {

                    if (row["Gender"].ToString() == "1")
                    {
                        // Male 
                        FullName = row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                        + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString());
                    }
                    else
                    {
                        // Female
                        if (row["MarritalStatus"].ToString() == "1")
                        {
                            // Married
                            FullName =  row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                               + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString());
                        }
                        else
                        {
                            // Unmarried
                            FullName =  row["Name"].ToString().ToUpper();
                            ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                         + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString() + " | " + row["Experience"].ToString());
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