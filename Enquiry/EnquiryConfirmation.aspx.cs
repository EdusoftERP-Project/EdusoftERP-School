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
using System.IO;
using System.Text;
using System.Web.Services;
using System.Globalization;
using System.Threading;
using System;
public partial class ENQUIRY_EnquiryConfirmation : System.Web.UI.Page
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
    public static List<BusinessEntities> GetExistingDetails(string startdate, string enddate, string Name)
    {
        string condition = "";
        string insert = "";
        string order = "";
        string studName = "";

        DateTime datefrom = new DateTime();
        DateTime dateto = new DateTime();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();
        try
        {
            if (startdate != "" && enddate == "")
            {
                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datefrom.ToString("MM/dd/yyyy");
                condition = condition + "DATEDIFF(d,convert(varchar,Date,101),'" + startdate + "')=0";
                order = " order by aconvert(varchar,Date,103) asc";
            }

           if (startdate != "" && enddate != "")
           {
                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                startdate = datefrom.ToString("MM/dd/yyyy");
                dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                enddate = dateto.ToString("MM/dd/yyyy"); 
                condition = condition + "DATEDIFF(d,convert(varchar,Date,101),'" + startdate + "')<=0 and DATEDIFF(d,convert(varchar,Date,101),'" + enddate + "')>=0";
                order = " order by a convert(varchar,Date,103) asc";
           }

           if (Name != "")
           {
               condition = condition + " and Stu_Name like '%" + Name + "%' ";
           }
//           insert = string.Format(@"select Enq_Id, isnull(CONVERT(varchar,Date,103),'')Date,Stu_Name,
//case 
//when gender= '1' THEN 'Male' 
//WHEN gender= '2' THEN 'Female'    else gender end as gender,Stu_Standard,Convert(varchar,Stu_DOB,103)as Stu_DOB,Stu_School,Stu_Age,Parent_Name,Stu_ContactNo,Stu_Address,Stu_Comment,AdmissionConfirm,reference from EnquiryRegistration where acadmic_year={0} and {1} ", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);


           insert = string.Format(@"select Enq_Id,convert(varchar,Date,103) as Date,Stu_Name,case when  gender=1 then 'BOY' when gender=2 then 'GIRL' end gender,Stu_Standard,convert(varchar,Stu_DOB,103) as Stu_DOB,Stu_School,Stu_Age,Father_Name,Stu_ContactNo,Stu_Address,Stu_Comment,AdmissionConfirm,form_fee,reference,Form_Number  from EnquiryRegistration  where acadmic_year={0}  and AdmissionConfirm!=1  and {1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition);
           
           dt = op.GetTable4Command(insert);
           if (dt.Rows.Count > 0)
           {

               foreach (DataRow row in dt.Rows)
               {
                   BusinessEntities business = new BusinessEntities();



                   business.Enqid = Convert.ToInt32(row["Enq_Id"]);
                   business.EnqDate = Convert.ToString(row["Date"]);
                   business.EnyStuName = Convert.ToString(row["Stu_Name"]).ToUpper();
                   business.FormNumber = Convert.ToString(row["reference"]);

                   business.Gender = Convert.ToString(row["gender"]);
                   business.Stdand = Convert.ToString(row["Stu_Standard"]).ToUpper();
                   business.StuDob = Convert.ToString(row["Stu_DOB"]);
                   business.StuSchool = Convert.ToString(row["Stu_School"]).ToUpper();
                   business.StuAge = Convert.ToInt32(row["Stu_Age"]);
                   business.ParentName = Convert.ToString(row["Father_Name"]).ToUpper();
                   business.ContactNo = Convert.ToString(row["Stu_ContactNo"]);
                   business.StuAddress = Convert.ToString(row["Stu_Address"]).ToUpper();
                   business.StuComment = Convert.ToString(row["Stu_Comment"]).ToUpper();


                   business.Confirm = Convert.ToString(row["AdmissionConfirm"]);

                   ilist.Add(business);

               }
               HttpContext.Current.Session["EnquiryStudentlist"] = dt;
          }

        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
      }



    [WebMethod]
    public static string insertremark(string Enq_id, string Confirm)
    {
        OperationClass oc = new OperationClass();
        string strResult = "";
        string insertstatement = "";
        string strResult1 = "";
        string insertstatement1 = "";
        string strResult2 = "";
        string insertstatement2 = "";

        try
        {
            strResult = oc.ExecuteScalar4Command(string.Format("update EnquiryRegistration set AdmissionConfirm={1} where enq_id={0} begin select 'sona' end", Enq_id, Confirm));
        }
        catch (Exception e)
        { }

        return strResult;
    }
    

}