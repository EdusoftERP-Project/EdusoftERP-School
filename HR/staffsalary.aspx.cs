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

public partial class HR_StaffSalary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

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
    public static string Getmotipost(string Motiname)
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        DataTable dt = new DataTable();

        string qry = operation.ExecuteScalar4Command(string.Format(@"select post from tbl_HRInterviewMasternew a 
where  ID  in (Select Staff_ID from tbl_HRStaffnew where  isnull(isActive,0)=0  and  isnull(iscancelled,0)!=1 and acadmic_year='{1}') 
and ID not in (Select StaffSalaryId from tbl_HRStaffSalary) and name='{0}'", Motiname,Convert.ToString(HttpContext.Current.Session["Year"])));
     
         // dt = operation.GetTable4Command(qry);
        // strResult = operation.ConvertDataTableTojSonString(dt);
        return qry;
    }
    [WebMethod]
    public static string Getmotiname()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();

        string qry = string.Format(@"select a.Name,a.Id as 'StaffSalaryId',post from tbl_HRInterviewMasternew a 
where  ID  in (Select Staff_ID from tbl_HRStaffnew where  isnull(isActive,0)=0  and  isnull(iscancelled,0)!=1 and acadmic_year='{0}') 
and ID not in (Select StaffSalaryId from tbl_HRStaffSalary)", Convert.ToString(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }
    [WebMethod]
    public static string UpdateStaffSalary(List<string> ilist)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";

        OperationClass operation = new OperationClass();

        try
        {
            //coding by moti
            qry = string.Format(@"IF EXISTS(Select StaffSalaryId from tbl_HRStaffSalary where StaffSalaryId='{0}' )
     BEGIN
     UPDATE tbl_HRStaffSalary
	SET AnumSalary={1}, Basic = {2}, HRA = {3}, Conveyance = {4},Special ={5},Phone ={8},AddOther ={9},GrossSalary ={10},PF ={11},ESI ={12},ProTax ={13},
TDSIT ={14},LIC ={15},SubOther ={16},TotalLess= {17},NetSal={18},Modified_On=getDate(),Modified_By={19}
	WHERE StaffSalaryId = '{0}';
	SELECT '200';
    END
    ELSE
    BEGIN
           SELECT '-1';
    END",
        ilist[0], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
       ilist[7], ilist[8], ilist[9], ilist[10], ilist[11],
       ilist[14], ilist[15], ilist[16], ilist[17], ilist[18],
       ilist[19], ilist[20], ilist[21], Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));

            dt = operation.GetTable4Command(qry);
            strResult = operation.ConvertDataTableTojSonString(dt);

            if (dt.Rows[0][0].ToString() == "200")
            {
                string leaveupdate = "";
                leaveupdate = string.Format(@"IF exists(SELECT StaffID FROM tbl_HRLeave WHERE StaffID = '{0}') begin update tbl_HRLeave set EL={1},CL={2},ML={3},SL={4},DL={5},
OL={6},BalEL={1},BalCL={2},BalML={3},BalSL={4},BalDL={5},BalOL={6},TotalLeave={7},BalTotalLeave={7},Modified_On=getDate(),Modified_By={8}
where StaffID='{0}' Select '200' end else begin select '-1' end ",
    ilist[0], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26], ilist[27], ilist[28], Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()));

                dt = operation.GetTable4Command(leaveupdate);
                strResult = operation.ConvertDataTableTojSonString(dt);

            }
        }
        catch (Exception acc)
        {
        }

        return strResult;
    }


    [WebMethod]
    public static string NewStaffSalaryEntry(List<string> ilist)
    {
        string strResult = string.Empty;
        string qry = "";
        OperationClass operation = new OperationClass();

        try
        {
            //Special==5==ilist6   && GrossSalary==10==ilist11
            //LIC==15==ilist18 && CreatedBy==20
            //coding by moti

            string motiid = operation.ExecuteScalar4Command(string.Format(@"select ID from tbl_HRInterviewMasternew a 
where  ID  in (Select Staff_ID from tbl_HRStaffnew where  isnull(isActive,0)=0  and  isnull(iscancelled,0)!=1 and acadmic_year='{1}') 
and ID not in (Select StaffSalaryId from tbl_HRStaffSalary) and name='{0}'",ilist[12].ToUpper(), Convert.ToString(HttpContext.Current.Session["Year"])));

            qry = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRStaffSalary WHERE StaffSalaryId = '{0}')
BEGIN	INSERT INTO tbl_HRStaffSalary (StaffSalaryId,AnumSalary, Basic, HRA, Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,
PF,ESI,ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal,Created_On,Created_By,SalaryType,post,name) values ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},
{14},{15},{16},{17},{18},getDate(),'{19}','{20}','{21}','{22}')select 100 end else begin select -100 end",
    motiid, ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
    ilist[7], ilist[8], ilist[9], ilist[10], ilist[11],
    ilist[14], ilist[15], ilist[16], ilist[17], ilist[18],
    ilist[19], ilist[20], ilist[21], Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), ilist[29],ilist[1].ToUpper(),ilist[12].ToUpper());

            strResult = operation.ExecuteScalar4Command(qry);

            if (strResult == "100")
            {
                string insertleave = "";
//                insertleave = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRLeave WHERE StaffID = '{0}') begin insert into tbl_HRLeave (StaffID,EL,CL,ML,SL,DL,OL,
//BalEL,BalCL,BalML,BalSL,BalDL,BalOL,Created_On,Created_By,TotalLeave,BalTotalLeave) values ({0},{1},{2},{3},{4},{5},{6},{1},{2},{3},{4},{5},{6},getDate(),{7},{8},{8}) 
//select 100 end else begin select -10 end ",
//    ilist[0], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26], ilist[27], Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), ilist[28]);

                insertleave = string.Format(@"IF NOT EXISTS (SELECT Id FROM tbl_HRLeave WHERE StaffID = '{0}') begin insert into tbl_HRLeave (StaffID,EL,CL,ML,SL,DL,OL,
BalEL,BalCL,BalML,BalSL,BalDL,BalOL,Created_On,Created_By,TotalLeave,BalTotalLeave,post,name) values ({0},{1},{2},{3},{4},{5},{6},{1},{2},{3},{4},{5},{6},getDate(),{7},{8},{8},'{9}','{10}') 
select 100 end else begin select -10 end ",
   motiid, ilist[22], ilist[23], ilist[24], ilist[25], ilist[26], ilist[27], Convert.ToInt32(HttpContext.Current.Session["UserID"].ToString()), ilist[28], ilist[1].ToUpper(), ilist[12].ToUpper());
                strResult = operation.ExecuteScalar4Command(insertleave);
            }
        }
        catch(Exception acc)
        {

        }
        return strResult;
    }

    [WebMethod]
    public static List<string> StaffSalary(string Name, string Post,string State )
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
            sql = string.Format(@"select isnull(a.Salutation,'') Salutation,a.Name, a.Gender, a.MarritalStatus,a.Id as 'StaffSalaryId' from tbl_HRInterviewMasternew a 
where a.Name like '%{0}%' and a.post = '{1}' and ID  in (Select Staff_ID from tbl_HRStaffnew where  isnull(isActive,0)=0  and  isnull(iscancelled,0)!=1)", Name, Post);
          

            dt = op.GetTable4Command(sql);

                foreach (DataRow row in dt.Rows)
                {
                    #region OLD Code

                    //if (row["Gender"].ToString() == "1")
                    //{
                    //    FullName = "MR. " + row["Name"].ToString().ToUpper();
                    //    ilist.Add(FullName + " | " + row["StaffSalaryId"].ToString());
                    //}
                    //else
                    //{
                    //    if (row["MarritalStatus"].ToString() == "1")
                    //    {
                    //        // Married
                    //        FullName = "MRS. " + row["Name"].ToString().ToUpper();
                    //        ilist.Add(FullName + " | " + row["StaffSalaryId"].ToString());
                    //    }
                    //    else
                    //    {
                    //        // Unmarried
                    //        FullName = "MISS. " + row["Name"].ToString().ToUpper();
                    //        ilist.Add(FullName + " | " + row["StaffSalaryId"].ToString());
                    //    }
                    //}

                    #endregion OLD Code

                    #region Code NK

                    FullName = row["Salutation"].ToString()+" "+ row["Name"].ToString().ToUpper();
                    ilist.Add(FullName + " | " + row["StaffSalaryId"].ToString());

                    #endregion Code NK

                }
             }
        else
        {
            sql = string.Format(@"Select a.Name,a.Gender,a.MarritalStatus,AnumSalary, Basic, HRA, Conveyance,Special,Travel,Medical,Phone,AddOther,GrossSalary,PF,ESI,
ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal,a.Id as 'Candidate_Id' ,b.Id as 'StaffSalaryId',EL,CL,ML,SL,DL,OL,TotalLeave,SalaryType
from tbl_hrstaffnew a,tbl_HRStaffSalary b,tbl_HRLeave d
where a.Name like '%{0}%' and a.designation = '{1}'   and a.Id=b.StaffSalaryId and a.Id=d.StaffId  and  isnull(iscancelled,0)!=1 and 
a.ID not in (Select Staff_ID from tbl_HRStaffnew where  isnull(isActive,0)=0) ", Name, Post, State);
            dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {

                if (row["Gender"].ToString() == "1")
                {
                    // Male 
                //    FullName = "MR. " + row["Name"].ToString().ToUpper();
                    FullName =  row["Name"].ToString().ToUpper();
                    //ilist.Add(FullName + " | " + row["AnumSalary"].ToString() + " | " + row["Basic"].ToString() + " | " + row["HRA"].ToString() + " | " + row["Conveyance"].ToString()
                    //  + " | " + row["Special"].ToString() + " | " + row["Travel"].ToString() + " | " + row["Medical"].ToString() + " | "
                    //  + row["Phone"].ToString() + " | " + row["AddOther"].ToString() + " | " + row["GrossSalary"].ToString()
                    //  + " | " + row["PF"].ToString() + " | " + row["ESI"].ToString() + " | " + row["ProTax"].ToString() + " | " + row["TDSIT"].ToString()
                    //  + " | " + row["LIC"].ToString() + " | " + row["SubOther"].ToString() + " | " + row["TotalLess"].ToString() + " | " + row["NetSal"].ToString()
                    //  + " | " + row["Candidate_Id"].ToString() + " | " + row["StaffSalaryId"].ToString());

                    //ilist.Add(FullName + " | " + row["AnumSalary"].ToString() + " | " + row["Basic"].ToString() + " | " + row["HRA"].ToString() + " | " + row["Conveyance"].ToString()  //4
                    //+ " | " + row["Special"].ToString() + " | " + row["Travel"].ToString() + " | " + row["Medical"].ToString() + " | "
                    //+ row["Phone"].ToString() + " | " + row["AddOther"].ToString() + " | " + row["GrossSalary"].ToString()                                                                //10
                    //+ " | " + row["PF"].ToString() + " | " + row["ESI"].ToString() + " | " + row["ProTax"].ToString() + " | " + row["TDSIT"].ToString()                                   //14
                    //+ " | " + row["LIC"].ToString() + " | " + row["SubOther"].ToString() + " | " + row["TotalLess"].ToString() + " | " + row["NetSal"].ToString()                         //18
                    //+ " | " + row["Candidate_Id"].ToString() + " | " + row["StaffSalaryId"].ToString()                                                                                    //20
                    //+ " | " + row["EL"].ToString() + " | " + row["CL"].ToString() + " | " + row["ML"].ToString()                                                                      //23
                    //+ " | " + row["SL"].ToString() + " | " + row["DL"].ToString() + " | " + row["OL"].ToString()                                                                          //26
                    //+ " | " + row["TotalLeave"].ToString());                                                                        

                    ilist.Add(FullName + " | " + row["AnumSalary"].ToString() + " | " + row["Basic"].ToString() + " | " + row["HRA"].ToString() + " | " + row["Conveyance"].ToString()  //4
                    + " | " + row["Special"].ToString() + " | " + row["Travel"].ToString() + " | " + row["Medical"].ToString() + " | "
                    + row["Phone"].ToString() + " | " + row["AddOther"].ToString() + " | " + row["GrossSalary"].ToString()                                                                //10
                    + " | " + row["PF"].ToString() + " | " + row["ESI"].ToString() + " | " + row["ProTax"].ToString() + " | " + row["TDSIT"].ToString()                                   //14
                    + " | " + row["LIC"].ToString() + " | " + row["SubOther"].ToString() + " | " + row["TotalLess"].ToString() + " | " + row["NetSal"].ToString()                         //18
                    + " | " + row["SalaryType"].ToString() + " | " + row["StaffSalaryId"].ToString()                                                                                    //20
                    + " | " + row["EL"].ToString() + " | " + row["CL"].ToString() + " | " + row["ML"].ToString()                                                                      //23
                    + " | " + row["SL"].ToString() + " | " + row["DL"].ToString() + " | " + row["OL"].ToString()                                                                          //26
                    + " | " + row["TotalLeave"].ToString());                                                                        
                    
                }
                else
                {
                    // Female
                    if (row["MarritalStatus"].ToString() == "1")
                    {
                        // Married
                     //   FullName = "MRS. " + row["Name"].ToString().ToUpper();
                        FullName =  row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["AnumSalary"].ToString() + " | " + row["Basic"].ToString() + " | " + row["HRA"].ToString() + " | " + row["Conveyance"].ToString()  //4
                      + " | " + row["Special"].ToString() + " | " + row["Travel"].ToString() + " | " + row["Medical"].ToString() + " | "
                      + row["Phone"].ToString() + " | " + row["AddOther"].ToString() + " | " + row["GrossSalary"].ToString()                                                                //10
                      + " | " + row["PF"].ToString() + " | " + row["ESI"].ToString() + " | " + row["ProTax"].ToString() + " | " + row["TDSIT"].ToString()                                   //14
                      + " | " + row["LIC"].ToString() + " | " + row["SubOther"].ToString() + " | " + row["TotalLess"].ToString() + " | " + row["NetSal"].ToString()                         //18
                      + " | " + row["SalaryType"].ToString() + " | " + row["StaffSalaryId"].ToString()                                                                                    //20
                      + " | " + row["EL"].ToString() + " | " + row["CL"].ToString() + " | " + row["ML"].ToString()                                                                      //23
                      + " | " + row["SL"].ToString() + " | " + row["DL"].ToString() + " | " + row["OL"].ToString()                                                                          //26
                      + " | " + row["TotalLeave"].ToString());                                                                        
                    }
                    else
                    {
                        // Unmarried
                      //  FullName = "MISS. " + row["Name"].ToString().ToUpper();
                        FullName =  row["Name"].ToString().ToUpper();
                        ilist.Add(FullName + " | " + row["AnumSalary"].ToString() + " | " + row["Basic"].ToString() + " | " + row["HRA"].ToString() + " | " + row["Conveyance"].ToString()  //4
                     + " | " + row["Special"].ToString() + " | " + row["Travel"].ToString() + " | " + row["Medical"].ToString() + " | "
                     + row["Phone"].ToString() + " | " + row["AddOther"].ToString() + " | " + row["GrossSalary"].ToString()                                                                //10
                     + " | " + row["PF"].ToString() + " | " + row["ESI"].ToString() + " | " + row["ProTax"].ToString() + " | " + row["TDSIT"].ToString()                                   //14
                     + " | " + row["LIC"].ToString() + " | " + row["SubOther"].ToString() + " | " + row["TotalLess"].ToString() + " | " + row["NetSal"].ToString()                         //18
                     + " | " + row["SalaryType"].ToString() + " | " + row["StaffSalaryId"].ToString()                                                                                    //20
                     + " | " + row["EL"].ToString() + " | " + row["CL"].ToString() + " | " + row["ML"].ToString()                                                                      //23
                     + " | " + row["SL"].ToString() + " | " + row["DL"].ToString() + " | " + row["OL"].ToString()                                                                          //26
                     + " | " + row["TotalLeave"].ToString());                                                                        
                    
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
    public static List<BusinessEntities> DisplayStaffSalary()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        try
        {
            qry = string.Format(@"select distinct StaffSalaryId,isnull(convert(varchar,a.Created_On,103),'')StaffSalaryDate,isnull(upper(a.name),'-')staffname,isnull(upper(a.post),'-')staffpost,
AnumSalary,isnull(totalleave,0)totalleave
from tbl_HRStaffSalary as a left outer join tbl_HRStaffnew as b on b.Staff_ID=a.StaffSalaryId  
left outer join tbl_HRLeave  c on c.StaffID=a.StaffSalaryId  and b.Staff_ID=c.Staffid");
            dt = operation.GetTable4Command(qry);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Applicant = Convert.ToString(dt.Rows[i]["StaffSalaryId"]);
                    business.Date = Convert.ToString(dt.Rows[i]["StaffSalaryDate"]);
                    business.Name = Convert.ToString(dt.Rows[i]["staffname"]);
                    business.BirthDate = Convert.ToString(dt.Rows[i]["staffpost"]);
                    business.GroupDescription = Convert.ToString(dt.Rows[i]["AnumSalary"]);
                    business.totalbounce = Convert.ToInt32(dt.Rows[i]["totalleave"]);                  
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;        

    }
    [WebMethod]
    public static string Editmoti(string staffId)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select StaffSalaryId,a.Name,a.post,AnumSalary,Basic,HRA, Conveyance,Special,Phone,AddOther,GrossSalary,PF,ESI,
ProTax,TDSIT,LIC,SubOther,TotalLess,NetSal,EL,CL,SL,DL,OL,TotalLeave from tbl_HRStaffSalary as a
left outer join tbl_hrstaffnew as b on  b.Staff_ID=a.StaffSalaryId and  isnull(iscancelled,0)!=1 
left outer join tbl_HRLeave as c on a.StaffSalaryId=c.StaffID where  a.StaffSalaryId='{0}' and isnull(isActive,0)=0", staffId);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }   
}