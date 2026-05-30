using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Net;

public partial class MasterPage_Default : System.Web.UI.Page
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
            string version = myCookie["version"].ToString();            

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
            HttpContext.Current.Session["version"] = version;
        }

        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //else
        //{
            if (!IsPostBack)
            {
                if (Request.QueryString["menuid"] != null)
                {

                    if (ClientScript.IsStartupScriptRegistered("Ispostback") == false)
                        ClientScript.RegisterStartupScript(GetType(), "Ispostback", "javascript:onclickMenu(" + Convert.ToString(Request.QueryString["menuid"]) + ");", true);
                }
            }
        //}
    }
    [WebMethod]
    public static object GetMenuAccessDetails11()
    {
        OperationClass operation = new OperationClass();
        try
        {
            List<List<MenuItem>> menuTree1 = new List<List<MenuItem>>();
            string[] AruName = { "@UserID", "@UserName" };
            object[] AruVal = { Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToString(HttpContext.Current.Session["UserName"]).ToLower() };
            DataTable dt = operation.Arvind_Returndt("GetAllAccessMenu1", AruName, AruVal);
            for (int i = 0; i < 2; i++)
            {
                List<MenuItem> allMenus = dt.AsEnumerable()
                     .Where(row => row.Field<int>("TopBot") == i)
     .Select(row => new MenuItem
     {
         Menu_ID = row.Field<int>("Menu_ID"),
         Menu_Name = row.Field<string>("Menu_Name"),
         Url = row.Field<string>("Url"),
         Color = row.Field<string>("Color"),
         Parent_Menu_Id = row.Field<int>("parent_Menu_Id"),
         Srno = row.Field<int>("TopBot")
     })
     .ToList();

                List<MenuItem> menuTree = new List<MenuItem>();

                foreach (var menu in allMenus)
                {
                    if (menu.Parent_Menu_Id == 0)
                    {
                        BuildChildren(menu, allMenus);
                        menuTree.Add(menu);
                    }
                }
                menuTree1.Add(menuTree);
            }

            return new { menuTree = menuTree1 };
        }
        catch (Exception ex)
        {
        }
        return null;
    }

    static void BuildChildren(MenuItem parent, List<MenuItem> allMenus)
    {
        var children = allMenus
            .Where(m => m.Parent_Menu_Id == parent.Menu_ID)
            .ToList();

        foreach (var child in children)
        {
            BuildChildren(child, allMenus);
            parent.Children.Add(child);
        }
    }
    [WebMethod]
    public static List<string> GetBatchCode()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,class FROM tblbatchmaster where acadmic_year={0} order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]));

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string CheckMenuAccessData(string GroupName, string UserName, string URL, string UserID)
    {
        string strResult = "";

        OperationClass operation = new OperationClass();
        try
        {           
            string checkip = "";
            string strHostName = "";
            strHostName = System.Net.Dns.GetHostName();
            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
            IPAddress[] addr = ipEntry.AddressList;
            checkip = addr[1].ToString();
            string[] AruName = { "@GroupName", "@UserName", "@url", "@UserId", "@HostName", "@IPaddress" };
            object[] AruValue = { GroupName, UserName.ToLower(), URL, UserID, strHostName, checkip };
            DataTable dt = operation.GetTable("Arvind_CheckAllaccessDetails", AruName, AruValue);
            strResult = operation.ConvertDataTableTojSonString(dt);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }


    [WebMethod]
    public static List<string> GetBatchCodewithDetails()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,class,upper(Division) Division,Total_Fee,isnull(Current_Strength,0) Current_Strength,Max_student_Class FROM tblbatchmaster where acadmic_year={0} order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" + Convert.ToString(rows["Batch_for"]) + "|" + Convert.ToString(rows["class"]) + "|" + Convert.ToString(rows["division"]) + "|" + Convert.ToString(rows["total_fee"]) + "|" + Convert.ToString(rows["Current_Strength"]) + "|" + Convert.ToString(rows["Max_student_Class"]));

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodewithBatchFor()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,class,UPPER(Batch_For) Batch_For,UPPER(division) division,acadmic_year FROM tblbatchmaster where  acadmic_year={0} order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["class"]) + " | " + Convert.ToString(rows["division"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodewithBatchForNew(string Class)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,class,UPPER(Batch_For) Batch_For,UPPER(division) division,acadmic_year FROM tblbatchmaster where  acadmic_year={0} and class in ({1}) order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), Class);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["class"]) + " | " + Convert.ToString(rows["division"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCode(Int32 isCondition)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a order by student_code");
            else if (isCondition == 2)
            {
                // selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,c.Gr_Number,c.roll_number,a.batch_id,b.batch_for,batchCode from tbladmissionfeemaster a ,tblbatchmaster b,tblstudentmaster c where a.batch_id=b.batch_id and a.acadmic_year={0} order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 3)
            {
                // selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,c.Gr_Number,c.roll_number,a.batch_id,b.batch_for,batchCode from tbladmissionfeemaster a ,tblbatchmaster b,tblstudentmaster c where a.batch_id=b.batch_id and a.acadmic_year={0} order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a order by student_code");
            }
            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and ispending=1 and a.acadmic_year={0}  and lower(applicant_type)!='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper());
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCodeonEnterstudentcode(Int32 isCondition, string studentcode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a order by student_code");
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,a.class_Name from  tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%' or rtrim(ltrim(a.applicant_type)) like '%{1}%') and batch_for=class_name order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a,tbladmissionfeemaster b where convert(varchar,a.student_code) =applicant_type and lower(applicant_type) != 'new' and lower(a.surname) like '%{0}%' order by student_code", studentcode);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(ispending,0)=1 and (lower(surname) like '%{1}%' or lower(a.gr_number like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 5)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and isnull(ispending,0)=1 and (lower(surname) like '%{1}%' or lower(a.gr_number like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 6)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}   and (lower(surname) like '%{1}%' or lower(a.gr_number like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(ispending,0)=1  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper());
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["class_Name"]).ToUpper());
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper());
                    else if (isCondition == 7)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCodeonEnterstudentcodewithBatchcode(Int32 isCondition, string studentcode, string batchid)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a order by student_code");
            else if (isCondition == 2)
            {
                // selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,c.Gr_Number,c.roll_number,a.batch_id,b.batch_for,batchCode from tbladmissionfeemaster a ,tblbatchmaster b,tblstudentmaster c where a.batch_id=b.batch_id and a.acadmic_year={0} order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from  tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' and (lower(surname) like '%{1}%' or lower(a.gr_number like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }
            else if (isCondition == 3)
            {
                // selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,c.Gr_Number,c.roll_number,a.batch_id,b.batch_for,batchCode from tbladmissionfeemaster a ,tblbatchmaster b,tblstudentmaster c where a.batch_id=b.batch_id and a.acadmic_year={0} order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select Student_Code,a.SurName,a.Name,a.Father_Name,a.Gr_Number,a.roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a,tbladmissionfeemaster b where convert(varchar,a.student_code) =applicant_type and lower(applicant_type) != 'new' and lower(a.surname) like '%{0}%' or lower(a.gr_number like '%{1}%' and batch_id={1} and a.acadmic_year={2} order by student_code", studentcode, batchid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(ispending,0)=1 and (lower(surname) like '%{1}%' or lower(a.gr_number like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode);
            }

            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0}  and lower(applicant_type)!='new' and isnull(ispending,0)=1  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper());
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCodeWithRailway(string studentcode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";

            selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Rail_Local,Rail_Native from tblstudentmaster a where lower(surname) like '%{0}%'  order by student_code", studentcode);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Rail_Local"]).ToUpper() + "  |  " + Convert.ToString(rows["Rail_Native"]).ToUpper());
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetFormNumber(Int32 isCondition, string FormNo)
    
