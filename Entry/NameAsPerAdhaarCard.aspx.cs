using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.Data;
using System.Globalization;

public partial class Entry_NameAsPerAdhaarCard : System.Web.UI.Page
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
            string Access = myCookie["Access"].ToString();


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
            HttpContext.Current.Session["Access"] = Access;
        }
    }
     [WebMethod]
 public static List<BusinessEntities> getstudent(string batch, string standard, string division, string studentcode, string isupdate)
{
    OperationClass operation =new OperationClass();
    string insertstatement=" ";
       
    List<BusinessEntities>ilist = new List<BusinessEntities>();
    string condition="";
    try
    {
        if (batch != "Select" && batch != "" && batch != "YYY")
        {
            condition += "and b.batch_code='" + batch + "'";
        }
        if (standard != "Select" && standard != "")
        {
            condition += "and b.Class_name='" + standard + "'";
        }
        if (division != "Select" && division != "")
        {
            condition += "and b.division='" + division + "'";
        }
        if(studentcode !="Select" && studentcode !="YYY")
        {
            condition += "and a.student_Code ='" + studentcode + "'";
        }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (isupdate=="1")
        {
            insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,isnull(NameAsPerAdhaarCard,'') NameAsPerAdhaarCard
from tblstudentmaster a,tbladmissionfeemaster b where  isnull(iscancelled,0)!=1 and b.Acadmic_Year={0} and b.Batch_Code in ({2}) {1} and convert(varchar,a.Student_Code)=b.Applicant_type and isnull(NameAsPerAdhaarCard,'')   in ('NULL','') order by b.roll_number", HttpContext.Current.Session["year"], condition,BatchCodeList);
        }

         
            
        else

            {
                insertstatement = string.Format(@"select student_Code, (a.name + ' ' + a.Father_Name + ' ' + a.SurName)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,isnull(NameAsPerAdhaarCard,'') NameAsPerAdhaarCard
from tblstudentmaster a,tbladmissionfeemaster b where b.Acadmic_Year={0} and isnull(iscancelled,0)!=1 and b.Batch_Code in ({2}) {1} and convert(varchar,a.Student_Code)=b.Applicant_type and isnull(NameAsPerAdhaarCard,'')   not in ('NULL','')  order by b.roll_number", HttpContext.Current.Session["year"], condition,BatchCodeList);
            }

        

         DataTable datamission= operation.GetTable4Command(insertstatement);
        if(datamission.Rows.Count >0)
        {
        
         
          foreach (DataRow dt in datamission.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Name = Convert.ToString(dt["name"]);
                    business.StudentCode = Convert.ToString(dt["student_Code"]);
                    business.Status = Convert.ToString(dt["Standard"]);
                    business.RollNumber = Convert.ToInt32(dt["Roll_Number"]);
                    business.GRNumber = Convert.ToString(dt["Gr_Number"]);
                    business.Date = ((Convert.ToString(dt["NameAsPerAdhaarCard"])) == "NULL" ? "" : (Convert.ToString(dt["NameAsPerAdhaarCard"])));
                   // business.Enqid = Convert.ToInt32(dt["Ref_No"]); //== "NULL" ? "" : (Convert.ToInt32(dt["Ref_No"])));

            ilist.Add(business);
        }
        }
    }  
     

                


                
            catch(Exception ex)
              {

                  
                }
    return ilist;
}

     [WebMethod]
    public static string InsertupdateMarkDetails1(List<string> ilist)
    {

        string strResult = "";
        string date = Convert.ToString(ilist[3]);
        DateTime datestart = new DateTime();

        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (date == " ")
            {
                date = "NULL";
            }
            else
            {
                date = Convert.ToString(ilist[3]);
               
            }

            string updaterecords = string.Format(@"begin update tblstudentmaster set NameAsPerAdhaarCard='{0}' where student_Code='{1}'  select 1 end", date.ToUpper(), ilist[5], HttpContext.Current.Session["Year"]);
            strResult = operationclass.ExecuteScalar4Command(updaterecords);
        }
        catch (Exception)
        {
        }
        return strResult;
    }

     [WebMethod]
     public static List<BusinessEntities> GetBatchcodemaster()
     {
         List<BusinessEntities> ilist = new List<BusinessEntities>();
         OperationClass operation = new OperationClass();
         try
         {
             //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

             // string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

             string sql = string.Format(@"select  BatchCode, batchId from tblbatchcodemaster where acadmic_year={0}
order by  case
when BatchCode= 'PRE-PRIMARY' THEN 1
WHEN BatchCode= 'PRIMARY' THEN 2
WHEN BatchCode= 'SECONDARY' THEN 3
WHEN BatchCode= 'JR.COLLEGE' THEN 4
END ",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]));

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
    public static string InsertupdateMarkDetails(List<CommonHelper.StudentCommonData> DataList)
    {
        try
        {
            if (DataList == null || DataList.Count == 0)
            {
                return "No Data Found";
            }
            DataTable dt = new DataTable();
            dt.Columns.Add("StudentCode");
            dt.Columns.Add("NameAsPerAdhaarCard");
            foreach (var item in DataList)
            {               
                dt.Rows.Add(item.StudentCode, item.Value);
            }
            return CommonHelper.BulkUpdateStudentData(dt, "tblstudentmaster", "student_code", "StudentCode", "NameAsPerAdhaarCard");
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

}
