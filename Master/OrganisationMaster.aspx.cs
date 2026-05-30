using System;
using System.Collections;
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
using Microsoft.Office.Interop.Word;
using System.Collections.Generic;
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
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Net;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Net.Mail;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;
using System.Text;
using System.Reflection;
//using Microsoft.Office.Interop.Word;
using PdfToImage;

public partial class Master_OrganisationMaster : System.Web.UI.Page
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
    public static string InsertupdateRfidYear(string Year)
    {
        string strResult = string.Empty;
        OperationClass moti = new OperationClass();
        try
        {           
            moti.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set rfidno=0 where CompanyCode=(select CompanyCode from tblcompanymaster where rfidno=1)"));
            
            strResult = moti.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set rfidno=1 where CompanyCode=(select max(CompanyCode)  from tblcompanymaster) begin 
select '143'
end"));
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;

    }
    [WebMethod]
    public static string InsertupdateBatchDetails(List<string> ilist)
    {
        string strResult = "";
        string updatecompanymaster = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            updatecompanymaster = operationclass.ExecuteScalar4Command(string.Format(@"update tblcompanymaster set studentlink='{0}' , emailaddress='{1}', phonenumber='{2}',receiptnumber=N'{3}'",
                ilist[12], ilist[6], ilist[3], ilist[9]));

            ilist[1] = ilist[1].Replace("'", "''");

            DateTime date = new DateTime();
           
                date = DateTime.ParseExact(ilist[16], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[16] = date.ToString("MM/dd/yyyy");
          


            string insertstatement = "";
            if (ilist[13] == "1")
            {                                                                   //,IndexNumber,Medium
                insertstatement = string.Format(@"if not exists(select * from tblorgmaster where 
lower(rtrim(ltrim(orgid)))=lower(rtrim(ltrim('{0}')))) begin insert into tblorgmaster(orgid,orgname,
address,telephoneno,alternateno,faxno,Emailid,servicetax,rate,schoolregistration,location,trust,link,
created_by,created_on,IndexNumber,Medium,hostingExpiryDate,accountmgrname,accountmgrmob,version,supportno1,supportno2,accountmgremailid,supportemailid,complaintemailiD,complaintmob,SchoolMedium,SchoolIndexNo,SchoolBoard)values('{0}','{1}','{2}',
'{3}','{4}','{5}','{6}','{7}','{8}',N'{9}','{10}','{11}','{12}',{13},getdate(),'{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{10}') select 100 end else begin select 150 end ",
ilist[0], ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3], ilist[4], ilist[5].ToUpper(), ilist[6].ToUpper(),
ilist[7].ToUpper(), ilist[8] == "" ? "0.00" : ilist[8], ilist[9], ilist[10].ToUpper(), ilist[11].ToUpper(), ilist[12].ToUpper(),
 HttpContext.Current.Session["UserID"], ilist[14].ToUpper(), ilist[15].ToUpper(), ilist[16], ilist[17], ilist[18], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26], ilist[27]);//,ilist[13].ToUpper(),ilist[14].ToUpper()
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblorgmaster where orgid={0})  
begin update tblorgmaster set
orgname='{1}',address='{2}',telephoneno='{3}',alternateno='{4}',faxno='{5}',Emailid='{6}',
servicetax='{7}',rate={8},schoolregistration=N'{9}',trust='{11}',link='{12}',modified_by={13},
modified_on= GETDATE(),IndexNumber='{14}',Medium='{15}',hostingExpiryDate='{16}',accountmgrname='{17}',accountmgrmob='{18}',version='{19}',
supportno1='{20}',supportno2='{21}',accountmgremailid='{22}',supportemailid='{23}',complaintemailiD='{24}',complaintmob='{25}',SchoolMedium='{26}',SchoolIndexNo='{27}',SchoolBoard='{10}' where orgid={0} select 50 end else begin select 150 
end ", ilist[0], ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3], ilist[4], ilist[5].ToUpper(), ilist[6].ToString().ToUpper(),
ilist[7].ToUpper(), ilist[8], ilist[9].ToUpper(), ilist[10].ToUpper(), ilist[11].Replace("'", "''").ToUpper(), ilist[12].ToUpper(),
HttpContext.Current.Session["UserID"], ilist[14].ToUpper(), ilist[15].ToUpper(), ilist[16], ilist[17], ilist[18], ilist[19], ilist[20], ilist[21], ilist[22], ilist[23], ilist[24], ilist[25], ilist[26], ilist[27]);
                
                //,IndexNumber,Medium 
//                insertstatement = string.Format(@"if exists(select * from tblorgmaster where orgid={0})  
//begin update tblorgmaster set
//orgname='{1}',address='{2}',telephoneno='{3}',alternateno='{4}',faxno='{5}',Emailid='{6}',
//servicetax='{7}',rate={8},schoolregistration='{9}',location='{10}',trust='{11}',link='{12}',modified_by={13},
//modified_on= GETDATE(),IndexNumber='{14}',Medium='{15}' where orgid={0} select 50 end else begin select 150 
//end ", ilist[0], ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3], ilist[4], ilist[5].ToUpper(), ilist[6].ToString().ToUpper(),
//ilist[7].ToUpper(), ilist[8], ilist[9].ToUpper(), ilist[10].ToUpper(), ilist[11].ToUpper(), ilist[12].ToUpper(),
//HttpContext.Current.Session["UserID"], ilist[14].ToUpper(), ilist[15].ToUpper());//, ilist[13].ToUpper(), ilist[14].ToUpper()
                