{
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct UPPER(Form_Number) Form_Number FROM tbladmissionfeemaster where lower(rtrim(ltrim(Form_Number))) like '%{1}%' {0}", isCondition == 1 ? " and isnull(iscancelled,0)=0 and lower(rtrim(ltrim(Form_Number))) not in (select distinct lower(rtrim(ltrim(Form_Number))) from tblstudentmaster) and acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) : " and  isnull(iscancelled,0)=0 and acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]), FormNo);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Form_Number"]));

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSchoolCode(string SchoolName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct schoolCode,SchoolName,GovIndexNo,address,contact_no FROM tblschoolmaster where lower(SchoolName) like '{0}%' order by SchoolName", SchoolName);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["GovIndexNo"]).ToUpper() + "  |  " + Convert.ToString(rows["SchoolName"]).ToUpper() + "  |  " + Convert.ToString(rows["schoolCode"]).ToUpper() + "  |  " + Convert.ToString(rows["Address"]).ToUpper() + " | " + Convert.ToString(rows["contact_no"]));

            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCode()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]));

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetSubjectCodewithbatchid(string batch)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster where acadmic_year={0} and batchcode='{1}' order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]));

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

//    [WebMethod]
//    public static List<string> GetSubjectCodewithbatchidsemester(string batch, string semester, string strclass)
//        {
//        List<string> ilist = new List<string>();
//        OperationClass opration = new OperationClass();
//        try
//        {
//            string selectstatment = "";
//            if (semester != "")
//                selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster a,
//            tblbatchmaster b where a.acadmic_year={0} and b.batchcode='{1}' and semester={2} and class_name=ltrim(rtrim('{3}')) 
//and a.batchcode=b.batchcode and ltrim(rtrim(batch_for))=ltrim(rtrim(class_name)) order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, semester, strclass);
//            else
//                selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster, tblbatchmaster b where a.acadmic_year={0} and batchcode='{1}' and class_id=ltrim(rtrim({2})) and a.batch_id=b.batch_id and ltrim(rtrim(batch_for))=ltrim(rtrim(class_id)) order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, strclass);

//            DataTable dt = opration.GetTable4Command(selectstatment);
//            if (dt.Rows.Count > 0)
//            {
//                foreach (DataRow rows in dt.Rows)
//                    ilist.Add(Convert.ToString(rows["SubjectCode"]) + " | " + Convert.ToString(rows["title"]));

//            }

