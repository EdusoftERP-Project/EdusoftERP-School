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
using System.IO;
using System.Text;

public partial class ParentsLogin_EnquiryRegistration : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        HttpCookie motiCookie = Request.Cookies["myCookie"];
        if (motiCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            string motiName = motiCookie["Studentname"].ToString();
            string AC = motiCookie["AC"].ToString();

            string moticode = motiCookie["StudentCode"].ToString();
            string moticlass = motiCookie["class"].ToString();
            string motibatch = motiCookie["batch"].ToString();
            string Year = motiCookie["Year"].ToString();
            string Sname = motiCookie["Sname"].ToString();
            string trust = motiCookie["trust"].ToString();

            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["Studentname"] = motiName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["StudentCode"] = moticode;
            HttpContext.Current.Session["class"] = moticlass;
            HttpContext.Current.Session["batch"] = motibatch;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }
    [WebMethod]
    public static string InsertEnquiryData(List<string> ilist)
    {
        string strResult = string.Empty;
        string qry = "";
        string ADDCOnfirm = "";
        string Date = "";
        string Date3 = "";
        DateTime Date1 = DateTime.Now;
        DateTime Date2 = DateTime.Now;
        OperationClass operation = new OperationClass();

        try
        {
            Date1 = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Date = Date1.ToString("MM/dd/yyyy");
                Date2 = DateTime.ParseExact(ilist[4], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Date3 = Date2.ToString("MM/dd/yyyy");
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();

            if (ilist[12] == "1")
            {
                
                qry = string.Format(@"if not exists (select * from EnquiryRegistration where Stu_Name='{1}' and Stu_ContactNo='{8}') begin insert into EnquiryRegistration (Date, Stu_Name, gender, Stu_Standard, Stu_DOB, Stu_School, Stu_Age, Parent_Name, Stu_ContactNo, Stu_Address, Stu_Comment, AdmissionConfirm,IsUpdate,Acadmic_year,reference,created_by,created_on,UserId) values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}',{13},'{15}','{16}',getdate(),{18})
                SELECT @@IDENTITY end else begin select -2 end", Date, ilist[1], ilist[2], ilist[3], Date3, ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[14], ilist[15], HttpContext.Current.Session["UserID"], ilist[16], Convert.ToInt32(HttpContext.Current.Session["UserID"]));

            }
            else
            {
                qry = string.Format(@" if exists (select * from EnquiryRegistration where Enq_Id='{13}') 
begin update EnquiryRegistration 
set Date='{0}',Stu_Name='{1}',gender='{2}',Stu_Standard='{3}',Stu_DOB='{4}',Stu_School='{5}',Stu_Age={6},Parent_Name='{7}',
Stu_ContactNo={8},Stu_Address='{9}',Stu_Comment='{10}',AdmissionConfirm={11} where Enq_Id='{13}'
SELECT 2 end else begin select -2 end", Date, ilist[1], ilist[2], ilist[3], Date3, ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[11], ilist[13]);
            }
            strResult = operation.ExecuteScalar4Command(qry);
            qry = string.Format(@"select * from EnquiryRegistration where enq_id={0}", strResult);
            DataTable dt = operation.GetTable4Command(qry);
            HttpContext.Current.Session["save"] = dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return strResult;
    }

    [WebMethod]
    public static string getdestionation()
    {
        string strresult = string.Empty;
        compliment p = new compliment();
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
//        string result = string.Format(@"
//select Distinct(Batch_for) as Class_Name,BatchCode,DENSE_RANK() OVER(ORDER BY Batch_for) AS ID  
//from tblbatchmaster where Acadmic_Year={0} order by BatchCode  ", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        string result = string.Format(@"select distinct Class_Name , id AS ID from Enquiryclass 
where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));

        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;
    }

    class compliment
    {
        public String ConvertDataTableTojSonString(DataTable dataTable)
        {
            System.Web.Script.Serialization.JavaScriptSerializer serializer =
                   new System.Web.Script.Serialization.JavaScriptSerializer();

            List<Dictionary<String, Object>> tableRows = new List<Dictionary<String, Object>>();

            Dictionary<String, Object> row;

            foreach (DataRow dr in dataTable.Rows)
            {
                row = new Dictionary<String, Object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                tableRows.Add(row);
            }
            return serializer.Serialize(tableRows);
        }
    }

    [WebMethod]
    public static List<BusinessEntities> DisplayFeesRegistration()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select Enq_Id,convert(varchar,Date,103) as Date,Stu_Name,gender,Stu_Standard,Convert(varchar,Stu_DOB,103)as Stu_DOB,Stu_School,Stu_Age,Parent_Name,Stu_ContactNo,Stu_Address,Stu_Comment,AdmissionConfirm  from EnquiryRegistration  where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Enqid = Convert.ToInt32(row["Enq_Id"]);
                    business.EnqDate = Convert.ToString(row["Date"]);
                    business.EnyStuName = Convert.ToString(row["Stu_Name"]).ToUpper();
                    if (Convert.ToString(row["gender"]) == "1")
                    {
                        business.Access = "BOY";
                    }
                    else
                    {
                        business.Access = "GIRL";
                    }
                    business.Stdand = Convert.ToString(row["Stu_Standard"]);
                    business.StuDob = Convert.ToString(row["Stu_DOB"]);
                    business.StuSchool = Convert.ToString(row["Stu_School"]).ToUpper();
                    business.StuAge = Convert.ToInt32(row["Stu_Age"]);
                    business.ParentName = Convert.ToString(row["Parent_Name"]).ToUpper();
                    business.ContactNo = Convert.ToString(row["Stu_ContactNo"]);
                    business.StuAddress = Convert.ToString(row["Stu_Address"]).ToUpper();
                    business.StuComment = Convert.ToString(row["Stu_Comment"]).ToUpper();

                    if (Convert.ToString(row["AdmissionConfirm"]) == "1")
                    {
                        business.Confirm = "Yes";

                    }
                    else
                    {
                        business.Confirm = "No";
                    }

                    ilist.Add(business);

                }
            }
        }
        catch (Exception ex)
        {
            return null;

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingExpencesDetailsUpdate(int Enq_Id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string sql = string.Format("select Enq_Id,convert(varchar,Date,103) as Date,Stu_Name,gender,Stu_Standard,convert(varchar,Stu_DOB,103) as Stu_DOB,Stu_School,Stu_Age,Parent_Name,Stu_ContactNo,Stu_Address,Stu_Comment,AdmissionConfirm,form_fee,reference,Form_Number  from EnquiryRegistration  where acadmic_year={0} and Enq_Id={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Enq_Id);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.Enqid = Convert.ToInt32(row["Enq_Id"]);
                    business.EnqDate = Convert.ToString(row["Date"]);
                    business.EnyStuName = Convert.ToString(row["Stu_Name"]).ToUpper();
                   // business.Fax = Convert.ToInt32(row["form_fee"]);
                    business.FormNumber = Convert.ToString(row["reference"]);
                    //if (Convert.ToString(row["gender"]) == "1")
                    //{
                    //    business.Access = "Male";
                    //}
                    //else
                    //{
                    //    business.Access = "Female";
                    //}

                    business.StuGender = Convert.ToDecimal(row["gender"]);
                    business.Stdand = Convert.ToString(row["Stu_Standard"]);
                    business.StuDob = Convert.ToString(row["Stu_DOB"]);
                    business.StuSchool = Convert.ToString(row["Stu_School"]).ToUpper();
                    business.StuAge = Convert.ToInt32(row["Stu_Age"]);
                    business.ParentName = Convert.ToString(row["Parent_Name"]).ToUpper();
                    business.ContactNo = Convert.ToString(row["Stu_ContactNo"]);
                    business.StuAddress = Convert.ToString(row["Stu_Address"]).ToUpper();
                    business.StuComment = Convert.ToString(row["Stu_Comment"]).ToUpper();
                    //if (Convert.ToString(row["AdmissionConfirm"]) == "1")
                    //{
                    //    business.Confirm = "Yes";

                    //}
                    //else
                    //{
                    //    business.Confirm = "No";
                    //}

                    business.StuAddmissionConfirm = Convert.ToInt32(row["AdmissionConfirm"]);
                  //  business.FormNumber = Convert.ToString(row["Form_Number"]);
                    ilist.Add(business);



                }
            }

        }
        catch (Exception ex)
        {
            return null;

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getformfee(string batch)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass op = new OperationClass();
        try
        {
            string statement = string.Format(@"select * from tblformfee where standard='{0}'", batch);
            DataTable dt = op.GetTable4Command(statement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.AccountId = Convert.ToInt32(row["form_fee"]);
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
    public static void viewfile()
    {

        DataTable dtto = (DataTable)(HttpContext.Current.Session["save"]);
        string FileName = "Enquiry";
        string HearderName = "Enquiry Registration";
        Int32 MinusColumn = 0;
        StringBuilder sb = new StringBuilder();
        OperationClass operation = new OperationClass();
        string school = string.Format(@"select * from tblcompanymaster where isselected=1");
        DataTable dt = operation.GetTable4Command(school);


        sb.Append(string.Format(@"<html>

<table border='0' style='text-align:center;' align='center'>
<tr>
<td>&nbsp;</td>
</tr>

<tr>
<td align='center'>
{0}
</td>
</tr>
<tr>
<td align='center'>
{1}
</td>
</tr>



<tr>
<td>&nbsp;</td>
</tr>



</table>
</br>
<table border='0' style='text-align:center;' align='center'>
<tr>

<tr>
<td>&nbsp;</td>
</tr>


<td align='left'>
Receipt No
</td>
<td>:</td>
<td></td>
<td style='width:150px;' align='left'>
{2}
</td>

<td align='left'>
Date 
</td>
<td>:</td>
<td></td>
<td align='left'>
{3}
</td>
</tr>



<tr>
<td align='left'>
Name
</td>
<td>:</td>
<td></td>
<td align='left'>
{4}
</td>

<td align='left'>
Parent Name
</td>
<td>:</td>
<td></td>
<td align='left'>
{5}
</td>
</tr>
<tr>
<td>&nbsp;
</td>
</tr>
<tr>
<td>&nbsp;
</td>
</tr>
<tr>
<td>&nbsp;
</td>
</tr>
<tr>
<td align='left'>
Admin
</td>
<td></td>
<td></td>
<td align='left'>

</td>

<td align='left'>

</td>
<td></td>
<td></td>
<td align='left'>
Signature
</td>
</tr>
</table>
</html>", Convert.ToString(dt.Rows[0]["companyname"]), Convert.ToString(dt.Rows[0]["Address"]), Convert.ToInt32(dtto.Rows[0]["Enq_Id"]), Convert.ToString(dtto.Rows[0]["date"]), Convert.ToString(dtto.Rows[0]["Stu_Name"]), Convert.ToString(dtto.Rows[0]["Parent_Name"]), HttpContext.Current.Session["UserID"]));

        if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

        FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
        FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
        if (ff.Exists)
            ff.Delete();
        if (ff1.Exists)
            ff1.Delete();

        //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + "/" + FileName + ".html", false);
        sw.WriteLine(sb);
        sw.Close();
        sb = null;
    }




}