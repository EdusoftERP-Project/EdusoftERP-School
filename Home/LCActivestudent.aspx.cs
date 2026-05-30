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
using System.Globalization;
using System.IO;
using System.Text;


public partial class Home_LCActivestudent : System.Web.UI.Page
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
    public static string InsertStudentTransferDetails(string Code)
    {
        string lccancel = "";
        OperationClass operation = new OperationClass();
        OperationClass opera = new OperationClass();
        var myList = new List<string>(Code.Split(','));
    
        try
        {
            for (int i = 0; i < myList.Count; i++)
            {
                lccancel = operation.ExecuteScalar4Command((string.Format(@"if exists (select applicant_type from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1})
begin update tbladmissionfeemaster set iscancelled=0 where applicant_type='{0}' and acadmic_year={1}
select 1 end 
else select 0", myList[i], HttpContext.Current.Session["Year"])));
                //DataTable dt = operation.GetTable4Command(lccancel);
            }
        }
        catch (Exception ex)
        { }
        return lccancel;
    }


    [WebMethod]
    public static List<BusinessEntities> getdata(List<string> ilist)
    {
        string insertstr = "", strresult = "", conn11 = "";
        OperationClass operation = new OperationClass();
        //IList<BusinessEntities> ilist1 = new List<BusinessEntities>();
        List<BusinessEntities> ilist1 = new List<BusinessEntities>();
        DateTime date = new DateTime();

        try
        {
            if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy" && ilist[0] != null)
            {
                date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                conn11 = date.ToString("MM/dd/yyyy");

            }
            else
            {
                ilist[0] = null;
            }
            if (ilist[4] == "YYY")
            {
                insertstr = string.Format(@"select  batch_code,class_name,division,roll_number,applicant_type,surname+' '+name+' '+father_name as name from tbladmissionfeemaster  where acadmic_year={0} and batch_code='{1}'
 and class_name='{2}' AND DIVISION='{3}' AND ISCANCELLED=1
", HttpContext.Current.Session["Year"], ilist[1], ilist[2], ilist[3]);
            }
            else
            {
                int id = Convert.ToInt32(HttpContext.Current.Session["ID"]);
                string ID1 = id.ToString();
                insertstr = string.Format(@"select batch_code,class_name,division,roll_number,applicant_type,surname+' '+name+' '+father_name as name from tbladmissionfeemaster where acadmic_year={0} and batch_code='{1}'
 and class_name='{2}' AND DIVISION='{3}'  AND APPLICANT_TYPE='{4}' AND ISCANCELLED=1 ", HttpContext.Current.Session["Year"], ilist[1], ilist[2], ilist[3], ilist[4]);
            }
            DataTable dt = operation.GetTable4Command(insertstr);

            foreach (DataRow row in dt.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.Address = Convert.ToString(row["batch_code"]);
                business.FatherMail = Convert.ToString(row["class_name"]);
                business.BookName = Convert.ToString(row["division"]);
                business.Author = Convert.ToString(row["roll_number"]);
                business.GroupName = Convert.ToString(row["applicant_type"]);
                business.AgencyName = Convert.ToString(row["name"]);
                ilist1.Add(business); 
            }            
        }
        catch (Exception ex)
        {

        }
        return ilist1;
        }
  

    


}