//        }
//        catch (Exception ex)
//        {
//        }
//        return ilist;
//    }
    [WebMethod]
    public static List<BusinessEntities> GetSubjectCodewithbatchidsemester(string batch, string semester, string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (semester != "")
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster a,
            tblbatchmaster b where a.acadmic_year={0} and b.batchcode='{1}' and semester={2} and class_name=ltrim(rtrim('{3}')) 
and a.batchcode=b.batchcode and ltrim(rtrim(batch_for))=ltrim(rtrim(class_name))", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, semester, strclass);
            else
                selectstatment = string.Format(@"SELECT distinct SubjectCode,title FROM tblcoursemaster, tblbatchmaster b where a.acadmic_year={0} and batchcode='{1}' and class_id=ltrim(rtrim({2})) and a.batch_id=b.batch_id and ltrim(rtrim(batch_for))=ltrim(rtrim(class_id)) order by SubjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), batch, strclass);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Title = Convert.ToString(rows["Title"]).ToUpper();
                    business.Code = Convert.ToString(rows["subjectCode"]);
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
    public static List<string> GetBoardCode(string BoardName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT BoardName,BoardCode,code,Address FROM tblboardmaster where lower(BoardName) like '%{0}%' order by BoardName", BoardName);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BoardCode"]).ToUpper() + "  |  " + Convert.ToString(rows["BoardName"]).ToUpper() + "  |  " + Convert.ToString(rows["code"]).ToUpper() + "|" + Convert.ToString(rows["Address"]).ToUpper());

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExams()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT * from tblexammaster");
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["exam_ID"]);
                    business.Exam = Convert.ToString(rows["Exam"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAcadmicYear()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select companycode,acadmicyear,Isselected from tblcompanymaster");
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(rows["companycode"]);
                    business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                    business.Isselected = Convert.ToBoolean(rows["Isselected"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCode_New(Int32 isCondition)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 0)
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number from tblstudentmaster a order by student_code");
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0} and lower(applicant_type)!='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a order by student_code");
            }
            else
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and ispending=1 and a.acadmic_year={0}  and lower(applicant_type)!='new' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetStudentCode_Newwithstudencode(Int32 isCondition, string surname)
   {     
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (isCondition == 0)
            {
                //selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,Form_Number from tblstudentmaster a where (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%' or  rtrim(ltrim(a.name)) like '%{0}%') and student_code in(select convert(int,applicant_type) from tbladmissionfeemaster where lower(applicant_type)!='new') order by a.surname", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.Form_Number,Batch_Code,Class_name,Division from tblstudentmaster a, tbladmissionfeemaster b where (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%' or  rtrim(ltrim(a.name)) like '%{0}%')  and convert(varchar,a.Student_Code)=b.Applicant_type and convert(varchar,student_code) in(select applicant_type from tbladmissionfeemaster where lower(applicant_type)!='new')  and b.Batch_code in ({2}) order by a.surname", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
            }
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0} and a.Batch_code in ({2}) and lower(applicant_type)!='new' and lower(a.surname) like '%{1}%' or lower(a.gr_number) like '%{1}%'  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select Student_Code,SurName,Name,Father_Name,Gr_Number,roll_number,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number from tblstudentmaster a where lower(surname) like '%{0}%' order by student_code", surname);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
batch_Code,a.Gr_Number,class_name,a.roll_number,Balance_fee from tblbatchmaster c, tbladmissionfeemaster a where (ltrim(rtrim(a.class_name)))=(ltrim(rtrim(c.batch_for))) and 
upper(ltrim(rtrim(a.batch_code)))=upper(ltrim(rtrim(c.batchcode))) and a.acadmic_year={0} and a.Batch_code in ({2}) and lower(applicant_type)!='new' and isnull(a.iscancelled,0)=0
and  lower(a.applicant_type) like '%{1}%' or lower(a.surname) like '%{1}%'  order by Applicant_Type", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and a.Batch_code in ({2}) and (lower(surname) like '%{1}%' or lower(a.gr_number like '%{1}%')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname,BatchCodeList);
            }
            else if (isCondition == 8)
            {
                selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id,Batch_for from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and a.Batch_code in ({2}) and 
rtrim(ltrim(lower(a.applicant_type)))!='new' and (lower(a.surname) like '%{1}%' or lower(a.gr_number like '%{1}%') 
order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname,BatchCodeList);
            }
            else if (isCondition == 9)
            {
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,Class,
batchCode from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c,tblclassmaster d where b.batch_id=c.batch_id and 
convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(b.gr_number)) 
like '%{0}%') and Ispassed =1  and b.acadmic_year=({1}-1)  and b.class_id=d.class_id and isnull(iscancelled,0)=0  and b.Batch_code in ({2})
order by a.surname,a.name", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
            }
            else if (isCondition == 10)
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,
b.roll_number,b.Class_name,b.batch_Code,division,b.acadmic_year from tblstudentmaster a,
tbladmissionfeemaster b,tblbatchmaster c where convert(varchar,b.batch_code) 
=convert(varchar,c.batchcode)  and convert(varchar,student_code)=applicant_type and 
(rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(b.Applicant_type)) like '%{0}%' or rtrim(ltrim(b.gr_number)) like '%{0}%') and (b.acadmic_year={1} OR 
b.acadmic_year={1}-1) and isnull(iscancelled,0)=0 
and b.acadmic_year={1} and b.Batch_code in ({2})
order by b.acadmic_year desc", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
            else if (isCondition == 11)
            {
                selectstatment = string.Format(@"select distinct a.Receipt_no, b.SurName,b.Name,b.Father_Name,a.class_id,a.dance_fee,
a.batch_code,a.division,b.no_month_fees,a.applicant_no,a.Roll_number from tblfeemaster a,tbladmissionfeemaster b,tblbatchmaster c where a.acadmic_year={0} and
convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and
a.receipt_no!=b.receipt_no and a.class_id=b.class_name and a.applicant_no=b.applicant_type and a.receipt_no='{1}' and fee_type=10 and b.applicant_type !='NEW'  and b.Batch_code in ({2})
order by a.Receipt_no, b.SurName,b.Name,b.Father_Name,a.class_id,a.dance_fee,a.batch_code", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
            }
            else if (isCondition == 12)
            {
                selectstatment = string.Format(@"select distinct a.Receipt_no,class_Name, b.SurName,b.Name,b.Father_Name,batchCode,a.batch_code from tblfeemaster a,tbladmissionfeemaster b,
tblbatchmaster c where convert(varchar,a.batch_code) 
=convert(varchar,c.batchcode)  and b.applicant_type=a.applicant_no and a.roll_number=b.roll_number and a.acadmic_year={0} and (a.receipt_no='{1}' or 
rtrim(ltrim(a.gr_number)) like '%{1}%') and fee_type=3 and b.applicant_type !='new' and b.Batch_code in ({2}) order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
            }
            else if (isCondition == 13)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id 
from tblfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%') and fee_type=4 and a.Batch_code in ({2}) order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname,BatchCodeList);
            }
            else

                if (isCondition == 14)
                {
                    selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%' or rtrim(ltrim(a.receipt_no)) like '%{1}%') and 
((lower(admission_type)!='new' or lower(admission_type)='new')) and isnull(iscancelled,0)=0 and a.acadmic_year=c.acadmic_year and a.Batch_code in ({2})
order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
                }
                else if (isCondition == 15)
                {
                    //used in renew admission entry
                    selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,a.batch_id 
from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) like '%{1}%' 
or rtrim(ltrim(a.gr_number)) like '%{1}%') and lower(admission_type)='rewnew' and a.Batch_code in ({2}) order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname,BatchCodeList);
                }
                else if (isCondition == 16)
                {
                    selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batchcode 
from tblbatchmaster c, tbladmissionfeemaster a 
where a.batch_code=c.batchcode and c.batch_for=a.class_name and isnull(a.iscancelled,0)=0 and a.acadmic_year={0} and a.Batch_code in ({2}) and lower(applicant_type)!='new' and (rtrim(ltrim(lower(a.surname))) like '%{1}%' or rtrim(ltrim(a.applicant_type)) like '%{1}%') order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname,BatchCodeList);
                }
                else if (isCondition == 17)
                {
                    selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from
tblbatchmaster c, tbladmissionfeemaster a where a.batch_id=c.batch_id and a.acadmic_year={0} and a.Batch_code in ({2}) and lower(applicant_type)!='new' 
and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.gr_number)) like '%{1}%') and lower(admission_type)='renew'
order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
                }
                else if (isCondition == 18)
                {
                    selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id from tblfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) like '{1}%' or 
rtrim(ltrim(a.gr_number)) like '%{1}%') and fee_type=5 and a.Batch_code in ({2}) order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
                }
                else if (isCondition == 19)
                {
                    selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id from tblfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) like '%{1}%'
