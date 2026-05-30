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
using System.Collections.Generic;
using System.Web.Services;
using System.Globalization;
using System.Text;
using System.IO;

public partial class Home_RegistrationCancel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie.Values["UName"].ToString();
            string AC = myCookie.Values["AC"].ToString();
            string UI = myCookie.Values["UI"].ToString();
            string Yr = myCookie.Values["Year"].ToString();
            string tr = myCookie.Values["trust"].ToString();
            string Ac = myCookie.Values["Access"].ToString();
            string sn = myCookie.Values["Sname"].ToString();
            //string GI = myCookie.Values["GI"].ToString();
            string Name = myCookie.Values["Name"].ToString();
            //   string GN = myCookie.Values["GN"].ToString();


            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;
            HttpContext.Current.Session["Year"] = Yr;
            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["trust"] = tr;
            HttpContext.Current.Session["Access"] = Ac;
            HttpContext.Current.Session["Sname"] = sn;
            HttpContext.Current.Session["Name"] = Name;
            // HttpContext.Current.Session["GroupID"] = GI;
            // HttpContext.Current.Session["GroupName"] = GN;

        }
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
        if (Session["Acadmicyear"] == null)
        {
            Response.Redirect("~/Master/CompanyMaster.aspx", false);
            return;
        }

    }
    [WebMethod]
    public static string InsertupdateBus(string Applicant_No, string Remark, string doc, string rbt, string BusId, string endmonth, string Total, string totalfee)
    {
        string strResult = "Error";
        DateTime enddate;
        int d = 0, d1 = 0, endmnth = 0, d2 = 0,tlmnth=0;
        OperationClass operationclass = new OperationClass();
       // DateTime todaydate = DateTime.Parse(doc);

        //int m = todaydate.Month; 
        enddate = DateTime.ParseExact(doc, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        doc = enddate.ToString("MM/dd/yyyy");

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            endmnth = 12;
            DateTime date = new DateTime();
            //DateTime todaydate = DateTime.Now;
       
            int m = enddate.Month; 

          
          //  int[] month = new int[12] { 4, 5, 6, 7, 8, 9, 10, 11, 12, 1, 2, 3 };
            int[] month = new int[12] { 6, 7, 8, 9, 10, 11, 12, 1, 2, 3,4,5 };
            for (int i = 0; i < month.Length; i++)
            {
                if (m == month[i])
                {
                    d1 = i + 1;
                    break;
                }
            }
        

            string insertstatement = "";
            if (rbt == "1")
            {
            string sql1 = string.Format(@"select isnull(Applicant_No,0) Applicant_No,isnull(sum(No_month_fees),0) No_month_fees from tblfeemaster where Acadmic_Year={0} and Applicant_No={1}  
              and Fee_Type=11 and (IsCancelled=0 or IsCancelled is null)  group by Applicant_No", HttpContext.Current.Session["Year"], Applicant_No);
            DataTable dt1 = new DataTable();
            dt1 = operationclass.GetTable4Command(sql1);
            if (dt1.Rows.Count > 0)
            {
                string sql2 = string.Format(@"select startmonth from tblStudentRegisterforBus  where applicant_type={0} and (IsCanceled=0 or IsCanceled is null) and Acadmic_year={1}", Applicant_No, HttpContext.Current.Session["Year"]);

                DataTable dt2 = new DataTable();
                dt2 = operationclass.GetTable4Command(sql2);

                if (dt2.Rows.Count > 0)
                {
                    tlmnth = (Convert.ToInt16(dt2.Rows[0]["startmonth"]) + Convert.ToInt16(dt1.Rows[0]["No_month_fees"]) - 1);
                }
               
                    if (tlmnth == d1)
                    {
                        insertstatement = string.Format(@"if  exists(select * from tblStudentRegisterforBus where applicant_type='{1}' and acadmic_year={2} and ID={5})
Begin  Update  tblStudentRegisterforBus set
Modified_on=Getdate(),Modified_by='{0}',IsCanceled=1,Remark='{3}',DateOfCancel='{4}',emonth='{6}',Totalmonth={7},BFees={8}   where applicant_type='{1}' and acadmic_year={2} and (IsCanceled=0 or IsCanceled is null)  and ID={5}
select 150 end else begin select 50 end 
", Convert.ToInt32(HttpContext.Current.Session["UserID"]),
         Applicant_No, Convert.ToInt32(HttpContext.Current.Session["year"]), Remark, doc, BusId, endmonth, Total, totalfee);

                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        string updatefeemaster = string.Format(@"if exists(select * from tblfeemaster where Acadmic_Year={0} and (IsCancelled=0 or IsCancelled is  null)   and Applicant_No={1} and Fee_Type=11 )
Begin Update tblfeemaster set IsCancelled=1 where   Acadmic_Year={0} and Fee_Type=11 and Applicant_No={1} and (IsCancelled=0 or IsCancelled is  null ) select 150 end else begin select 50 end", HttpContext.Current.Session["Year"], Applicant_No, BusId);
                        string s = operationclass.ExecuteScalar4Command(updatefeemaster);
                    }
                    else { strResult = "20"; }
                   
            }
            //else { strResult = "20"; }
            }
       else {
                    insertstatement = string.Format(@"if  exists(select * from tblStudentRegisterforBus where applicant_type='{1}' and acadmic_year={2} and IsCanceled=1 and ID={5})
Begin  Update  tblStudentRegisterforBus set
Modified_on=Getdate(),Modified_by='{0}',IsCanceled=1,Remark='{3}',DateOfCancel='{4}',emonth='{6}',Totalmonth={7},BFees={8}  where applicant_type='{1}' and acadmic_year={2} and IsCanceled=1  and ID={5}
select 250 end else begin select 50 end 
", Convert.ToInt32(HttpContext.Current.Session["UserID"]),
        Applicant_No, Convert.ToInt32(HttpContext.Current.Session["year"]), Remark, doc, BusId, endmonth, Total, totalfee);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                    string updatefeemaster = string.Format(@"if exists(select * from tblfeemaster where Acadmic_Year={0} and IsCancelled=1   and Applicant_No={1} and Fee_Type=11 )
Begin Update tblfeemaster set IsCancelled=1 where   Acadmic_Year={0} and Fee_Type=11 and Applicant_No={1} and IsCancelled=1  select 150 end else begin select 50 end", HttpContext.Current.Session["Year"], Applicant_No,BusId);
                    string s = operationclass.ExecuteScalar4Command(updatefeemaster);

                }
                }
        catch (Exception ex)
        {
            return ex.Message;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (student.Trim() != "")
            {
                string sqlgetstudent = string.Format(@"select distinct a.applicant_type, a.surname,a.name,a.father_name,
a.batch_code,a.class_name,isnull(a.gr_number,0) gr_number,a.roll_number,a.division,b.Destination,Convert(varchar(20),b.ServiceStart,103) ServiceStart,b.Totalmonth,b.Smonth,b.BFees from tbladmissionfeemaster a,tblStudentRegisterforBus b
 where lower(a.applicant_type)!='new' and  a.acadmic_year=b.acadmic_year and
a.applicant_type='{0}' and a.acadmic_year={1} and isnull(a.iscancelled,0)=0 and a.applicant_type=b.applicant_type",
                       student, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dtadmission = operation.GetTable4Command(sqlgetstudent);
                string address = operation.ExecuteScalar4Command(string.Format(@"select Res_Address from tblstudentmaster where Student_Code={0} ", student));
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        string StudentID = operation.ExecuteScalar4Command(string.Format(@"select distinct ID from tblStudentRegisterforBus  
where applicant_type='{1}' and roll_number='{2}' and acadmic_year={0}",
                              Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["applicant_type"]), Convert.ToInt32(row["roll_number"])));
                        bussiness.ID = Convert.ToInt32(StudentID);
                        bussiness.StudentCode = Convert.ToString(row["applicant_type"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.strClass = Convert.ToString(row["class_name"]);
                        bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.Destination = Convert.ToString(row["Destination"]);
                        bussiness.ServiceTax = Convert.ToString(row["ServiceStart"]);
                        bussiness.Total_Workbook= Convert.ToString(row["Totalmonth"]);
                        bussiness.Status = Convert.ToString(row["Smonth"]);
                        bussiness.FeeType = Convert.ToString(row["BFees"]);
                        bussiness.Address = address;
                        ilist.Add(bussiness);
                    }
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
    public static string GetStudentCodeFromRef(string RefNO)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

        strResult = operation.ExecuteScalar4Command(selectStatement);

        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> Getbusdetail(string no)
    {
        string busdetail = "";
        OperationClass op = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        compliment p = new compliment();
        string selectstatement = string.Format(@"select ID,Source,Destination,bus_no,Amount from tblbusmaster where bus_no={0} and Acadmic_year={1}", no, HttpContext.Current.Session["Year"]);

        DataTable dt = op.GetTable4Command(selectstatement);
        busdetail = p.ConvertDataTableTojSonString(dt);
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetSource()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct Source From tblbusmaster where  
Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.Source = Convert.ToString(row["Source"]);

                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception l)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<string> GetDestination(string Destination)
    {

        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            DataTable dt = operation.GetTable4Command(string.Format(@"select Distinct Destination From tblbusmaster where  
Acadmic_Year={0} and lower(Destination) like '{1}%'", Convert.ToInt32(HttpContext.Current.Session["Year"]), Destination));
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Destination"]));
            }
        }
        catch (Exception l)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBusFee(string Source, string Destination)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            if (Source.Trim() != "" && Destination.Trim() != "")
            {
                string sqlgetstudent = string.Format(@"select distinct Amount from tblbusmaster 
where source='{0}' and Destination='{1}' and acadmic_year={2} ",
                       Source, Destination, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                DataTable dtadmission = operation.GetTable4Command(sqlgetstudent);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.Amount = Convert.ToDecimal(row["Amount"]);

                        ilist.Add(bussiness);
                    }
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
    public static List<BusinessEntities> Getbusdetails(string busno)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        int no = Convert.ToInt32(busno);
        try
        {
            if (busno.Trim() != "")
            {
                string sqlgetstudent = string.Format(@"select ID,Source,Destination,bus_no,Amount from tblbusmaster where bus_no={0} and Acadmic_year={1}", no, HttpContext.Current.Session["Year"]);

                DataTable dtadmission = operation.GetTable4Command(sqlgetstudent);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.ID = Convert.ToInt32(row["bus_no"]);
                        bussiness.Name = Convert.ToString(row["Source"]);
                        bussiness.Destination = Convert.ToString(row["Destination"]);
                        bussiness.Amount = Convert.ToInt32(row["Amount"]);
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }
    //[WebMethod]
    //public static List<BusinessEntities> Getbusdetails(string code)
    //{ 
    //    OperationClass op= new OperationClass();
    //    List<BusinessEntities> ilist =new List<BusinessEntities>();
    //    try {
    //        string budetail = string.Format(@"select Source from tblbusmaster ");
    //        DataTable dt = op.GetTable4Command(budetail);
    //        if (dt.Rows.Count > 0) {
    //            foreach (DataRow row in dt.Rows) {
    //                BusinessEntities b = new BusinessEntities();
    //                b.Name = Convert.ToString(row["Source"]);
    //                ilist.Add(b);
    //            }

    //        }

    //        }
    //    catch (Exception e)
    //    {
    //        return null;
    //    }
    //    return ilist;
    //}


    [WebMethod]
    public static List<BusinessEntities> GetDetails(string code)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
            string sqladmisson = "";
            DateTime today = new DateTime();
            if (code == "0")
            {
                sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.gr_number,
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',upper(surname)surname,Roman_Keyword+'/'+upper(a.Division)  'Std',b.batchcode 'Batch',Convert(varchar(20),ServiceStart,103) ServiceStart,
upper(Destination) Destination,Busfee,startmonth,endmonth,BFees,Cur_address,a.Serialno,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,upper(a.Remark)Remark,Convert(varchar(20),a.DateOfCancel,103 ) DateOfCancel,upper(Smonth)Smonth ,upper(emonth) emonth 
from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c
where a.class_name=b.class_name and applicant_type=student_code and a.division=b.division and a.batch_code=b.BatchCode and a.acadmic_year={0} and and a.batch_code in ({1}) and IsCanceled=1
", Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);
        }
            else{
                sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.ID,a.gr_number,
isnull(convert(varchar,a.registrationdate,103),'') registrationdate,
upper(surname) 'surname',upper(name) 'name',upper(Father_Name) 'Father_Name',a.class_name 'STD',upper(a.Division) as 'DIV',
b.batchcode 'Batch',isnull(d.ID,0)ID,upper(d.stopname) stopname,Busfee,startmonth,endmonth,Cur_address,Convert(varchar(20),ServiceStart,103) ServiceStart,
Totalmonth,Smonth,emonth,BFees,a.Serialno,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number,a.Remark,Convert(varchar(20),a.DateOfCancel,103 ) DateOfCancel    
from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c,tblbusdetailsinfo d
where a.class_name=b.class_name and applicant_type=student_code and a.division=b.division and a.acadmic_year={0} and a.batch_code in ({2}) and a.ID='{1}'   and a.Destination=d.stopname  and a.batch_code=b.BatchCode and IsCanceled=1
", Convert.ToInt32(HttpContext.Current.Session["Year"]), code, BatchCodeList);
        }
            DataTable dtadmission = operation.GetTable4Command(sqladmisson);
            DateTime date = new DateTime();
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["cancelregisterbusstudent"] = dtadmission;
                if (code == "0")
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {

                        BusinessEntities bussiness = new BusinessEntities();
                        string StudentID = operation.ExecuteScalar4Command(string.Format(@"select distinct ID from tblStudentRegisterforBus  
where applicant_type='{1}' and roll_number='{2}' and acadmic_year={0}",
                               Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToString(row["Code"]), Convert.ToInt32(row["roll_number"])));
                        bussiness.ID = Convert.ToInt32(StudentID);
                        bussiness.StudentCode = Convert.ToString(row["Code"]).Trim();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch"]);
                        bussiness.Amount = Convert.ToDecimal(row["Busfee"]);
                        bussiness.Destination = Convert.ToString(row["Destination"]);
                        bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                        bussiness.ServiceTax = Convert.ToString(row["Serialno"]);
                        bussiness.CompanyAddress = Convert.ToString(row["Cur_address"]);
                       // bussiness.DueDate = Convert.ToString(row["Totalmonth"]);
                        bussiness.EnqDate = Convert.ToString(row["ServiceStart"]);
                        bussiness.AdditionalFee = Convert.ToDecimal(row["BFees"]);
                        bussiness.Caste = Convert.ToString(row["DateOfCancel"]);
                        bussiness.Remark1 = Convert.ToString(row["Remark"]);
                        bussiness.Busfee = Convert.ToDecimal(row["BFees"]);
                        bussiness.School = Convert.ToString(row["emonth"]);
                        bussiness.SC4 = Convert.ToString(row["Smonth"]);
                        ilist.Add(bussiness);
                    }
                }
                else
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        date = DateTime.ParseExact(Convert.ToString(row["ServiceStart"]), "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                        string startdate = date.ToString("MMMM");
                        string yr = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where CompanyCode={0}", HttpContext.Current.Session["Year"]));
                        string[] yr1 = yr.Split('-');
                        string year = yr1[0];
                        string y = year.Substring(year.Length - 2);
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.ID = Convert.ToInt32(row["ID"]);
                        bussiness.StudentCode = Convert.ToString(row["Code"]).Trim();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.FatherName = Convert.ToString(row["Father_Name"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch"]);
                        bussiness.Division = Convert.ToString(row["DIV"]);
                        bussiness.Amount = Convert.ToDecimal(row["Busfee"]);
                        bussiness.Jan = Convert.ToInt32(row["ID1"]);
                        bussiness.Destination = Convert.ToString(row["stopname"]);
                        bussiness.Date = Convert.ToString(row["registrationdate"]);
                        bussiness.EmailAddress = Convert.ToString(row["Smonth"]);
                        bussiness.ATD = Convert.ToString(row["emonth"] == DBNull.Value ? "" : row["emonth"]);
                        bussiness.CompanyAddress = Convert.ToString(row["Cur_address"]);
                        bussiness.DueDate = Convert.ToString(row["Totalmonth"]);
                        bussiness.EnqDate = Convert.ToString(row["ServiceStart"]);
                        bussiness.AdditionalFee = Convert.ToDecimal(row["BFees"]);
                        bussiness.Caste = Convert.ToString(row["DateOfCancel"]);
                        bussiness.Remark1 = Convert.ToString(row["Remark"]);

                        ilist.Add(bussiness);
                    }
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
    public static string DeleteStudentDetails(string code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string val = "0";
        string sql = "";
        try
        {
            if (code == "0")
                val = "0";
            else
                sql = string.Format("delete from tblStudentRegisterforBus where ID={0} and acadmic_year={1} select {0}", code, Convert.ToInt32(HttpContext.Current.Session["year"]));
            val = opration.ExecuteScalar4Command(sql);
        }
        catch (Exception)
        {
        }
        return val;
    }

    [WebMethod]
    public static void ViewFile(string applicanttype)
    {
        try
        {
            OperationClass operation = new OperationClass();
            // string sql = string.Format(@"Select * from tblstudentmaster where Student_Code={0} ", applicanttype);
            // DataTable stududentbus= operation.GetTable4Command(sql);
            //   HttpContext.Current.Session["registerbusstudent"] = stududentbus;
            DataTable dtmain = (DataTable)HttpContext.Current.Session["cancelregisterbusstudent"];
            createhtmlforregsterbus(dtmain, "studentregisterform", "Student Register For Bus");

        }
        catch (Exception)
        {
            throw;
        }

    }
    public static string createhtmlforregsterbus(DataTable dt, string FileName, string HearderName)
    {

        StringBuilder sb = new StringBuilder();
        try
        {
            string date = System.DateTime.Today.ToString("dd/MM/yyyy");
            //   string address = Convert.ToString(dt.Rows[0]["Address"]);
            //     string name = Convert.ToString(dt.Rows[0]["Name"]);
            DataTable dtfeedetails = new DataTable();
            //   string sql = string.Format(@"Select * from tblfeemaster where Acadmic_Year={1} and Applicant_No={0}", Convert.ToInt16(dt.Rows[0][""]), HttpContext.Current.Session["Year"]);
            OperationClass operation = new OperationClass();
            // dtfeedetails = operation.GetTable4Command(sql);
            sb.Append("   <div>");
            sb.Append("   <table border='0' cellspacing='0' cellpadding='0' style='margin: auto;'>");
            sb.Append("       <tbody>");
            sb.Append("           <tr>");
            sb.Append("               <td width='197' rowspan='2' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       <img");
            sb.Append("                           width='61'");
            sb.Append("                           height='71'");
            sb.Append("                           src=\'../Images/IRIS_LOGO.jpg\'");
            sb.Append("                       />");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='590' valign='top'>");
            //s sb.Append("<tr><td  style='width:100%; text-align:center;font-size: 11px;white-space: nowrap;overflow: hidden;' colspan='4'><h1 style='HEIGHT: 15px;'><u style='margin-left: -191px;'> " + "IRIS INTERNATIONAL SCHOOL" + "</u></h1></td></tr>");
            sb.Append("                   <p style='font-family:Arial Black;font-size: 24px; font-style: normal; font-variant: normal; font-weight: 700; line-height: 26.4px;  '>");
            sb.Append("                       IRIS INTERNATIONAL SCHOOL");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("           <tr>");
            sb.Append("               <td width='590' valign='top'>");
            sb.Append("                   <p style='    margin-block-end: 0px;' ><b>");
            //sb.Append("                       NALASOPARA (EAST) CBSE Aff. No. 1131176");
            sb.Append("                     NALASOPARA (EAST)</b><b style='margin-left: 72px'>");
            sb.Append("         CBSE Aff. No. 1131176             </b>");
            sb.Append("                   </p>");
            sb.Append("                   <p style='margin-left: 50px; font-weight: bolder; margin-top: 1px;'>");
            sb.Append("                       (We are SCHOOL with very NEW concept)");
            sb.Append("                   </b></p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("       </tbody>");
            sb.Append("   </table>");
            sb.Append("   <p style='text-align:center;border-top:solid 2px;'>");
            sb.Append("       <b><u>CANCELLATION FORM FOR SCHOOL BUS SERVICE</u></b>");
            sb.Append("       <b><u>PAGE NOT READY</u></b>");
            sb.Append("   </p>");
           


            sb.Append("</table>");
            //  sb.Append("<body onload='window.print()'>");

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception ex)
        {

        }

        return FileName + ".html";
    }
    public static string NumberToText(int number, bool isUK)
    {
        if (number == 0) return "Zero";
        string and = isUK ? "and " : ""; // deals with UK or US numbering
        if (number == -2147483648) return "Minus Two Billion One Hundred " + and +
        "Forty Seven Million Four Hundred " + and + "Eighty Three Thousand " +
        "Six Hundred " + and + "Forty Eight";
        int[] num = new int[4];
        int first = 0;
        int u, h, t;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (number < 0)
        {
            sb.Append("Minus ");
            number = -number;
        }
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine" };
        string[] words1 = { "Ten", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
        string[] words2 = { "Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ", "Seventy ", "Eighty ", "Ninety " };
        string[] words3 = { "Thousand ", "Million ", "Billion " };
        num[0] = number % 1000;           // units
        num[1] = number / 1000;
        num[2] = number / 1000000;
        num[1] = num[1] - 1000 * num[2];  // thousands
        num[3] = number / 1000000000;     // billions
        num[2] = num[2] - 1000 * num[3];  // millions
        for (int i = 3; i > 0; i--)
        {
            if (num[i] != 0)
            {
                first = i;
                break;
            }
        }
        for (int i = first; i >= 0; i--)
        {
            if (num[i] == 0) continue;
            u = num[i] % 10;              // ones
            t = num[i] / 10;
            h = num[i] / 100;             // hundreds
            t = t - 10 * h;               // tens
            if (h > 0) sb.Append(words0[h] + "Hundred ");
            if (u > 0 || t > 0)
            {
                if (h > 0 || i < first) sb.Append(and);
                if (t == 0)
                    sb.Append(words0[u]);
                else if (t == 1)
                    sb.Append(words1[u]);
                else
                    sb.Append(words2[t - 2] + words0[u]);
            }
            if (i != 0) sb.Append(words3[i - 1]);
        }
        return sb.ToString().TrimEnd();
    }

    [WebMethod]
    public static string getdestionation()
    {
        string strresult = string.Empty;
        compliment p = new compliment();
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        string result = string.Format(@"select Distinct ID as id, Destination from tblbusmaster where Acadmic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;
    }

    [WebMethod]
    public static string getbusno()
    {
        string strresult = string.Empty;
        compliment p = new compliment();
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        string result = string.Format(@"select ID,bus_no from tblbusmaster where Acadmic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;
    }
    [WebMethod]
    public static string fngetstopname()
    {
        string strresult = string.Empty;
        compliment p = new compliment();
        BusinessEntities business = new BusinessEntities();
        OperationClass op = new OperationClass();
        string result = string.Format(@"select ID,bus_no from tblbusmaster where Acadmic_Year={0} ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt = op.GetTable4Command(result);
        result = p.ConvertDataTableTojSonString(dt);
        return result;
    }
    [WebMethod]
    public static string getstopname(string stop)
    {
        string busno = "";
        OperationClass op = new OperationClass();
        string re = stop;

        string[] findstop = re.Split(' ');
        foreach (string ro in findstop)
        {

            re = string.Format(@"select id from tblbusdetailsinfo where stopname like '%{0}%';", ro);
            string busdetails = op.ExecuteScalar4Command(re);
            if (busdetails != "") { busno = busdetails; }

        }


        return busno;
    }


    [WebMethod]
    public static List<string> Getstopnames(string sstop)
    {
        List<string> ilist = new List<string>();
        OperationClass op = new OperationClass();
        try
        {
            string select = "";
            select = string.Format(@"select id,Serialno,RTORegistrationNo,stopname,Driver_Name,Attendant_Name,distance from tblbusdetailsinfo where stopname like '{0}%';", sstop);
            DataTable dt = op.GetTable4Command(select);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow Rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(Rows["Serialno"]).ToUpper() + "|" + Convert.ToString(Rows["stopname"]).ToUpper() + "|" + Convert.ToString(Rows["id"]).ToUpper() + "|" + Convert.ToString(Rows["distance"]).ToUpper() + "|" + Convert.ToString(Rows["Driver_Name"]) + "|" + Convert.ToString(Rows["Attendant_Name"]));
                }
            }

        }
        catch (exception ex) { }

        return ilist;
    }


    //    [WebMethod]
    //    public static string GetStudentCodeFromRef(string RefNO)
    //    {
    //        string strResult = "";
    //        OperationClass operation = new OperationClass();
    //        string selectStatement = string.Format(@"If Exists(Select * from tblstudentmaster where Ref_No='{0}')
    //begin Select Student_Code from tblstudentmaster where Ref_No='{0}' end else begin select -10 end", RefNO);

    //        strResult = operation.ExecuteScalar4Command(selectStatement);

    //        return strResult;
    //    }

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
    public static List<string> getmonth(string month,string smonth)
    {
        //string[] dt;
        //dt = month.Split('/');
        BusinessEntities business = new BusinessEntities();
        List<string> ilist = new List<string>();
        DateTime m = DateTime.ParseExact(month, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        int d1=0, d2=0;
        string mo = m.ToString("MMMM");
        int m1 = m.Month;
        int year = m.Year;
        string yr = Convert.ToString(year);
        string y = yr.Substring(yr.Length - 2);
        DateTime sm = DateTime.ParseExact(smonth, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        string smo = sm.ToString("MMMM");
        int m2 = sm.Month;
        //int syear = sm.Year;
       // string syr = Convert.ToString(syear);
        //string sy = syr.Substring(syr.Length - 2);
        //int[] mnth = new int[12] { 4, 5, 6, 7, 8, 9, 10, 11, 12, 1, 2, 3 };
        int[] mnth = new int[12] { 6, 7, 8, 9, 10, 11, 12, 1, 2, 3 ,4,5};
        for (int i = 0; i < mnth.Length; i++)
        {
            if (m1 == mnth[i])
            {
                d1 = i + 1;
                break;
            }
        }
        for (int i = 0; i < mnth.Length; i++)
        {
            if (m2 == mnth[i])
            {
                d2 = i + 1;
                break;
            }
        }

        int totalmonth = 0;
        totalmonth = (d1-d2)+1;
        //  string totalmonth=(5-Convert.ToInt32(dt[1]))+1;
        //string[] ttlmnth = { "MARCH", "FEBRUARY", "JANUARY", "DECEMBER", "NOVEMBER", "OCTOBER", "SEPTEMBER", "AUGUST", "JULY", "JUNE", "MAY", "APRIL" };
        //for (int i = 0; i < ttlmnth.Length; i++)
        //{
        //    if (mo.ToUpper() == ttlmnth[i])
        //    {                            //it wil calculate total month .month start from april. eg: student
        //        totalmonth = i + 1;                                      //pay month of march then it will calulate month start march as 1 month. if feburuary then it will  
        //        break;                                                  //go in loop and caluculate 2 where it array start from march and go to february.
        //    }                                                         //it will calcute 1 from array and will add 1 then it become 2. it caculate month from array to till that month and add 1 in that and return result.
        //}
        //if (m1 > 3)
        //{
        //    totalmonth = (m1 - 4) + 1;
        //}
        //else
        //{
        //    m1 = m1 + 12;
        //    totalmonth = (m1 - 4) + 1;
        //}
        mo = mo + "-" + y;
        ilist.Add(mo);
        ilist.Add(Convert.ToString(totalmonth));
        //business.BankName = mo;
        //business.BatchCodeNEW = Convert.ToString(totalmonth);
        //ilist.Add(business); 
        return ilist;
    }
    [WebMethod]
    public static string getyr()
    {
        string yr = Convert.ToString(HttpContext.Current.Session["Year"]);
        string sql = string.Format(@"select acadmicyear from tblcompanymaster where CompanyCode={0}", yr);
        OperationClass op = new OperationClass();
        string y = op.ExecuteScalar4Command(sql);
        string[] spyear = y.Split('-');
        string year = spyear[1];
        string r = year.Substring(year.Length - 2);
        string yearlast = spyear[0];
        string rlast = year.Substring(year.Length - 2);
        return r;
    }
    [WebMethod]
    public static string getfee(string busid, string noofmonth)
    {
        string bus;
        OperationClass op = new OperationClass();
        string sql = string.Format(@"select fare from tblbusdetailsinfo where id={0} and Acadmic_year={1}", busid, HttpContext.Current.Session["Year"]);
        string busfee = op.ExecuteScalar4Command(sql);
        busfee = Convert.ToString(Convert.ToInt32(noofmonth) * Convert.ToInt32(busfee));
        return busfee;
    }
    [WebMethod]
    public static string getfee1(string busid, string noofmonth)
    {
        string fee;
        OperationClass op = new OperationClass();
        string sql = string.Format(@"select BusFee from tblStudentRegisterforBus  
where ID='{0}'  and acadmic_year={1}", busid, HttpContext.Current.Session["Year"]);
        string busfee = op.ExecuteScalar4Command(sql);
        fee = Convert.ToString(Convert.ToDecimal(noofmonth) * Convert.ToDecimal(busfee));
        return fee;
    }
    //public static List<string> getdetails(string code){
    //    string sql;
    //    sql = string.Format(@"select * from tblStudentRegisterforBus  where applicant_type={0}", code);
    //      OperationClass op = new OperationClass();
    //      DataTable busdetails = op.GetTable4Command(sql);

    //    return 
    //}
}