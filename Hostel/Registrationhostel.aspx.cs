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

public partial class Boarding_Registrationhostel : System.Web.UI.Page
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
    public static List<string> GetstudentCodeByClass(string StudentCode)
   {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatement = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,
batchCode,a.batch_code,
class_name,a.Roll_Number from tbladmissionfeemaster a,tblbatchmaster c where 
a.batch_Code=c.batchcode
and rtrim(ltrim(lower(a.applicant_type)))!='new' and 
(Ltrim(Rtrim(a.surname)) like '{0}%' or Ltrim(Rtrim(a.name)) like '{0}%' or Ltrim(Rtrim(a.Applicant_type)) like '{0}%') and a.Acadmic_Year='{1}'
order by batchCode ;", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " +
                        Convert.ToString(rows["SurName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["batch_code"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["class_name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Roll_Number"]).ToUpper());
                }
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string GetDetailsOnStudentCode(string ID)
    {
        OperationClass opration = new OperationClass();
        Boarding_Registrationhostel br = new Boarding_Registrationhostel();
        string strResult = string.Empty;
        try
        {
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                opration.AcadmicYear();
            
            OperationClass operation = new OperationClass();
            string qry = "";
            qry = string.Format(@"select distinct Applicant_Type as 'Student_Code',a.SurName,a.Name,a.Father_Name,batchCode,
a.roll_number,c.Class ,c.batch_id from tbladmissionfeemaster a,tblbatchmaster c,tblstudentmaster d where a.batch_id=c.batch_id 
and a.acadmic_year={0} and lower(applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0 and applicant_type=convert(varchar,student_code)",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
            DataTable dt = opration.GetTable4Command(qry);
            strResult = br.ConvertDataTableTojSonString(dt);
        }
        catch (Exception ex)
        {
        }
        return strResult;
    }


    [WebMethod]
    public static string GetRoomNo1()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        Boarding_Registrationhostel br = new Boarding_Registrationhostel();
        qry = string.Format(@"select distinct ID ,RoomNo from tblBoarding_RoomMaster where Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = br.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetDetails1(string Id)
    {
        string str = string.Empty;
        string result = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        Boarding_Registrationhostel br = new Boarding_Registrationhostel();
        str = string.Format(@"select Fees,SecurityDeposite from tblBoarding_RoomMaster where ID={0} and Academic_year={1}", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(str);
        result = br.ConvertDataTableTojSonString(dt);
        return result;
    }

    [WebMethod]
    public static string InsertData(string RoomNo, string Date, string StudentCode, string BatchID, string Duration, string Total, string Val, string SecurityDeposite)
    {
        string strResult = string.Empty;
        string qry = "";
        string max = "";
        string returnval = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        try
        {
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                operation.AcadmicYear();
            if (RoomNo != "0")
            {
                max = string.Format(@"if((select count(*) from tblBoarding_HostelRegister where RoomNo='{0}')>=(select maximumstudent from tblBoarding_RoomMaster
where RoomNo='{0}')) begin select 100 end begin select 105 end", RoomNo);
                returnval = operation.ExecuteScalar4Command(max);
                if (returnval == "105")
                {

                    if (Val == "1")
                    {
                        Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                        qry = string.Format(@"insert into tblBoarding_HostelRegister (date,StudentCode,Batch_code,RoomNo,Duration,Total,Academic_year,Created_by,Created_On,SecurityDeposite)
VALUES('{0}', '{1}', '{2}', '{3}', {4}, '{5}',{6}, {7}, GETDATE(),'{8}');
SELECT @@IDENTITY;",
                                Date1,
                                StudentCode,
                                BatchID,
                                RoomNo,
                                Duration,
                                Total,
                                Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                Convert.ToInt32(HttpContext.Current.Session["UserId"]),
                                SecurityDeposite
                                );
                        strResult = operation.ExecuteScalar4Command(qry);
                      
                    }

                }
                else
                {
                    return "100";
                }
            }

            
        }
        catch (Exception ex)
        {

        }
        return strResult;
    }

    [WebMethod]
    public static string DisplayHostelRegistration()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        try
        {
            OperationClass operation = new OperationClass();
            Boarding_Registrationhostel br = new Boarding_Registrationhostel();
            qry = string.Format(@"select distinct RegisterID,isnull(convert(varchar,a.date,103),'')Date,StudentCode,b.BatchCode,c.RoomNo,c.SecurityDeposite,a.Duration,a.Total from tblBoarding_HostelRegister a,tblbatchmaster b,tblBoarding_RoomMaster c where a.batch_code=b.batchcode and a.RoomNo=c.RoomNo and  a.Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = operation.GetTable4Command(qry);
            strResult = br.ConvertDataTableTojSonString(dt);
        }
        catch (Exception ex)
        {

        }
        return strResult;
    }

    [WebMethod]
    public static string EditHostelInfo3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        Boarding_Registrationhostel br = new Boarding_Registrationhostel();
        qry = string.Format(@"select distinct e.RegisterID,ISNULL(CONVERT(varchar,e.date,103),'')as Date, Applicant_Type as 'Student_Code',a.SurName,a.Name,a.Father_Name,batchCode,
a.roll_number,c.Class ,c.batch_id ,e.RoomNo,f.Fees,e.Duration,f.SecurityDeposite,e.Total from tbladmissionfeemaster a,tblbatchmaster c,tblstudentmaster d,tblBoarding_HostelRegister e,tblBoarding_RoomMaster f where a.batch_id=c.batch_id 
and a.acadmic_year={1} and lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and applicant_type=convert(varchar,student_code) and a.Applicant_type=e.StudentCode and e.BatchID=c.Batch_ID and e.RoomNo=f.id and RegisterID={0};", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = br.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    public static string UpdateHostelInfo(string RoomNo, string Date, string StudentCode, string BatchID, string Duration, string Total, string Val, string ID, string SecurityDeposite)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        Boarding_Registrationhostel br = new Boarding_Registrationhostel();
        if (Val == "2")
        {

            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            qry = string.Format(@"update tblBoarding_HostelRegister set date='{0}',StudentCode='{1}',BatchID='{2}',RoomNo='{3}',Duration={4},Total='{5}',Modified_by='{6}',Modified_on = GETDATE() ,SecurityDeposite='{8}' where RegisterID='{7}';
	SELECT '200';", Date1,
                    StudentCode,
                    BatchID,
                    RoomNo,
                    Duration,
                    Total,
                    Convert.ToInt32(HttpContext.Current.Session["UserId"]), ID, SecurityDeposite);
            dt = operation.GetTable4Command(qry);
        }

        strResult = br.ConvertDataTableTojSonString(dt);
        return strResult;
    }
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