or rtrim(ltrim(a.gr_number)) like '%{1}%') and fee_type=6 and a.Batch_code in ({2}) order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname,BatchCodeList);
                }
                else if (isCondition == 20)
                {
                    selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_id from 
tblbatchmaster c, tbladmissionfeemaster a where c.batchcode=a.batch_code and c.batch_for=a.class_name and a.acadmic_year={0} and a.Batch_code in ({2}) 
and (rtrim(ltrim(lower(a.surname))) like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
                }
                else if (isCondition == 21)
                {
                    selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id from tbladditionfee a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and a.Batch_code in ({2}) and 
(rtrim(ltrim(lower(a.surname))) like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%')  order by a.SurName", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname,BatchCodeList);
                }
                else if (isCondition == 22)
                {
                    selectstatment = string.Format(@"select Student_Code,b.SurName,b.Name,b.Father_Name,b.Gr_Number,b.roll_number 
from tblstudentmaster a,tbladmissionfeemaster b where (rtrim(ltrim(lower(b.surname))) like '%{0}%' or rtrim(ltrim(b.gr_number)) like '%{0}%') and 
convert(varchar,student_code)= applicant_type and isnull(iscancelled,0)=1 and ispassed=1  and b.Batch_code in ({2}) order by b.surname,b.name", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);

                }
                else if (isCondition == 23)
                {
                    selectstatment = string.Format(@"select distinct Receipt_no, a.SurName,a.Name,a.Father_Name,batchCode,
a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and a.Batch_code in ({2}) and 
(rtrim(ltrim(lower(a.surname))) like '%{0}%' or rtrim(ltrim(a.gr_number)) like '%{0}%') and lower(admission_type)='new'order  
by roll_number asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
                }
                else if (isCondition == 25)
                {
                    selectstatment = string.Format(@"select distinct a.Receipt_no, b.SurName,b.Name,b.Father_Name,a.class_id,a.dance_fee,
a.batch_code,a.division,b.no_month_fees,a.applicant_no,a.Roll_number from tblfeemaster a,tbladmissionfeemaster b,tblbatchmaster c where a.acadmic_year={0} and b.Batch_code in ({2}) and
convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and
a.receipt_no!=b.receipt_no and a.class_id=b.class_name and a.applicant_no=b.applicant_type and a.receipt_no='{1}' and fee_type=9 and b.applicant_type !='NEW' 
order by a.Receipt_no, b.SurName,b.Name,b.Father_Name,a.class_id,a.dance_fee,a.batch_code", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);
                }
                else if (isCondition == 24)
                    selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,
Class_name,b.batch_code,division from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode)    and convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or 
rtrim(ltrim(lower(a.Name))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%')  and b.acadmic_year={1} and isnull(iscancelled,0)=0 and batch_for=class_name and b.Batch_code in ({2}) order by student_code", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
                else if (isCondition == 31)
                    selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,
Class_name,b.batch_code,division from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode)    and convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or 
rtrim(ltrim(lower(a.Name))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%')  and b.acadmic_year={1} and isnull(iscancelled,0)=1 and batch_for=class_name and b.Batch_code in ({2}) order by student_code", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
                else
                    selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
batchCode,a.Gr_Number,Batch_for,a.roll_number,Balance_fee,convert(varchar,Due_Date,103) Due_Date,c.batch_code,class_name,
division from tblbatchmaster c, tbladmissionfeemaster a where convert(varchar,a.batch_code) =convert(varchar,c.batchcode)  and ispending=1 and a.acadmic_year={0} and a.Batch_code in ({2}) 
and lower(applicant_type)!='new' and lower(a.surname) like '%{1}%' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, BatchCodeList);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    if (isCondition == 0)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]) + "|" + Convert.ToString(rows["Form_Number"]) + "|" + Convert.ToString(rows["Batch_Code"]) + "|" + Convert.ToString(rows["Class_name"]) + "|" + Convert.ToString(rows["Division"])+"|"+Convert.ToString(rows["gr_Number"]));
                    else if (isCondition == 2)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 3)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Self_Moblie_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Mother_Mobile_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 4)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_Code"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 7)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 8)
                        ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper());
                    else if (isCondition == 9)
                    {
                        string ClassID = opration.ExecuteScalar4Command(string.Format(@"select class_id from tblclassmaster where acadmic_year={0} and class={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(rows["Class"])));
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + ClassID + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper());
                    }
                    else if (isCondition == 10)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + Convert.ToString(rows["Class_name"]) + "  |  " + Convert.ToString(rows["batch_Code"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["acadmic_year"]).ToUpper());
                    //(Convert.ToString(rows["batch_id"]).ToUpper() + "  |  "
                    else if (isCondition == 11)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_Code"]).ToUpper() + "  |  " + Convert.ToString(rows["Class_ID"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["dance_fee"]).ToUpper() + " | " + Convert.ToString(rows["no_month_fees"]).ToUpper() + " | " + Convert.ToString(rows["applicant_no"]).ToUpper());
                    else if (isCondition == 12)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_Code"]).ToUpper() + "  |  " + Convert.ToString(rows["Class_name"]).ToUpper());
                    else if (isCondition == 13)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 14)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper());
                    else if (isCondition == 15)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper());
                    else if (isCondition == 16)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 18)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 19)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 20)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 21)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 22)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]));
                    else if (isCondition == 23)
                        ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                    else if (isCondition == 24)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + Convert.ToString(rows["Class_name"]) + "  |  " +Convert.ToString(rows["batch_code"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());
                    else if (isCondition == 31)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + Convert.ToString(rows["Class_name"]) + "  |  " + Convert.ToString(rows["batch_code"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());
                    else
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["Class"]) + "  |  " + Convert.ToString(rows["Division"]));
                }
            }
        }
        
        catch (Exception EX)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["batchCode"]));

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetClassCodeOnKeyEnter(string ClassCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct Class_Name,UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,a.batch_Id,CLASS_ID,a.acadmic_year,Roman_Keyword,a.class FROM tblclassmaster a,tblbatchmaster  b where a.batch_id=b.batch_id and a.acadmic_year=1  and class_name like '%{1}%' order by a.batch_id", Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Class_Name"]) + "|" + Convert.ToString(rows["BatchCode"]) + "|" + Convert.ToString(rows["Batch_for"]) + "|" + Convert.ToString(rows["batch_id"]) + "|" + Convert.ToString(rows["CLASS_ID"]) + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper() + " | " + Convert.ToString(rows["Roman_Keyword"]).ToUpper() + " | " + Convert.ToString(rows["class"]).ToUpper());

            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnterWithClass(string BatchCode, string Class)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,class,UPPER(Batch_For) Batch_For,UPPER(division) division,acadmic_year  FROM tblbatchmaster where acadmic_year={0} and batchCode like '%{1}%' and class in ({2})order by class", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode.Trim(), Class);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " +
                        Convert.ToString(rows["Batch_For"]) + " | " +
                        Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["class"]) + " | " +
     Convert.ToString(rows["division"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());
            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnKeyEnterWithClassYear(string BatchCode, string Class, string Year)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct batch_id,UPPER(BatchCode) BatchCode,class,UPPER(Batch_For) Batch_For,UPPER(division) division,acadmic_year  FROM tblbatchmaster where acadmic_year={0} and batchCode like '%{1}%' and class in ({2})order by class", Convert.ToInt32(Year), BatchCode.Trim(), Class);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + " | " + Convert.ToString(rows["Batch_For"]) + " | " + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["class"]) + " | " + Convert.ToString(rows["division"]).ToUpper() + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());
            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

  
    [WebMethod]
    public static List<BusinessEntities> GetMenuAccessDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtmenudetails = null;                   
            string[] AruName = { "@UserID", "@UserName" };
            object[] AruVal = { Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToString(HttpContext.Current.Session["UserName"]).ToLower() };
            dtmenudetails = operation.Arvind_Returndt("Arvind_GetAllAccessMenu", AruName,AruVal);
            if (dtmenudetails.Rows.Count > 0)
            {
                foreach (DataRow rows in dtmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.MenuID = Convert.ToString(rows["Menu_ID"]);
                    bussiness.state = Convert.ToString(rows["condition"]);
                    bussiness.LicenseNo = Convert.ToString(rows["URL"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception)
        {
        }
        return ilist;
    }

    public static List<string> GetCompany_NamewithDetails()
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT distinct CompanyExpense_Code,UPPER(CompanyExpense_Name) CompanyExpense_Name,UPPER(CompanyExpense_Address)CompanyExpense_Address,UPPER(Job_Of_Company)Job_Of_Company,CompanyExpense_PhoneNo,CompanyExpense_FaxNo,CompanyExpense_EmailID,UPPER(ServiceTax_RegNo)ServiceTax_RegNo,UPPER(Proprieter_Name)Proprieter_Name,UPPER(Proprieter_Address)Proprieter_Address,Proprieter_MobileNo,Proprieter_EmailID,Is_Cancel_Company FROM tblCompanyExpenseMaster where Acadamic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["CompanyExpense_Code"]) + "|" + Convert.ToString(rows["CompanyExpense_Name"]) + "|" + Convert.ToString(rows["CompanyExpense_Address"]) + "|" + Convert.ToString(rows["Job_Of_Company"]) + "|" + Convert.ToString(rows["CompanyExpense_PhoneNo"]) + "|" + Convert.ToString(rows["CompanyExpense_FaxNo"]) + "|" + Convert.ToString(rows["CompanyExpense_EmailID"]) + "|" + Convert.ToString(rows["ServiceTax_RegNo"]) + "|" + Convert.ToString(rows["Proprieter_Name"]) + "|" + Convert.ToString(rows["Proprieter_Address"]) + "|" + Convert.ToString(rows["Proprieter_MobileNo"]) + "|" + Convert.ToString(rows["Proprieter_EmailID"]) + "|" + Convert.ToInt32(rows["Is_Cancel_Company"]));

            }

        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAllMenus()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dtmenudetails = null;

            dtmenudetails = operation.GetTable4Command(string.Format(@"SELECT Menu_ID,Parent_Menu_ID  FROM   menu_master    
order by Menu_ID"));

            //  dtmenudetails = operation.GetTable4Command(string.Format(@"SELECT Menu_ID,Parent_Menu_ID  FROM   Menu_master  where Parent_Menu_ID={0} order by Menu_ID"));
            if (dtmenudetails.Rows.Count > 0)
            {
                //Add values to list
                foreach (DataRow rows in dtmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    // bussiness.MenuID = Convert.ToString(rows["Menu_ID"]);
                    bussiness.ParentID = Convert.ToString(rows["Menu_ID"]);
                    // bussiness.GroupName = Convert.ToString(HttpContext.Current.Session["GroupName"]);
                    //add to list
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

 
    [WebMethod]
    public static List<string> GetstudentCodeByBatch(string surname, string Batch)
    {
        List<string> ilist = new List<string>(); string condition = "", selectstatment="";
        OperationClass opration = new OperationClass();
        try
        {

             selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,class_name,Division from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%' or rtrim(ltrim(a.name)) like '%{1}%'
 or rtrim(ltrim(a.applicant_type)) = '{1}') and a.batch_Code='{2}' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, Batch);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["class_name"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetstudentCodeByClassOnEnter(string surname, string Class)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,Division,class_name from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and rtrim(ltrim(lower(a.applicant_type)))!='new' and (lower(a.Applicant_type) like '%{1}%') and a.class_name='{2}' order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname, Class);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.StudentCode = Convert.ToString(rows["Applicant_type"]);
                    business.SurName = Convert.ToString(rows["SurName"]).ToUpper();
                    business.Name = Convert.ToString(rows["Name"]).ToUpper();
                    business.FatherName = Convert.ToString(rows["Father_Name"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchCode"]).ToUpper();
                    //business.BatchID = Convert.ToInt32(rows["batch_id"]);
                    //business.BatchFor = Convert.ToString(rows["Batch_for"]).ToUpper();
                    business.Division = Convert.ToString(rows["Division"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_name"]);

                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
       }

    [WebMethod]
    public static List<BusinessEntities> GetClass(string Batch_ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select class_id,Class_Name from tblclassmaster where batch_id={0} and acadmic_year={1}", Batch_ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);

                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetClasswithBatchCode(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select class_id,Class_Name,batch_id from tblclassmaster where batch_id 
in(select distinct batch_id from tblbatchmaster where lower(batchcode)=lower('{0}') and acadmic_year={1}) and acadmic_year={1}",
  BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.BatchID = Convert.ToInt32(rows["batch_id"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetClasswithBatchCodeyear(string BatchCode, string year)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select class_id,Class_Name,batch_id from tblclassmaster where batch_id in(select distinct batch_id from tblbatchmaster where lower(batchcode)=lower('{0}') and acadmic_year={1}) and acadmic_year={1}", BatchCode, Convert.ToInt32(year));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.BatchID = Convert.ToInt32(rows["batch_id"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchCode_withClass(string classid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT UPPER(BatchCode) BatchCode, Batch_ID,Batch_For FROM tblbatchmaster where acadmic_year={0} and batch_id in   
(select distinct(batch_id) from tblclassmaster where class in({1}) and  acadmic_year={0}) ", Convert.ToInt32(HttpContext.Current.Session["Year"]), classid);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BatchID = Convert.ToInt32(rows["Batch_ID"]);
                    business.BatchCode = Convert.ToString(rows["BatchCode"]);
                    business.BatchFor = Convert.ToString(rows["Batch_for"]);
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
    public static List<BusinessEntities> GetBatchCode_withClassandyear(string classid, string year)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"SELECT UPPER(BatchCode) BatchCode, Batch_ID,Batch_For FROM tblbatchmaster where acadmic_year={0} and batch_id=
(select distinct(batch_id) from tblclassmaster where class in({1}) and  acadmic_year={0}) ", Convert.ToInt32(year), classid);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BatchID = Convert.ToInt32(rows["Batch_ID"]);
                    business.BatchCode = Convert.ToString(rows["BatchCode"]);
                    business.BatchFor = Convert.ToString(rows["Batch_for"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetCategory(string Category)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Category_Name,Description,BookCategoryID from tblbookcategorymaster where ltrim(lower(Category_Name)) like '%{0}%' order by Category_Name", Category);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Category_Name"]) + "  |  " + Convert.ToString(rows["Description"]).ToUpper() + "  |  " + Convert.ToString(rows["BookCategoryID"]).ToUpper());
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBooks(string BookName)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookCode,BookTitle,ISBN,Publish_Year,ID from tblbookmaster where ltrim(lower(BookTitle)) like '%{0}%'  order by BookTitle", BookName);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["BookCode"]) + "  |  " + Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " + Convert.ToString(rows["ISBN"]).ToUpper() + "  |  " + Convert.ToString(rows["Publish_Year"]).ToUpper() + "  |  " + Convert.ToString(rows["ID"]).ToUpper());
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetAuthor(string Author)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Author,BookCode,BookTitle,ISBN,Publish_Year,ID from tblbookmaster where ltrim(lower(Author)) like '%{0}%'  order by BookTitle", Author);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Author"]) + "  |  " + Convert.ToString(rows["BookCode"]) + "  |  " + Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " + Convert.ToString(rows["ISBN"]).ToUpper() + "  |  " + Convert.ToString(rows["Publish_Year"]).ToUpper() + "  |  " + Convert.ToString(rows["ID"]).ToUpper());
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetPublication(string Publication)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select publication,BookTitle,Publish_Year from tblbookmaster where ltrim(lower(publication)) like '%{0}%'  order by publication", Publication);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["publication"]) + "  |  " + Convert.ToString(rows["BookTitle"]));
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    //[WebMethod]
    //public static List<string> GetBookswithcategory(string BookName, string category)
    //{
    //    List<string> ilist = new List<string>();
    //    OperationClass opration = new OperationClass();
    //    try
    //    {
    //        string selectstatment = string.Format(@"select BookCode,BookTitle,ISBN,Publish_Year,ID,Author from tblbookmaster where ltrim(lower(BookTitle)) like '%{0}%' and category_id={1} order by BookTitle", BookName, category);

    //        DataTable dt = opration.GetTable4Command(selectstatment);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow rows in dt.Rows)
    //            {
    //                ilist.Add(Convert.ToString(rows["BookCode"]) + "  |  " + Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " + Convert.ToString(rows["ISBN"]).ToUpper() + "  |  " + Convert.ToString(rows["Publish_Year"]).ToUpper() + "  |  " + Convert.ToString(rows["author"]).ToUpper() + "  |  " + Convert.ToString(rows["ID"]).ToUpper());
    //            }
    //        }
    //    }
    //    catch (Exception)
    //    {
    //    }
    //    return ilist;
    //}

    [WebMethod]
    public static List<BusinessEntities> GetCategoryDetails()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select Category_Name,BookCategoryID from tblbookcategorymaster order by Category_Name");

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Category = Convert.ToString(rows["Category_Name"]);
                    bussiness.ID = Convert.ToInt32(rows["BookCategoryID"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> Getstudentforreceiptdetails(Int32 isCondition, string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            if (isCondition == 1)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%') and isnull(iscancelled,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 2)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%') and fee_type=2 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 3)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%') and fee_type=3 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 4)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%') and fee_type=4 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 5)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%') and fee_type=5 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 6)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%') and fee_type=6 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 7)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,a.batch_code
from tblfeemaster a,tblstudentmaster b,tblbatchmaster c where a.applicant_no=b.student_code and a.batch_code=c.batchcode and
a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%') and fee_type=7 order by a.batch_code", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 8)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%') and isnull(iscancelled,0)=1 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 9)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%'  or lower(a.gr_number) like '%{1}%') and isnull(IsTransfer,0)=0 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 10)
            {
                selectstatment = string.Format(@"select distinct Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tbladmissionfeemaster a,tblbatchmaster c where a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%'  or lower(a.gr_number) like '%{1}%') and isnull(IsTransfer,0)=1 order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            else if (isCondition == 11)
            {
                selectstatment = string.Format(@"select distinct entryno Receipt_no, SurName,Name,Father_Name,batchCode,a.batch_id from tblliabrarydetails a,tblstudentmaster b,tblbatchmaster c where a.student_code=b.student_code and a.batch_id=c.batch_id and a.acadmic_year={0} and (lower(surname) like '%{1}%' or lower(a.gr_number) like '%{1}%')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname);
            }
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Receipt_no"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper());
                }
            }
        }
        catch (Exception b)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string GetClasswithClassID(string classid)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct isnull(class,'') from tblclassmaster where acadmic_year={0} and class_id={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), classid);

            classid = opration.ExecuteScalar4Command(selectstatment);

        }
        catch (Exception)
        {
            classid = "";
        }
        return classid;
    }

    [WebMethod]
    public static List<BusinessEntities> GetFeetypewithClass(string classid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select upper('Admission Fees') feetype union all select upper('Computer Fees') feetype 
union all select upper('term Fees') feetype union all select upper('Uniform Fees') feetype union all select upper('Book Fees') feetype 
union all select upper('Additional Fees') feetype union all select upper('Tuition Fees') feetype union all select upper('Dance Fees') feetype 
union all select upper('Bus Fees') feetype union all select upper('Exam Fees') feetype union all select upper('Other Fees') feetype ", 
                                                 Convert.ToInt32(HttpContext.Current.Session["Year"]), classid);
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Remarks = Convert.ToString(rows["feetype"]);
                    ilist.Add(business);
                }

            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetBatchCodeOnkeyupwithyear(string BatchCode, string year)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            #region
            //string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,Total_Fee,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year FROM tblbatchmaster where acadmic_year={0} and batchCode like '%{1}%' order by batch_id", Convert.ToInt32(year), BatchCode.Trim());
            #endregion
            string selectstatment = string.Format(@"SELECT distinct UPPER(BatchCode) BatchCode,UPPER(Batch_for) Batch_for,Total_Fee,isnull(Current_Strength,0) Current_Strength,Max_student_Class,batch_Id,acadmic_year FROM tblbatchmaster where acadmic_year={0} and batchCode like '%{1}%' order by seqence_no", Convert.ToInt32(year), BatchCode.Trim());
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchCode"]) + "|" + Convert.ToString(rows["Batch_for"]) + "|" + Convert.ToString(rows["total_fee"]) + "|" + Convert.ToString(rows["Current_Strength"]) + "|" + Convert.ToString(rows["Max_student_Class"]) + "|" + Convert.ToString(rows["batch_id"]) + " | " + Convert.ToString(rows["acadmic_year"]).ToUpper());

            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            #region
            //            string sql = string.Format(@"select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}   order by 
            //case when Batch_for ='v' then 1
            //when Batch_for ='vi' then 2
            //when Batch_for ='vii' then 3
            //when Batch_for ='viii' then 4
            //when Batch_for ='ix' then 5
            //when Batch_for ='x' then 6
            //end", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            #endregion
            string sql = string.Format(@"select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1}   order by seqence_no", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> GetStandardexam(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string sql = string.Format("select Batch_for from tblBatchmaster where upper(BatchCode) = '{0}' and acadmic_year={1} order by seqence_no", BatchCode.Trim().ToUpper(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Batch_for"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }

    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            //batchcode = "SECONDARY";
            //classname = "X";

            string selectstatment = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo, string previousmonth, string currentmonth, string val)
    {


        try
        {
            OperationClass operationclass = new OperationClass();
            string Month = "";
            if (val == "2")
            {

                Int32 intMonth = Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + Convert.ToInt32(currentmonth == "" ? "0" : currentmonth);
                if (intMonth <= 6)
                {
                    Month = operationclass.GetMonth(Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6);
                    if (((Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6) + (Convert.ToInt32(Convert.ToString(currentmonth) == "" ? "0" : Convert.ToString(currentmonth)) - 1)) != Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6)
                        Month = Month + "-" + operationclass.GetMonth(Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6 + Convert.ToInt32(currentmonth == "0" ? "0" : currentmonth) - 1);
                }
                else
                {
                    intMonth = Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6;
                    if (intMonth <= 6)
                    {
                        Month = operationclass.GetMonth(Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6);
                        if (((Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6) + (Convert.ToInt32(Convert.ToString(currentmonth) == "" ? "0" : Convert.ToString(currentmonth)) - 1)) != Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6)
                            Month = Month + "-" + operationclass.GetMonth(Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6 + Convert.ToInt32(Convert.ToString(currentmonth) == "" ? "0" : Convert.ToString(currentmonth)) - 1);
                    }
                    else
                    {

                        int MonthNew = Convert.ToInt32(Convert.ToString(currentmonth) == "" ? "0" : Convert.ToString(currentmonth));
                        int m = (Convert.ToInt32(intMonth) - Convert.ToInt32(MonthNew));
                        Month = operationclass.GetMonth(m - 11);
                        for (int i = m + 1; i < MonthNew + m; i++)
                        {
                            if (i == (MonthNew + m) - 1)
                            {
                                if (i > 12)
                                    Month = Month + "-" + operationclass.GetMonth(i - 12);
                                else
                                    Month = Month + "-" + operationclass.GetMonth(i);

                            }
                        }


                        //for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        //{
                        //    if (i == (MonthNew + intMonth) - 1)
                        //    {
                        //        if (i > 12)
                        //            Month = Month + "-" + operationclass.GetMonth(i - 12);
                        //        else
                        //            Month = Month + "-" + operationclass.GetMonth(i);

                        //    }
                        //}
                    }
                }
            }
            else
            {

                Int32 intMonth = Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + Convert.ToInt32(currentmonth == "" ? "0" : currentmonth);
                if (intMonth <= 6)
                {
                    Month = operationclass.GetMonth(Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6);
                    if (((Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6) + (Convert.ToInt32(Convert.ToString(currentmonth) == "" ? "0" : Convert.ToString(currentmonth)) - 1)) != Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6)
                        Month = Month + "-" + operationclass.GetMonth(Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6 + Convert.ToInt32(currentmonth == "0" ? "0" : currentmonth) - 1);
                }
                else
                {
                    intMonth = Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6;
                    if (intMonth <= 6)
                    {
                        Month = operationclass.GetMonth(Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6);
                        if (((Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6) + (Convert.ToInt32(Convert.ToString(currentmonth) == "" ? "0" : Convert.ToString(currentmonth)) - 1)) != Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6)
                            Month = Month + "-" + operationclass.GetMonth(Convert.ToInt32(previousmonth == "0" ? "0" : previousmonth) + 6 + Convert.ToInt32(Convert.ToString(currentmonth) == "" ? "0" : Convert.ToString(currentmonth)) - 1);
                    }
                    else
                    {
                        Month = operationclass.GetMonth(6);
                        int MonthNew = Convert.ToInt32(Convert.ToString(currentmonth) == "" ? "0" : Convert.ToString(currentmonth));
                        for (int i = intMonth + 1; i < MonthNew + intMonth; i++)
                        {
                            if (i == (MonthNew + intMonth) - 1)
                            {
                                if (i > 12)
                                    Month = Month + "-" + operationclass.GetMonth(i - 12);
                                else
                                    Month = Month + "-" + operationclass.GetMonth(i);
                            }
                        }
                    }
                }
            }
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,a.Roll_Number RollNumber,
upper(Name+' '+Father_Name+' '+SurName) as 'Name',case when isnull(a.Gr_Number,0)=0 then 'N.A' else a.Gr_Number end 'GRNumber',a.month_fee,
Applicant_no 'code', Receipt_Amount 'TotalFee',Receipt_Amount 'PaidFee',0 'Balance',convert(varchar,a.Created_On,103) date,
Roman_Keyword 'Class',0 Addmission_Fee ,0 Tuition_Fees,0 Term_Fee_I,a.term_fee_II Term_Fee_II,0 Computer_Fee,0 Other_Fee,g.address,
isnull(upper(c.Division),'') division,No_Month_Fees,case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,
convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,0 dance_fee,isnull(Branch,'') Branch from tblfeemaster a,tblbatchmaster b,tblcompanymaster g,
tblclassmaster c,tblstudentmaster d where applicant_no=student_code and convert(varchar,a.batch_code)=convert(varchar,b.batchcode) 
and ltrim(rtrim(a.Class_ID))=ltrim(rtrim(c.Class_Name)) and receipt_no={0}  
AND fee_type=9  and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            //HttpContext.Current.Session["FileName"] = operationclass.createTextFile(dt, "monthfeereceipt.txt", "Month Fees", Month);
            //HttpContext.Current.Session["FileName"] = operationclass.createTextFilemonthfee_inHtml(dt, "Month Fee Receipt", "Month Fees", Month);

        }

        catch (Exception m)
        {

            throw;
        }
    }

    [WebMethod]
    public static List<string> GetStudentDetails(string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct applicant_type,Surname+' '+Name+' '+father_name 'Name',class_name,division,roll_number
from tbladmissionfeemaster where lower(applicant_type)!='new' and (ltrim(rtrim(surname)) like '{1}%' or applicant_type like '{1}%') and isnull(iscancelled,0)=0 and acadmic_year={2}",
            Convert.ToInt32(HttpContext.Current.Session["Year"]), surname,Convert.ToInt32(HttpContext.Current.Session["year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["applicant_type"]) + "|" +
                              Convert.ToString(rows["Name"]) + "|" +
                              Convert.ToString(rows["class_name"]) + "|" +
                              Convert.ToString(rows["roll_number"])
                             );

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }

  
    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemastercourse(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'prim%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
             

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemastercourseexam(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {
            if (ID == "1")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'pre%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "2")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'prim%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "3")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'seco%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else if (ID == "4")
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'jr%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            else
                sql = string.Format(@"select distinct batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like 'kind%' 
                                    and acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            #region old
            //            string sql = string.Format(@"select  BatchCode, batchId from tblbatchcodemaster where acadmic_year={0} and isnull(isactive,0)=1
            //order by seqence_no  ",
            //                    Convert.ToInt32(HttpContext.Current.Session["Year"]));
            #endregion
            HttpContext.Current.Session["AssignedSectionStatus"] = 0;
            string sql = string.Format(@"if exists(select 1 from  tblbatchcodemaster where acadmic_year={0} AND isnull(isactive, 0)=1 and IsAssignedSection=iif((select UserName from tblusermaster where userid ={1}) IN ('admin', 'superadmin'),IsAssignedSection,(select UserName from tblusermaster where userid ={1})))
      begin
          select BatchCode, batchId from tblbatchcodemaster where acadmic_year={0} and isnull(isactive, 0) = 1 and IsAssignedSection=iif((select UserName from tblusermaster where userid = {1}) IN ('admin', 'superadmin'),IsAssignedSection,(select UserName from tblusermaster where userid={1}))
      	  order by seqence_no
      end
else
   begin
    select BatchCode, batchId  from tblbatchcodemaster where acadmic_year={0} and isnull(isactive, 0)=1
	and BatchId=iif((select isnull(class,'admin') from tbl_hrstaffnew where StaffUser=(select UserName from tblusermaster where userid={1})and acadmic_year={0}) in ('admin', 'superadmin','0'),BatchId,(select isnull(class,'admin') from tbl_hrstaffnew where StaffUser=(select UserName from tblusermaster where userid={1})and acadmic_year={0}))	 
    order by seqence_no
   end",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]),Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.BatchID = Convert.ToInt32(dtstandard.Rows[i]["BatchID"]);
                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);                
                ilist.Add(business);
            }

            string Check = operation.ExecuteScalar4Command(string.Format(@"if exists(select 1 from  tblbatchcodemaster where acadmic_year={0} AND isnull(isactive, 0)=1 and
IsAssignedSection=(select UserName from tblusermaster where userid = {1}))
      begin
          select '1' as Assigned
      end
else
   begin
     if exists(select 1 from  tblbatchcodemaster where acadmic_year={0} AND isnull(isactive, 0)=1 and
 BatchId=(select isnull(class,'admin') from tbl_hrstaffnew where
	StaffUser=(select UserName from tblusermaster where userid={1}) and acadmic_year={0}))
      begin
          select '1' as Assigned
      end 
	  else
   begin
    select '0' as Assigned
   end
   end
   ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"])));
            HttpContext.Current.Session["AssignedSectionStatus"] = Check;
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStandardDetail(string batchcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}'  and acadmic_year={1}", batchcode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetstudentCodeByBatched(string surname, string Batch)
    {
        List<string> ilist = new List<string>(); string  selectstatment = "";
        OperationClass opration = new OperationClass();
        try
        {
            selectstatment = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,batchCode,class_name,Division from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and a.acadmic_year={0} and (rtrim(ltrim(lower(a.surname))) 
 like '%{1}%' or rtrim(ltrim(a.gr_number)) like '%{1}%' or rtrim(ltrim(a.name)) like '%{1}%'
 or rtrim(ltrim(a.applicant_type)) = '{1}')  order by batchCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname );

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " + Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["class_name"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

     [WebMethod]
    public static List<string> GetBookswithcategory(string BookName, string category)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select BookCode,BookTitle,ISBN,Publish_Year,ID,Author from tblbookmaster where ltrim(lower(BookTitle)) like '%{0}%' and category_id={1} and (issued_quantity)!=Quanity order by BookTitle", BookName, category);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["BookCode"]) + "  |  " 
                        + Convert.ToString(rows["BookTitle"]).ToUpper() + "  |  " 
                        + Convert.ToString(rows["ISBN"]).ToUpper() + "  |  " 
                        + Convert.ToString(rows["Publish_Year"]).ToUpper() + "  |  "
                        + Convert.ToString(rows["author"]).ToUpper() + "  |  " 
                        + Convert.ToString(rows["ID"]).ToUpper());
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }


     [WebMethod]
     public static List<BusinessEntities> GetFinalAcadmicYear(string Acadmic)
     {
         List<BusinessEntities> ilist = new List<BusinessEntities>();
         OperationClass opration = new OperationClass();
         try
         {
             HttpCookie myCookie12 = HttpContext.Current.Request.Cookies["myCookie"];
             string UName = myCookie12["UName"].ToString();
             string AC = myCookie12["AC"].ToString();
             string UI = myCookie12["UI"].ToString();
             string Name = myCookie12["Name"].ToString();
             string GroupID = myCookie12["GroupID"].ToString();
             string GroupName = myCookie12["GroupName"].ToString();
             string Year = myCookie12["Year"].ToString();
             string Sname = myCookie12["Sname"].ToString();
             string trust = myCookie12["trust"].ToString();
             string Access = myCookie12["Access"].ToString();
             string version = myCookie12["version"].ToString(); 
             string New_UserName_forDisplay = myCookie12["New_UserName_forDisplay"].ToString().ToUpper();
             opration.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set isselected=0 "));
             opration.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set isselected=1 where CompanyCode={0}", Year));
             opration.ExecuteScalar4Command(string.Format(@"update tblusermaster set  companycode={0} , acadmicyear='{1}', isselected=1, modified_on=GETDATE()  where UserId={2}", Year, AC, Convert.ToInt32(HttpContext.Current.Session["UserID"])));
             if (Acadmic != "")
             {
                 DataTable dtviku = opration.GetTable4Command(string.Format(@"select acadmicyear from tblcompanymaster where companycode={0}", Convert.ToInt32(Acadmic)));
                 HttpCookie myCookie = new HttpCookie("myCookie");
                 HttpContext.Current.Session.Remove("Year");
                 HttpContext.Current.Session.Remove("acadmicyear");
                 HttpContext.Current.Session["Year"] = Convert.ToString(Acadmic);
                 HttpContext.Current.Session["acadmicyear"] = Convert.ToString(dtviku.Rows[0]["acadmicyear"]);
                 //  myCookie.Expires = DateTime.Now.AddHours(-1);
                 myCookie.Values.Add("UName", UName);
                 myCookie.Values.Add("AC", HttpContext.Current.Session["acadmicyear"].ToString());
                 myCookie.Values.Add("UI", UI);
                 myCookie.Values.Add("Name", Name);
                 myCookie.Values.Add("GroupID", GroupID);
                 myCookie.Values.Add("GroupName", GroupName);
                 myCookie.Values.Add("Year", HttpContext.Current.Session["Year"].ToString());
                 myCookie.Values.Add("Access", Access);
                 myCookie.Values.Add("Sname", Sname);
                 myCookie.Values.Add("trust", trust);
                 myCookie.Values.Add("version", version);           
                 myCookie.Values.Add("New_UserName_forDisplay", New_UserName_forDisplay);
                 myCookie.Expires.AddDays(1);
                 HttpContext.Current.Response.Cookies.Add(myCookie);
             }
            string selectstatment = string.Format(@"DECLARE @UserName VARCHAR(50)
SELECT @UserName = UserName 
FROM tblusermaster 
WHERE UserId = {1}

IF @UserName IN ('admin','superadmin')
BEGIN
    SELECT DISTINCT companycode, acadmicyear, Isselected 
    FROM tblcompanymaster
END
ELSE
BEGIN
    SELECT DISTINCT c.companycode, c.acadmicyear, c.Isselected
    FROM tblcompanymaster c
    JOIN tbl_HRStaffNew h 
        ON c.CompanyCode = h.acadmic_year
    WHERE h.StaffUser = @UserName
END
", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
             if (dt.Rows.Count > 0)
             {
                 foreach (DataRow rows in dt.Rows)
                 {
                     BusinessEntities business = new BusinessEntities();
                     business.ID = Convert.ToInt32(rows["companycode"]);
                     business.Acadmicyear = Convert.ToString(rows["acadmicyear"]);
                     business.Isselected = Convert.ToBoolean(rows["Isselected"]);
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
    public static string GetProfileImage()
    {
        try
        {
            OperationClass operation = new OperationClass();

            string[] Name1 = { "@AcademicYear", "@StaffID", "@UserName" };
            object[] Value1 = {
            HttpContext.Current.Session["Year"],
            HttpContext.Current.Session["UserID"],
            Convert.ToString(HttpContext.Current.Session["UserName"])
        };

            DataTable dt = operation.Arvind_Returndt("sp_GetStaffProfileImage", Name1, Value1);

            if (dt != null && dt.Rows.Count > 0)
            {
                return Convert.ToString(dt.Rows[0]["imagepath"]);
            }

            return "/Images/NoPhoto.jpg";
        }
        catch
        {
            return "/Images/NoPhoto.jpg";
        }
    }
}
public class MenuItem
{
    public MenuItem()
    {
        Children = new List<MenuItem>();
    }
    public int Menu_ID { get; set; }
    public string Menu_Name { get; set; }
    public string Url { get; set; }
    public string Color { get; set; }
    public int Srno { get; set; }
    public int Parent_Menu_Id { get; set; }
    public List<MenuItem> Children { get; set; }
}