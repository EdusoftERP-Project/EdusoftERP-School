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
using System.Collections.Generic;
using System.Drawing;
using System.Web.Script.Serialization;
using System.IO;

public partial class Master_PhotouploadMaster : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStudentdetails(string student, string batchcode, string Radio, string ClassID, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string condition = "";
        try
        {
            if (batchcode != "" && batchcode.ToLower() != "yyy" && batchcode.ToLower() != "select")
                condition += "and a.batch_code='" + batchcode + "'";
            if (ClassID != "" && ClassID != "0" && ClassID.ToLower() != "select")
                condition += "and a.class_name='" + ClassID + "'";
            if (Division != "" && Division != "0" && Division.ToLower() != "select")
                condition += "and a.division='" + Division + "'";
            if (student != "" && student != "0" && student.ToLower() != "yyy")
                condition += "and applicant_type='" + student + "'";

            //if (Radio=="1"&& student.ToLower() == "yyy")
            //    condition += "and imagepath='../Images/Student/NoPhoto.jpg'";
            //else if(Radio=="2"&& student.ToLower()=="yyy")
            //    condition += "and imagepath!='../Images/Student/NoPhoto.jpg'";

            if (Radio == "1" && student.ToLower() == "yyy")
                condition += "and imagepath  in ('../Images/Student/NoPhoto.jpg' )";
            else if (Radio == "2" && student.ToLower() == "yyy")
                condition += "and imagepath not in ('../Images/Student/NoPhoto.jpg' )";

            //            string sqlstatement = string.Format(@"select distinct Applicant_type,Receipt_No,UPPER(Surname+' '+Name+' '+Father_Name) Name,Roll_Number,Roman_Keyword+'/'+a.Division 'Std',imagepath
            //from tbladmissionfeemaster a,tblclassmaster b
            //where a.Class_name=b.Class_Name and a.Acadmic_Year=b.Acadmic_year and lower(Applicant_type)!='new' and a.Acadmic_Year={0} and isnull(iscancelled,0)=0 {1} order by Roll_Number", 
            //  Convert.ToInt32(HttpContext.Current.Session["year"]), condition);
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";


            string sqlstatement = string.Format(@"select distinct Applicant_type,Receipt_No,UPPER(Surname+' '+Name+' '+Father_Name) Name,Roll_Number,Roman_Keyword+'/'+a.Division 'Std',imagepath
from tbladmissionfeemaster a,tblclassmaster b
where a.Class_name=b.Class_Name and a.Acadmic_Year=b.Acadmic_year and lower(Applicant_type)!='new' and a.Acadmic_Year={0} and a.Batch_Code in ({2}) and isnull(iscancelled,0)!=1 {1} order by Roll_Number", 
  Convert.ToInt32(HttpContext.Current.Session["year"]), condition,BatchCodeList);
            DataTable dta = opration.GetTable4Command(sqlstatement);

            if (dta.Rows.Count > 0)
            {
                foreach (DataRow row in dta.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["Applicant_type"]);
                    business.ReceiptNo = Convert.ToInt32(row["Receipt_No"]);
                    business.Name = Convert.ToString(row["Name"]);
                    business.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    business.strClass = Convert.ToString(row["Std"]);
                    business.Imagepath = Convert.ToString(row["imagepath"]);

                    ilist.Add(business);
                }
            }

        }
        catch (Exception es)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateDetails(List<string> ilist)
    {
        System.Threading.Thread.Sleep(300);
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";

//            insertstatement = string.Format(@"insert into tblalbummaster(imgtype,imagepath,created_on,created_by) values
//({0},'{1}',getdate(),{2}) select 100 ", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["UserID"]));


            insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
Applicant_type='{0}' and isnull(iscancelled,0)!=1) begin update tbladmissionfeemaster set imagepath='{1}' where Acadmic_Year={2} and 
Applicant_type='{0}' and isnull(iscancelled,0)!=1 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception es)
        {

        }
        return strResult;
    }

}