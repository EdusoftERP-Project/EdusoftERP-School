using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;

public partial class OnlineAdmission_OnlineAdmissionEntry : System.Web.UI.Page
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
            //string Sname = myCookie["Sname"].ToString();
            //string trust = myCookie["trust"].ToString();
            string Access = myCookie["Access"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            //HttpContext.Current.Session["Sname"] = Sname;
            //HttpContext.Current.Session["trust"] = trust;
            HttpContext.Current.Session["Access"] = Access;
        }
    }


    [WebMethod]
    public static string GetCategory()
    {
        string strREsult = "";
        OperationClass operation = new OperationClass();
        DataTable dt = operation.GetTable4Command(string.Format(@"Select distinct Category from tbl_Applicantdetails where Category is not null"));
        strREsult = operation.ConvertDataTableTojSonString(dt);
        return strREsult;
    }


    [WebMethod]
    public static List<BusinessEntities> GetStudents(string Type, string Category, string Class)
    {
        string strResult = "", condition = "", strQuery="";
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        if (Category.ToUpper() != "YYY") {
            condition += " and Category='"+Category+"' ";
        }

        strQuery = string.Format(@"Select a.StudentUserID,a.LastName+' '+FirstName+' '+FatherName Name,c.Email,Category from tbl_ApplicantDetails a,tblStudentUser b,tbl_FatherDetails c 
where b.UserID=a.StudentUserID and b.UserID=c.StudentUserID and ProfileStatus=5 and Class='{0}' and IsInterviewd='1' and admission='{1}' {2} ", Class, Type,condition);

            DataTable dt = operation.GetTable4Command(strQuery);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.StudentCode = Convert.ToString(rr["StudentUserID"]);
                    bs.Name = Convert.ToString(rr["Name"]);
                    bs.FatherMail = Convert.ToString(rr["Email"]);
                    bs.Category = Convert.ToString(rr["Category"]);
                    ilist.Add(bs);
                }
            }

        return ilist;
    }


    [WebMethod]
    public static string addTOSession(string data, string code)
    {
        string returnStr = "a";
        try
        {
            OperationClass operation = new OperationClass();
            string data1 = data.Replace(" ", ",");
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
            {
                HttpContext.Current.Session["phonedata"] = data1;
            }
        }
        catch (Exception ex)
        { }
        return returnStr;
    }

    [WebMethod]
    public static string Save(string data, string code) 
    {
        string returnStr = "a";
        try
        {
            OperationClass operation = new OperationClass();
            string data1 = data.Replace(" ", ",");
            if (data1.Trim() == "")
            {
                returnStr = "100";
            }
            else
            {
                //Not in SO that Others Unchecked will be set to 0
                operation.ExecuteScalar4Command(string.Format(@"Update tblStudentUser set Admission='0' where UserId not in ({0}) ", code));

                //Checked will be Set to 1
                operation.ExecuteScalar4Command(string.Format(@"Update tblStudentUser set Admission='1' where UserId in ({0}) ", code));
            }
        }
        catch (Exception ex)
        { }
        return returnStr;
    }


}