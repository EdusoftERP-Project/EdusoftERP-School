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
using System.Data.SqlClient;

public partial class Entry_RefNo : System.Web.UI.Page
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

        if (batch != "SELECT" && batch != "Select")
        {
            condition += "and b.batch_code='" + batch + "'";
        }       
        if (batch != "Select" && standard != "YYY" && division != "Select" && studentcode == "YYY")
        {
            condition += "and b.Class_name='" + standard + "'";
        }   
        if (division != "Select" && division != "SELECT")
        {         
            condition += "and b.division='" + division + "'";
        }
        if (studentcode != "YYY" && studentcode != "yyy")
        {
            condition += "and a.student_Code ='" + studentcode + "'";
        }
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            if (isupdate=="1")
        {
              insertstatement = string.Format(@"select student_Code,(a.SurName + '  ' + a.name + '  ' + a.Father_Name)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,isnull(Ref_No,'') Ref_No
from tblstudentmaster a,tbladmissionfeemaster b where  isnull(IsCancelled,0) != 1 and b.Acadmic_Year={0} and b.Batch_Code in ({2}) {1} and convert(varchar,a.Student_Code)=b.Applicant_type and
student_code  not in (select student_code  from tblstudentmaster where Ref_No is not null) order by b.roll_number", HttpContext.Current.Session["year"], condition,BatchCodeList);               
        }                     
        else

            {
     insertstatement = string.Format(@"select student_Code, (a.SurName + '  ' + a.name + '  ' + a.Father_Name)name, (b.Class_name + '/' + Division)Standard,b.Roll_Number,a.Gr_Number,isnull(Ref_No,'') Ref_No
from tblstudentmaster a,tbladmissionfeemaster b where isnull(iscancelled,0)!=1 and b.Acadmic_Year={0} and b.Batch_Code in ({2})  {1} and convert(varchar,a.Student_Code)=b.Applicant_type 
and student_code in (select student_code  from tblstudentmaster where Ref_No is not null ) order by b.roll_number", HttpContext.Current.Session["year"], condition,BatchCodeList);      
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
                    business.Date = ((Convert.ToString(dt["Ref_No"])) == "NULL" ? "" : (Convert.ToString(dt["Ref_No"]))); 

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
                //    datestart = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                //    date = datestart.ToString("MM/dd/yyyy");
                //    //dtt = DateTime.ParseExact(ilist[3],"dd/MM/yyyy",DateTimeFormatInfo.InvariantInfo,DateTimeStyles.None);
                //    //date = dtt.ToString("MM/dd/yyyy");
            }

            string updaterecords = string.Format(@"begin update tblstudentmaster set Ref_No='{0}' where student_Code={1}   select 1 end", date, ilist[5], HttpContext.Current.Session["Year"]);
            strResult = operationclass.ExecuteScalar4Command(updaterecords);
        }
        catch (Exception)
        {
        }
        return strResult;
    }



    [WebMethod]
    public static string InsertupdateMarkDetails(List<RefNoData> studentList)
    {
        try
        {
            if (studentList == null ||studentList.Count == 0)
            {
                return "No Data Found";
            }
            DataTable dt = new DataTable();
            dt.Columns.Add("StudentCode");
            dt.Columns.Add("RefNo");
            foreach (var item in studentList)
            {
                dt.Rows.Add(item.StudentCode,item.RefNo);
            }
            SqlConnection con =new OperationClass().GetConnection();
            new SqlCommand(@"CREATE TABLE #TempRefNo (StudentCode VARCHAR(100),RefNo VARCHAR(100))", con).ExecuteNonQuery();
            using (SqlBulkCopy bulk =new SqlBulkCopy(con))
            {
                bulk.DestinationTableName ="#TempRefNo";
                bulk.WriteToServer(dt);
            }
            new SqlCommand(@"update SM set SM.Ref_No = T.RefNo from tblstudentmaster SM inner join #TempRefNo T on SM.student_code = T.StudentCode", con).ExecuteNonQuery();
            con.Close();
            return "1";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
    public class RefNoData
    {
        public string StudentCode { get; set; }

        public string RefNo { get; set; }
    }
}
