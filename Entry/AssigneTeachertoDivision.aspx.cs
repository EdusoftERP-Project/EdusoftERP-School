using System;
using System.Collections;
using System.Collections.Generic;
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
using System.Web.Services;

public partial class AssigneTeachertoDivision : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
        //    return;
        //}
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static List<BusinessEntities> Getteacher()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {

            //sql = string.Format(@"select Teacher_Name from tblTeacherMaster where Acadamic_Year={0} and IsAssign=0",Convert.ToInt32(HttpContext.Current.Session["Year"]));
          
            
//            sql = string.Format(@"select teacher_code,Teacher_Name from tblTeacherMaster where Acadamic_Year={0} and IsAssign=0
//and  Teacher_Name Not in (select DISTINCT AssigneTeacher from tblclassmaster where Acadmic_year={0} and AssigneTeacher Is not null)",
//Convert.ToInt32(HttpContext.Current.Session["Year"]));

            sql = string.Format(@"select teacher_code,Teacher_Name from tblTeacherMaster where Acadamic_Year={0} ",
Convert.ToInt32(HttpContext.Current.Session["Year"]));


            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["Teacher_Name"]);
                business.ID = Convert.ToInt32(dtstandard.Rows[i]["teacher_code"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> Getteachercode( string name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string sql = "";
        try
        {

            //sql = string.Format(@"select Teacher_Name from tblTeacherMaster where Acadamic_Year={0} and IsAssign=0",Convert.ToInt32(HttpContext.Current.Session["Year"]));
          
            
//            sql = string.Format(@"select teacher_code,Teacher_Name from tblTeacherMaster where Acadamic_Year={0} and IsAssign=0 and  teacher_name='{1}'
//and  Teacher_Name Not in (select DISTINCT AssigneTeacher from tblclassmaster where Acadmic_year={0} and AssigneTeacher Is not null)",
//Convert.ToInt32(HttpContext.Current.Session["Year"]),name);



            sql = string.Format(@"select teacher_code,Teacher_Name from tblTeacherMaster where Acadamic_Year={0} and  teacher_name='{1}'
",
Convert.ToInt32(HttpContext.Current.Session["Year"]), name);

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["Teacher_Name"]);
                business.ID = Convert.ToInt32(dtstandard.Rows[i]["teacher_code"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertupdateBatchDetails(List<string> ilist)
    {
        string strResult = ""; string strupdate = ""; string strResult1 = "",getInsert = "",checkInsert = "" , insertstatement = "", updateStatement = "";

       // string sqlDuplicate_chk_div = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string techrup = string.Format(@"update tblTeacherMaster set IsAssign=1 where Teacher_Name='{0}' and Acadamic_Year={1}", ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]));

            //---------------------------------------------------------------------------

            if (ilist[3] == "1") {
               
                checkInsert = string.Format(@"if exists(select * from tblclassmaster  where lower(rtrim(ltrim(BatchCode)))=lower(rtrim(ltrim('{0}'))) and 
                lower(rtrim(ltrim(Class_Name)))=lower(rtrim(ltrim('{1}'))) and lower(rtrim(ltrim(Division)))=lower(rtrim(ltrim('{2}'))) and 
                lower(rtrim(ltrim(AssigneTeacher)))=lower(rtrim(ltrim('{3}'))) and Acadmic_Year={4}) begin select 500 end else begin select 501 end", 
                ilist[0], ilist[1].Trim(), ilist[2].ToUpper(), ilist[4],Convert.ToInt32(HttpContext.Current.Session["Year"]));
                getInsert = operationclass.ExecuteScalar4Command(checkInsert);

            }

            //---------------------------------------------------------------------------

            if (ilist[3] == "1")
            {
                if (getInsert != "500")
                {
                    insertstatement = string.Format(@"if exists(select * from tblclassmaster where 
            lower(rtrim(ltrim(Class_Name)))=lower(rtrim(ltrim('{1}'))) and division='{2}'  and Acadmic_Year={3}) begin
            update tblclassmaster set AssigneTeacher='{4}',Teacher_code={5}
                where Class_Name=ltrim(rtrim('{1}')) and division='{2}' AND Acadmic_Year={3} select 100 end else begin select 150 end ",
                 ilist[0], ilist[1].Trim(), ilist[2].ToUpper(),
      Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4], ilist[5]);


                    strResult1 = operationclass.ExecuteScalar4Command(insertstatement);
                    if (strResult1 == "100")
                    {
                        insertstatement = string.Format(@"update tblTeacherMaster set IsAssign=1 where Teacher_code={0} select 1", ilist[5]);
                        operationclass.ExecuteScalar4Command(insertstatement);
                    }
                }
                

            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblclassmaster where 
lower(rtrim(ltrim(Class_Name)))=lower(rtrim(ltrim('{1}'))) and division='{2}'  and Acadmic_Year={3}) begin
update tblclassmaster set AssigneTeacher='{4}',Teacher_code={5}
                where Class_Name=ltrim(rtrim('{1}')) and division='{2}' AND Acadmic_Year={3} select 50 end else begin select 150 end ",
                  ilist[0], ilist[1].Trim(), ilist[2].ToUpper(),
       Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[4],ilist[5]);


                strResult1 = operationclass.ExecuteScalar4Command(insertstatement);

                if (strResult1 == "50")
                {
                    insertstatement = string.Format(@"update tblTeacherMaster set IsAssign=1 where Teacher_code={0} select 1", ilist[5]);
                    operationclass.ExecuteScalar4Command(insertstatement);


                    insertstatement = string.Format(@"update tblTeacherMaster set IsAssign=0 where Teacher_code='{0}' select 1", ilist[7]);
                    operationclass.ExecuteScalar4Command(insertstatement);
                }
            }

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult1;
    }

    [WebMethod]
    public static string getstudent1()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        qry = string.Format(@"select class_id,batchcode,class_name,division,AssigneTeacher from tblclassmaster where Acadmic_Year={0} and AssigneTeacher is not null and AssigneTeacher!='0'", HttpContext.Current.Session["year"]);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    //-----------------------------------------------------

    [WebMethod]
    public static string CheckIfDivisionCreated(List<string> ilist) {

        string checkInsert = "", getInsert = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {

            if (ilist[4] != "")
            {

                checkInsert = string.Format(@"if exists(select * from tblclassmaster  where lower(rtrim(ltrim(BatchCode)))=lower(rtrim(ltrim('{0}'))) and 
                lower(rtrim(ltrim(Class_Name)))=lower(rtrim(ltrim('{1}'))) and lower(rtrim(ltrim(Division)))=lower(rtrim(ltrim('{2}'))) and 
                Acadmic_Year={4} and  Teacher_code != 0 and AssigneTeacher is not null and AssigneTeacher!='0') begin select 1000 end else begin select 1001 end",
                ilist[0], ilist[1].Trim(), ilist[2].ToUpper(), ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]));
                getInsert = operationclass.ExecuteScalar4Command(checkInsert);

            }
        }
        catch (Exception ex) {
            throw ex;
        }
      
        return getInsert;
    }

    //-----------------------------------------------------

    [WebMethod]
    public static List<BusinessEntities> EditBranch2(string Id)
    {
        OperationClass operation = new OperationClass();
        string insertstatement = " ";

        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string condition = "";
        try
        {
            insertstatement = string.Format(@"select batchcode,class_name,division,AssigneTeacher,Teacher_code from tblclassmaster where Acadmic_Year={0} and class_id={1} ", HttpContext.Current.Session["year"], Id);  



            DataTable datamission = operation.GetTable4Command(insertstatement);
            if (datamission.Rows.Count > 0)
            {


                foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                   
                    business.Status = Convert.ToString(dt["batchcode"]);
                    business.GRNumber = Convert.ToString(dt["class_name"]);
                    business.Division = Convert.ToString(dt["division"] == "NULL" ? "" : dt["Division"]);
                    business.GroupName = Convert.ToString(dt["AssigneTeacher"] == "NULL" ? "" : dt["AssigneTeacher"]);
                    business.ParentName = Convert.ToString(dt["Teacher_code"]);

               
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {


        }
        return ilist;
    }
}
 