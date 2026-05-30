using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;

public partial class HR_ProfessorMaster : System.Web.UI.Page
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

//#insert professordetails

//    [WebMethod]
//    public static string InsertupdateProfessorDetails(List<string> ilist)
//    {
//        string strResult = "";

//        OperationClass operationclass = new OperationClass();

//        if (ilist[10] != "null" && ilist[10] != "" && ilist[10] != "dd/MM/yyyy")
//        {
//            DateTime date = DateTime.ParseExact(ilist[10], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//            ilist[10] = date.ToString("MM/dd/yyyy");
//        }
//        else
//            ilist[10] = null;

//        if (ilist[17] != "null" && ilist[17] != "" && ilist[17] != "dd/MM/yyyy")
//        {
//            DateTime date = DateTime.ParseExact(ilist[17], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
//            ilist[17] = date.ToString("MM/dd/yyyy");
//        }
//        else
//            ilist[17] = null;




//        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
//            operationclass.AcadmicYear();
//        try
//        {
//            string insertstatement = "";
//            if (ilist[19] == "1")
//            {
//                insertstatement = string.Format(@"if not exists(select * from tblProfessordetails where 
//lower(rtrim(ltrim(FirstName)))=lower(rtrim(ltrim('{1}'))) and lower(rtrim(ltrim(LastName)))=lower(rtrim(ltrim('{3}')))
//and lower(rtrim(ltrim(SelfNo)))=lower(rtrim(ltrim({12})))) 
//begin insert into tblProfessordetails
//(FirstName,MiddleName,LastName,Address,RailwayStation,Caste,SubCaste,Category,Gender,DOB,
//DOB_Place,SelfNo,RelativeNumber,EmailID,Qualification,
//SpecificSubject,AppointmentDate,LectureLimit,Acadamic_Year,Created_on,Created_by)
//                values('{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}',
//'{11}',{12},'{13}','{14}','{15}',
//'{16}','{17}',{18},{19},GETDATE(),{20}) select 100 end else begin select 150 end ",
// ilist[0].Trim(), ilist[1].ToUpper().Trim(), ilist[2].ToUpper().Trim(), ilist[3].ToUpper().Trim(), ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
// ilist[11], ilist[12], ilist[13], ilist[14], ilist[15],
// ilist[16], ilist[17], ilist[18], Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"]);
//            }
//            else
//            {
//                insertstatement = string.Format(@"if exists(select * from tblProfessordetails where rtrim(ltrim(Professor_Id))=rtrim(ltrim({0})) and Acadamic_Year={19}) 
//begin update tblProfessordetails set FirstName='{1}',MiddleName='{2}',LastName='{3}',Address='{4}',RailwayStation='{5}',Caste='{6}',SubCaste='{7}',Category='{8}',Gender={9},DOB='{10}',
//DOB_Place='{11}',SelfNo={12},RelativeNumber='{13}',EmailID='{14}',Qualification='{15}',
//SpecificSubject='{16}',AppointmentDate='{17}',LectureLimit={18},Modifed_On= GETDATE(),
//  Modified_By={20} where Professor_Id={0} select 50 end else begin select 150 end ", ilist[0], ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3].ToUpper(), ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
// ilist[11], ilist[12], ilist[13], ilist[14], ilist[15],
// ilist[16], ilist[17], ilist[18], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
//            }
//            strResult = operationclass.ExecuteScalar4Command(insertstatement);
//        }
//        catch (Exception ex)
//        {
//            return null;
//        }
//        return strResult;
//    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingProfessorDetails(string PreofessorId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

            string sql = string.Format(@"select b.Name,b.Professor_id, a.MarritalStatus,a.Address,a.Gender,a.Email,a.Education,a.ContactNo,
b.SpecificSubject,b.LectureLimit, a.Post from tbl_Professormaster b,tbl_HRInterviewMaster a 
where a.Id=b.Professor_id", PreofessorId);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Professor_id"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.ContactNo = Convert.ToString(row["ContactNo"]);
                  
                    bussiness.Address = Convert.ToString(row["Address"]);
                    bussiness.Date = Convert.ToString(row["Gender"]);

                    bussiness.Semester = Convert.ToString(row["Email"]);
                    bussiness.status1 = Convert.ToString(row["Education"]);

                    bussiness.Remarks = Convert.ToString(row["MarritalStatus"]);
                    bussiness.PNRStatus = Convert.ToString(row["SpecificSubject"]);
                    bussiness.result = Convert.ToString(row["LectureLimit"]);
                    //bussiness.PERCENT = Convert.ToString(row["ImagePath"]);
                    bussiness.TW = Convert.ToString(row["Post"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetProfessors(string Name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = "";
            if (Name != "" && Name != "null")
            {

                sql = string.Format(@"SELECT distinct  b.Name,a.ContactNo,b.Professor_id  
FROM tbl_HRInterviewMaster a,tbl_Professormaster b 
where a.Id=b.Professor_id and a.Name like '{0}%'", Name);
            }
            else
            {
                sql = string.Format(@"SELECT distinct a.Name,a.ContactNo,b.Professor_id FROM tbl_HRInterviewMaster a,tbl_Professormaster b where a.Id=b.Professor_Id ORDER BY Name;");
            }
                DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Professor_id"]);
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.ContactNo = Convert.ToString(row["ContactNo"]);
                    
                    ilist.Add(bussiness);
                }
            }
        }

     
        catch (Exception ex)
        {
        }
       return ilist;
    }



    [WebMethod]
    public static string DeleteProfessorDetails(string PreofessorId)
    {
        string strReturn = "";
        string sql;
        OperationClass operationclass = new OperationClass();
        try
        {
            sql = string.Format(@"if not exists(select * from dbo.tbltimetabledetails where Professor_Id={0})
begin delete from tblProfessordetails where Professor_Id={0} select 100 end else begin select 50 end ", PreofessorId);
            strReturn = operationclass.ExecuteScalar4Command(sql);
        }
        catch (Exception ex)
        {
            return null;
        }

        return strReturn;
    }




    [WebMethod]
    public static string NewStaffEntry(string Professor_id, string Name, string SpecificSubject, string LectureLimit, string val)
    {
        string strResult = string.Empty;
        string qry = "";
        OperationClass operation = new OperationClass();
        //DateTime DateofBirth = DateTime.Now;


        if (val == "-1")
        {
            strResult = "-1";
        }
        else if (val == "1")
        {

            //DateofBirth = DateTime.ParseExact(DOB, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            qry = string.Format(@"IF NOT EXISTS (SELECT Professor_id FROM tbl_Professormaster WHERE  Professor_id = '{0}')
BEGIN
	INSERT INTO tbl_Professormaster
	(Professor_id,Name, SpecificSubject,LectureLimit,Created_On, Created_By)
	  VALUES ('{0}','{1}', '{2}','{3}', GETDATE(), '{4}')	
       SELECT 1
END
ELSE
BEGIN 
	SELECT '-1'
END",
    Professor_id,
    Name,

    SpecificSubject,
    LectureLimit,
 

     Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));
        }
        else if (val == "2")
        {
            qry = string.Format(@"IF  EXISTS(SELECT Professor_id FROM tbl_Professormaster WHERE Professor_id = '{0}')
BEGIN
    UPDATE tbl_Professormaster SET  Modified_On = GETDATE(), Modified_By = '{4}',Name='{1}',SpecificSubject='{2}',LectureLimit={3} WHERE Professor_id = '{0}'
    SELECT '200'
END
ELSE
BEGIN
	SELECT '-1'
END",
    Professor_id,
     Name,
     SpecificSubject,
    LectureLimit,

Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));

        }
        strResult = operation.ExecuteScalar4Command(qry);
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
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,a.Id as 'Staff_Id'
FROM tbl_HRInterviewMaster a,tbl_HRStaff b 
where a.Name like '{0}%' and a.Id = b.Staff_ID ", Name, Post);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName =  row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | "  + row["Staff_Id"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName = row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() +  " | " + row["Staff_Id"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Staff_Id"].ToString());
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
    public static List<string> EditStaff1(string Name, string Post)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        string FullName = string.Empty;
        string sql = string.Empty;
        DataTable dt;
        try
        {
            sql = string.Format(@"SELECT a.Name, a.Gender, a.MarritalStatus,a.Email,a.ContactNo,a.Address,a.Education,CONVERT(varchar,b.Joining_Date,103)Joining_Date,a.Id as 'Staff_Id'
FROM tbl_HRInterviewMaster a,tbl_HRStaff b 
where a.Name like '{0}%' and a.post = '{1}' AND a.Id = b.Staff_ID ", Name, Post);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                    FullName =row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                    + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Joining_Date"].ToString() + " | " + row["Staff_Id"].ToString());
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                        FullName = row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                           + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Joining_Date"].ToString() + " | " + row["Staff_Id"].ToString());
                    }
                    else
                    {
                        // Unmarried
                        FullName = row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["Address"].ToString() + " | " + row["ContactNo"].ToString() + " | "
                     + row["Email"].ToString() + " | " + row["Gender"].ToString() + " | " + row["MarritalStatus"].ToString() + " | " + row["Education"].ToString() + " | " + row["Joining_Date"].ToString() + " | " + row["Staff_Id"].ToString());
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
    public static string GetPostList()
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