//Commented NK
//                string insertstatement1 = string.Format(@"if* exists(Select * from tblcompanymaster)begin update set CompanyCode={0},CompanyName='{1}',
//Address='{2}',
//
//phonenumber={3},
//faxnumber='{4}',
//emailaddress='{5}',
//servicetax='{6}',
//rate='{7}',
//studentlink='{8}',
//IndexNumber='{14}',
//Mesium='{15}',
//
//
//modified_on=GETDATE(),
//modified_by={13}
//", ilist[0], ilist[1].ToUpper(),ilist[2],ilist[3], ilist[4], ilist[5].ToUpper(), ilist[6].ToUpper(),
//ilist[7].ToUpper(), ilist[8], ilist[9].ToUpper(), ilist[10].ToUpper(), ilist[11].ToUpper(), ilist[12].ToUpper(),//(ilist[13],ilist[14])
//HttpContext.Current.Session["UserID"],ilist[14].ToUpper(), ilist[15].ToUpper());        //, ilist[13].ToUpper(), ilist[14].ToUpper()

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = "";
            if (ID == "0")
                sql = string.Format(@"select convert(varchar,hostingExpiryDate, 103) expdate ,* from tblorgmaster");
            else
                sql = string.Format(@"select convert(varchar,hostingExpiryDate, 103) expdate ,* from tblorgmaster where orgid={0}", ID);

            System.Data.DataTable dt = opration.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.institute = Convert.ToString(row["orgid"]);
                    bussiness.Name = Convert.ToString(row["Orgname"]);
                    bussiness.Address = Convert.ToString(row["address"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["address"]).ToUpper();
                    bussiness.Tele_No= Convert.ToString(Convert.ToString(row["telephoneno"]) == "" ? "0" : row["telephoneno"] == "null" ? "0" : row["telephoneno"]);
                    bussiness.uniform = Convert.ToString(Convert.ToString(row["alternateno"]) == "" ? "0" : row["alternateno"] == "null" ? "0" : row["alternateno"]);
                    bussiness.Source = Convert.ToString(row["faxno"]).ToUpper();
                    bussiness.Destination = Convert.ToString(row["Emailid"]).ToLower();
                    bussiness.Stream = Convert.ToString(row["servicetax"]);
                    bussiness.FormNumber = Convert.ToString(row["schoolregistration"]);
                    bussiness.TermFee = Convert.ToDecimal(row["rate"]);
                    bussiness.AgencyName = Convert.ToString(row["SchoolBoard"] == DBNull.Value ? "-" : row["SchoolBoard"]).ToUpper();
                    bussiness.DriverName = Convert.ToString(row["trust"]).ToUpper();
                    bussiness.StudentLink = Convert.ToString(row["link"]).ToUpper();
                    bussiness.Exam = Convert.ToString(row["IndexNumber"]).ToUpper() == "" ? "0" : Convert.ToString(row["IndexNumber"]).ToUpper();
                    bussiness.Remark1 = Convert.ToString(row["Medium"]).ToUpper() == "" ? "0" : Convert.ToString(row["Medium"]).ToUpper();
                    bussiness.AC = Convert.ToString(row["accountmgrname"] == DBNull.Value ? "" : row["accountmgrname"]).ToUpper();
                    bussiness.AccountNo = Convert.ToString(row["accountmgrmob"]==DBNull.Value ? "0" : row["accountmgrmob"]);
                    bussiness.vendor = Convert.ToString(row["version"] == DBNull.Value ? "0" : row["version"]);
                    bussiness.subject1 = Convert.ToString(row["supportno1"] == DBNull.Value ? "0" : row["supportno1"]);
                    bussiness.subject2 = Convert.ToString(row["supportno2"] == DBNull.Value ? "0" : row["supportno2"]);
                    bussiness.subject3 = Convert.ToString(row["accountmgremailid"]).ToLower();
                    bussiness.subject4 = Convert.ToString(row["supportemailid"]).ToLower();
                    bussiness.subject5 = Convert.ToString(row["complaintemailiD"]).ToLower();
                    bussiness.subject6 = Convert.ToString(row["complaintmob"] == DBNull.Value ? "0" : row["complaintmob"]);
                    bussiness.subject7 = Convert.ToString(row["SchoolMedium"] == DBNull.Value ? "-" : row["SchoolMedium"]);
                    bussiness.subject8 = Convert.ToString(row["SchoolIndexNo"] == DBNull.Value ? "-" : row["SchoolIndexNo"]);
                    bussiness.Date = Convert.ToString(row["expdate"]).ToUpper();


                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception m)
        {
        }
        return ilist;
    }
    [WebMethod]
    public static string Timepass(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string dt = "";
        string result = "";
        try
        {
            if (code == "0")
                result = string.Format(@"if exists(select * from tblorgmaster)begin select 50 end else begin select 100 end");
            dt = Convert.ToString(operation.ExecuteScalar4Command(result));
        }
        catch (Exception v)
        {
            return null;
        }
        return dt;
    }
}


