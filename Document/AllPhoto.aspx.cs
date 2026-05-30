using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Web;
using System.Data;


public partial class Document_AllPhoto : System.Web.UI.Page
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
    public static List<BusinessEntities> datainformation(string batch, string standard, string division, string studentcode, string update)
    {
        string querystring;
        string condition="";
        DataTable dt= new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            if (batch != "" && batch.ToLower() != "yyy" && batch != "Select")
           
                condition += "and a.batch_code='" + batch + "'";

            if (standard != ""  && standard != "Select")
           
                condition += "and a.class_name= '" + standard + "'";

            if (division != "" && division != "Select")
           
                condition += "and a.division='" + division + "'"; 
           
            if(studentcode != "" && studentcode.ToLower() != "yyy" && studentcode !="0")
           
                condition += "and applicant_type='" + studentcode + "'";

            if (update == "1")
            {
                querystring = string.Format(@"select distinct Applicant_type,upper(Surname + '  ' + Name + '  ' + Father_Name)Name, Roman_Keyword +'/'+a.division 'Std',AdmissionForm,LeavingCertificate,BirthCertificate
                                       from tbladmissionfeemaster a,tblclassmaster b where a.Class_name=b.Class_Name and a.Acadmic_Year=b.Acadmic_year
                                       and a.Acadmic_Year={0} and Applicant_type!='NEW' {1}", HttpContext.Current.Session["year"], condition);
            }
            else
            {
                querystring = string.Format(@"select distinct Applicant_type,upper(Surname + '  ' + Name + '  ' + Father_Name)Name, Roman_Keyword +'/'+a.division 'Std',AdmissionForm,LeavingCertificate,BirthCertificate
                                       from tbladmissionfeemaster a,tblclassmaster b where a.Class_name=b.Class_Name and a.Acadmic_Year=b.Acadmic_year 
--and AdmissionForm  IS NOT NULL and LeavingCertificate IS NOT  NULL and BirthCertificate IS NOT NULL
                                     and Applicant_type!='NEW'   and a.Acadmic_Year={0} {1}", HttpContext.Current.Session["year"], condition);
            }

            dt = opration.GetTable4Command(querystring);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.AC = Convert.ToString(row["Applicant_type"]);
                    business.Name = Convert.ToString(row["name"]);
                    business.strClass = Convert.ToString(row["std"]);
                    business.Imagepath = Convert.ToString(row["AdmissionForm"]);
                    business.Access = Convert.ToString(row["LeavingCertificate"]);
                    business.Address = Convert.ToString(row["BirthCertificate"]);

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
    public static string InsertupdateDetails(List<string> ilist)
    {
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if(ilist[2]=="1")
            {
            insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
            Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set AdmissionForm='{1}' where Acadmic_Year={2} and 
            Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
           }
        if(ilist[2]=="2")
        {
            insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set LeavingCertificate='{1}' where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));    
        }

        if (ilist[2] == "3")
        {
            insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set BirthCertificate='{1}' where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
        }

        if (ilist[2] == "4")
        {
            insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set AadharCadPhoto='{1}' where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
        }


        if (ilist[2] == "5")
        {
            insertstatement = string.Format(@"if exists(select distinct applicant_type from tbladmissionfeemaster where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0) begin update tbladmissionfeemaster set AddressProofPhoto='{1}' where Acadmic_Year={2} and 
             Applicant_type='{0}' and IsCancelled=0 select 100 end else begin select 50 end", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));
        }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception es)
        {

        }
        return strResult;
    }



}




