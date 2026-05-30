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
using System.IO;
using System.Text;
using System.Web.Services;
using System.Globalization;
using System.Threading;

public partial class Document_BonafiedCertificate : System.Web.UI.Page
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
        if (!IsPostBack)
        {
            HttpContext.Current.Session["student_for_bonafide"] = 0;
            if (Request.QueryString["jaanu"] != null || Request.QueryString["moticode"] != null)
            {               
                HttpContext.Current.Session["student_for_bonafide"] = Convert.ToString(Request.QueryString["jaanu"]==null ? Request.QueryString["moticode"] : Request.QueryString["jaanu"]);
            }

        }
        }

    [WebMethod]
    public static List<BusinessEntities> Getstudentmoti(string moticode)
    {
        List<BusinessEntities> moti = new List<BusinessEntities>();
        OperationClass babu = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct Student_Code,a.SurName +' '+ a.Name + ' '+ a.Father_Name as Name,Class_name,b.batch_code,division from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode)    and convert(varchar,student_code)=applicant_type 
and a.student_code='{1}'  and b.acadmic_year={0} and isnull(iscancelled,0)!=1 and batch_for=class_name order by student_code", Convert.ToInt32(HttpContext.Current.Session["Year"]), moticode);

            DataTable dt = babu.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow no in dt.Rows)
                {
                    BusinessEntities sona = new BusinessEntities();
                    sona.Applicant = Convert.ToString(no["Student_Code"]);
                    sona.BatchCode = Convert.ToString(no["batch_code"]);
                    sona.Name = Convert.ToString(no["Name"]);
                    sona.Caste = Convert.ToString(no["class_name"]);
                    sona.Division = Convert.ToString(no["Division"]);
                    moti.Add(sona);
                }
            }
        }

        catch (Exception es)
        {

        }
        return moti;
    }


    [WebMethod]
    public static string CreateLeavingRequestForm(DataTable dt, string strNo)
    {
        string strmsg = "Error"; decimal discountamount = 0, BalanceFee = 0;
        try
        {
            OperationClass operation = new OperationClass();

            string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Master" : "Miss";
            string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "His" : "Her";

            if (dt != null)
                if (dt.Rows.Count > 0)
                {
                    string totalpaid = operation.ExecuteScalar4Command(string.Format(@"select
(select (Fee_Paid - (isnull(uniform_fee,0)*noofuniformset) - (isnull(book_fee,0)*noofbookset)) from tbladmissionfeemaster where applicant_type='{1}' and acadmic_year={0})
+
(select isnull(sum(receipt_amount),0)+isnull(Discount,0)- isnull(sum(penalty_amount),0) from tblfeemaster   
where convert(varchar,applicant_no)={1} and acadmic_year={0} and fee_type in(3,9,4,12,13) and isnull(isbounced,0)!=1 group by Discount)",
                      Convert.ToInt32(HttpContext.Current.Session["year"]), Convert.ToInt32(dt.Rows[0]["applicant_type"])));

                    if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 2)
                        discountamount = (Convert.ToDecimal(dt.Rows[0]["discount"]) / 100) * Convert.ToDecimal(dt.Rows[0]["Total"]);

                    else if (Convert.ToInt32(dt.Rows[0]["TrustDiscount"]) == 1)
                        discountamount = Convert.ToDecimal(dt.Rows[0]["discount"] == "" ? "0.00" : dt.Rows[0]["discount"]);
                    else
                        discountamount = 0;

                    BalanceFee = decimal.Round(Convert.ToDecimal(dt.Rows[0]["total_fee"]) - Convert.ToDecimal(Convert.ToDecimal(discountamount.ToString() == "" ? "0" : discountamount.ToString()) + Convert.ToDecimal(totalpaid == "" ? "0" : totalpaid)));

                    DataSet ds = new DataSet();
                    ds = new LeavingRequest();
                    DataRow dr1 = ds.Tables["LeavingRequestForm"].NewRow();

                    dr1["RefNo"] = Convert.ToString(strNo);
                    dr1["Surname"] = Convert.ToString(dt.Rows[0]["surname"]).Trim();
                    dr1["Name"] = Convert.ToString(dt.Rows[0]["fullname"]).ToUpper();
                    dr1["Std"] = Convert.ToString(dt.Rows[0]["class"]).ToUpper();
                    dr1["Div"] = Convert.ToString(dt.Rows[0]["division"]).ToUpper();
                    dr1["RollNo"] = Convert.ToString(dt.Rows[0]["roll_number"]);
                    dr1["MobileNo"] = Convert.ToString(dt.Rows[0]["Father_Mobile_number"]);
                    dr1["GrNo"] = Convert.ToString(dt.Rows[0]["Gr_Number"]);
                    dr1["Total"] = "0";
                    dr1["Paid"] = decimal.Round(Convert.ToDecimal(BalanceFee));
                    ds.Tables["LeavingRequestForm"].Rows.Add(dr1);
                    HttpContext.Current.Session["LeavingRequest"] = ds;

                    DataTable dta = ds.Tables[0];
                    HttpContext.Current.Session["LeavingRequestForm"] = dta;
                    if (dta.Rows.Count > 0)
                        operation.createLeavingRequestinHtml(dta, "LeavingRequest", "Leaving Request Form");
                    strmsg = "Success";
                }
        }

        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    [WebMethod]
    public static string CreateBonafiedRequestForm1(string studentcode, int Type, string BonName,string BonReason)
    {
        string strmsg = "Error";
        string strNo = "";
        Int32 inc;
        
        OperationClass operation = new OperationClass();
        try
        {
            int code = Convert.ToInt32(HttpContext.Current.Session["Year"]);
            //string year = "select SUBSTRING(acadmicyear,1,4) from tblcompanymaster where CompanyCode='+code+' ";

            string year = operation.ExecuteScalar4Command(string.Format(@"select SUBSTRING(acadmicyear,1,4) from tblcompanymaster where CompanyCode={0}", code));

            string maxbon = operation.ExecuteScalar4Command(string.Format(@"select isnull(MAX(bonno),0) from tblbonafieddetails where acadmic_year={0}", code));
            if (maxbon !="0")
            {
              inc = Convert.ToInt32((maxbon.Substring(4))) + 1;
            }
            else 
            {
                inc = 1;
            }
            //inc += 1;
            string BonNo = string.Concat(year, Convert.ToString(inc));

//            Int32 BonNo = Convert.ToInt32(operation.ExecuteScalar4Command(string.Format(@"if   exists (select * from tblbonafieddetails where acadmic_year={1})
//begin  
//select (select max(bonNo)  from tblbonafieddetails where acadmic_year={1})+1 
//end 
//else 
//begin
//select '{0}'+ '1' 
//end", year, System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));
           

            DataTable dt = operation.GetTable4Command(string.Format(@"
select distinct applicant_type, upper(a.name) name,upper(a.surname) surname,b.total_fee 'Total',a.total_fee,isdiscount,
isnull(trustdiscount,0) 'TrustDiscount',isnull(discount_fee,0) 'discount',
upper(a.name) +' '+upper(a.father_name) +' '+upper(a.surname) as'fullname',a.class_name,upper(a.division) division,acadmicyear,b.BatchCode,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Gr_Number,a.roll_number,a.batch_code,Roman_Keyword 'class',d.Father_Mobile_number
from tbladmissionfeemaster a,tblstudentmaster d,tblbatchmaster b,tblcompanymaster c,tblclassmaster e where a.applicant_type=convert(varchar(10),d.student_code) and a.class_name=e.class_name 
and a.Acadmic_Year=b.Acadmic_Year and a.Class_name=b.Batch_for and a.division=e.division and a.acadmic_year = c.CompanyCode and a.batch_code=b.batchcode and d.student_code={0} and b.acadmic_year={1} and isnull(iscancelled,0)=0
            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dt != null)
            {

                if (Type == 2)
                {

                    strNo = operation.ExecuteScalar4Command(string.Format(@"insert into tblbonafieddetails(StudentCode,Batch_Code,class_name,division,name,roll_number,gr_number,acadmic_year,created_on,created_by,Bonafied_type,bonafied_type_name,bonafied_Reason,bonNo)
values({0},'{1}','{2}','{3}','{4}',{5},'{6}',{7},getdate(),{8},{9},'{10}','{11}',{12}) select {12}", studentcode, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["class_name"]), Convert.ToString(dt.Rows[0]["division"]), Convert.ToString(dt.Rows[0]["fullname"]),
Convert.ToString(dt.Rows[0]["roll_number"]), Convert.ToString(dt.Rows[0]["Gr_Number"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], Type, BonName, BonReason, BonNo));

                    strmsg = strNo;

                    strmsg = studentcode;        
                }

                else if (Type == 1)
                {
                    strNo = operation.ExecuteScalar4Command(string.Format(@"insert into tblbonafieddetails(StudentCode,Batch_Code,class_name,division,name,roll_number,gr_number,acadmic_year,created_on,created_by,Bonafied_type,bonafied_type_name,bonafied_Reason,bonNo)
values({0},'{1}','{2}','{3}','{4}',{5},'{6}',{7},getdate(),{8},{9},'{10}','{11}',{12})  select {12}", studentcode, Convert.ToString(dt.Rows[0]["batchcode"]), Convert.ToString(dt.Rows[0]["class_name"]), Convert.ToString(dt.Rows[0]["division"]), Convert.ToString(dt.Rows[0]["fullname"]),
 Convert.ToString(dt.Rows[0]["roll_number"]), Convert.ToString(dt.Rows[0]["Gr_Number"]), Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], Type, BonName, "leaving certificate", BonNo));
                 strmsg = strNo;
                }
                else if (Type == 0)
                {
                    strmsg = "Error";
                }
            }
            else
            { 
            
            
            }
        }
        catch (Exception)
        {
            strmsg = "Error";
        }
        return strmsg;
    }


    [WebMethod]
    public static string chkduplicate(Int32 isCondition, string surname)
    {
        string result = "";
        OperationClass opration = new OperationClass();
        DataTable dt=new DataTable();
        try
        {
            if (isCondition == 24)
            {
//                dt = opration.GetTable4Command(string.Format(@"select distinct Student_Code,b.IsissuedBona from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
//convert(varchar,b.batch_code) =convert(varchar,c.batchcode) and convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname)))='{0}' or 
//rtrim(ltrim(lower(a.Name)))='{0}' or rtrim(ltrim(a.student_code))={0})  and b.acadmic_year={1} and isnull(iscancelled,0)=0 and batch_for=class_name order by student_code", surname, Convert.ToInt32(HttpContext.Current.Session["Year"])));

                dt = opration.GetTable4Command(string.Format(@"select studentCode[Student_Code],count(studentCode)IsissuedBona   from tblbonafieddetails where studentCode={0} group by studentCode", surname, Convert.ToInt32(HttpContext.Current.Session["Year"])));
 
            }
            else
            {

            }

            if(Convert.ToString(dt.Rows[0]["IsissuedBona"])=="1")
            {
                result="1";

            }
            else
            {
                result="";
            }

        }
        catch( Exception ex)
        { 

        }
        return result;
    }
    [WebMethod]
    public static List<BusinessEntities> fnrecord(Int32 isCondition, string surname)
    {
        if(Convert.ToInt32(HttpContext.Current.Session["student_for_bonafide"])==0)
        HttpContext.Current.Session["student_for_bonafide"] = "0";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
         DataTable dt =new DataTable();
        string sql = "";
      


        try
        {


            dt = opration.GetTable4Command(string.Format(@"select Roll_Number,Class_name +'/'+Division std,studentCode,Name,bonNo,bonafied_type_name,bonafied_Reason,Bonafied_type from  tblbonafieddetails  where studentCode='{1}' and acadmic_year={0}  order by bonNo desc", Convert.ToInt32(HttpContext.Current.Session["Year"]), surname));

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(row["studentCode"]);
                    bussiness.Name = Convert.ToString(row["Name"]);
                    bussiness.GRNumber = Convert.ToString(row["bonNo"]);                  
                    bussiness.AccountType = Convert.ToString(row["bonafied_type_name"]);
                    bussiness.Address = Convert.ToString(row["bonafied_Reason"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"]);
                    bussiness.Stdand = Convert.ToString(row["std"]);
                    bussiness.num = Convert.ToInt32(row["Bonafied_type"]);
                    ilist.Add(bussiness);
                }
            }


            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();




        }
        catch (Exception g)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string UpdateBonReason(List<string> ilist)
    {
        string result = "";
        string updatestatement = "";
        OperationClass operationclass = new OperationClass();
        try
        {
            updatestatement = string.Format(@"
if exists(select * from tblbonafieddetails where bonNo={0} and acadmic_year={1})
begin  UPDATE tblbonafieddetails set bonafied_Reason='{2}' where bonNo={0}  and acadmic_year={1}
select 103 
end
else 
begin
select -3
end
",
                ilist[0], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[1]);
            result = operationclass.ExecuteScalar4Command(updatestatement);

        }
        catch (Exception)
        {
            return null;
        }
        return result;
    }
    [WebMethod]
    public static List<BusinessEntities> GetstudentDetails(string BatchCode, string ClassID, string Division, string student, string Isupdate,string BonafideType,string reason)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string sql = "";
        try
        {
            string condition = "";
            if (ClassID != "" && ClassID != "0")
            {
                condition += " and a.class_name='" + ClassID + "'";
            }

            if (Division != "" && Division != "0" && Division != "null")
            {
                condition += " and lower(a.division)='" + Division + "'";
            }

            if (student.ToLower() != "yyy" && student != "0" && student != "null")
            {
                condition += " and c.student_code='" + student + "'";
            }

            if (Isupdate == "1")
            {
                sql = string.Format(@"select distinct c.student_code,a.batch_code,upper(a.surname) +' '+upper(a.name)+' '+
            upper(a.father_name) as'name',a.gr_number,a.roll_number,Roman_Keyword class,a.Division Division,c.per_Address,convert(varchar,a.Admission_Date,103)Admission_Date,a.Total_fee,case when
isnull(Father_Mobile_number,0) != 0   then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)
when ISNULL(Mother_Mobile_Number,0) !=0 then convert(varchar,Self_Moblie_Number)+','+convert(varchar,Father_Mobile_number)+
','+convert(varchar,Mother_Mobile_Number) else convert(varchar,Self_Moblie_Number) end 'contact',isnull(a.trustdiscount,0) 'TrustDiscount',isnull(a.discount_fee,0) 'discount',a.isdiscount from 
tbladmissionfeemaster a,tblbatchmaster b,tblstudentmaster c,tblclassmaster d where a.class_name=d.class_name and 
applicant_type = convert(varchar,c.student_code) and a.division=d.division and a.batch_code=b.batchcode and a.batch_code = '{0}' --and isnull(iscancelled,0)=0 
{2}  order by
a.roll_number asc", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, Isupdate == "1" ? 0 : 1);
            }
            else
            {
                sql = string.Format(@"select studentCode 'student_code',batch_code,Name,gr_number,roll_number,Class_Name 'Class',Division,Bonafied_type,bonNo,bonafied_type_name,bonafied_Reason  from  tblbonafieddetails where acadmic_year={0} 
and batch_code='{1}'  and class_name='{2}' and lower(division)='{3}' and studentcode='{4}' and Bonafied_type={5}",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, ClassID, Division, student, BonafideType, condition, Isupdate == "1" ? 0 : 1);
                   
            }
            DataTable dt = opration.GetTable4Command(sql);


            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dt;
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["Batch_Code"]);
                    bussiness.Name = Convert.ToString(row["name"]);
                    //bussiness.strClass = Convert.ToString(row["Class"]);
                    bussiness.strClass = Convert.ToString(row["Division"]).ToUpper() == "NULL" ? Convert.ToString(row["Class"]) : Convert.ToString(row["Class"]) + "/" + Convert.ToString(row["Division"]).ToUpper();
                    bussiness.StudentCode = Convert.ToString(row["student_code"]);
                    bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                    bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                    if (Isupdate == "2")
                    { 
                          bussiness.NO = Convert.ToInt32(row["bonNo"]);
                    }
                  
                    // bussiness.Address = Convert.ToString(row["per_Address"]);
                    //bussiness.CreatedDate = Convert.ToString(row["Admission_Date"]) == "" ? Convert.ToString(row["Created_On"]) : Convert.ToString(row["Admission_Date"]) == "01/01/1900" ? Convert.ToString(row["Created_On"]) : Convert.ToString(row["Admission_Date"]);
                    //bussiness.Total1 = Convert.ToInt32(row["Total_fee"]);
                    //bussiness.SelfMobile = Convert.ToString(row["contact"]).ToUpper() == "" ? "-" : Convert.ToString(row["contact"]);
                    if (BonafideType == "1")
                    {
                        bussiness.subject9 = "leaving certificate";
                    }
                    else 
                    {
                        bussiness.subject9 = "Other";
                    }
                    if (Isupdate == "1")
                    {
                        if (BonafideType == "1")
                        {
                            bussiness.subject10 = "leaving certificate";
                        }
                        else
                        {
                            bussiness.subject10 = reason;
                        }
                    }
                    else 
                    {
                        if (BonafideType == "1")
                        {
                            bussiness.subject10 = "leaving certificate";
                        }
                        else
                        {
                            bussiness.subject10 = Convert.ToString(row["bonafied_Reason"]);
                        }
                    }
                    ilist.Add(bussiness);
                }
            }

            
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
           
            
           
           
        }
        catch (Exception g)
        {
        }
        return ilist;
    }


    public static string CreateWordFile(DataTable dt, string strNo)
    {
        OperationClass operation = new OperationClass();
        try
        {

            StringBuilder strmomreport = new StringBuilder();
            string type = Convert.ToString(dt.Rows[0]["bonafied_type"]);
            string dataLogo = "";
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                byte[] byt = new byte[fs.Length];
                fs.Read(byt, 0, (int)fs.Length);
                dataLogo = HexEncoding.ToString(byt);
            }

            strmomreport.Append(@"{\rtf1");
            strmomreport.Append(@"{\fonttbl{\fswiss Verdana;}}{\colortbl;\red0\green0\blue0;\red0\green0\blue255;");
            strmomreport.Append(@"\red0\green255\blue255;\red0\green255\blue0;");
            strmomreport.Append(@"\red255\green0\blue255;\red255\green0\blue0;");
            strmomreport.Append(@"\red255\green255\blue0;\red255\green255\blue255;}");
            strmomreport.Append(@"{\info{\title Sample RTF Document}{\author Microsoft Developer Support}}");

            strmomreport.Append(@"\par\fs24\cf0\ql");
            if (Convert.ToBoolean(dt.Rows[0]["Isissued"]) == true)
                strmomreport.Append(@"\par\fs22 \b Duplicate \b0\cf0\qr ");
            strmomreport.Append(@"\par");
            string SendDate = String.Format(" {0:dd/MM/yyyy}", DateTime.Now);

            string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            strmomreport.Append(@"{\pict\wmetafile8\picw170\pich60\picscalex60\picscaley40\picwgoal1979\pichgoal2399 " + dataLogo + @" }\tab");
            strmomreport.Append(@"\fs28  \b " + SchoolName.ToUpper() + @"\b0 \cf0\qj");
            string Address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");
            var strs = Address.Split(','); string a = "", b = "", cc = "";
            for (int i = 0; i < strs.Length; i++)
            {
                if (i > 2)
                    b = b + " " + strs[i];
                else if (i < 3)
                    a = a + " " + strs[i] + ",";
            }
            strmomreport.Append(@"\par \fs20 \b " + a + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b " + b + @"\b0 \cf0\qc");
            strmomreport.Append(@"\par \fs20 \b _________________________________________________________________\cf0\ql");
            if (type == "2")
                strmomreport.Append(@"\par \fs20 \b Recog. No: Letter No. DDE/Sec/72/37-38 dt. 04.01.1982 Index No.:S32.02.073 \b0\cf0\ql");


            strmomreport.Append(@"\par");

            if (type == "1")
            {
                strmomreport.Append(@"\par\fs22\ul \b BONAFIED CERTIFICATE \b0 \ul0\cf0\qc");
                strmomreport.Append(@"\par");
            }
            strNo = strNo.Length == 1 ? "0" + strNo : strNo;
            strmomreport.Append(@"\par \fs22 No: " + strNo + @"\tab\tab\tab\tab\tab\tab\tab\tab Date: " + SendDate + @" \cf0\ql");
            strmomreport.Append(@"\par");

            string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Master" : "Miss";
            string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "his" : "her";
            string heshe = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "He" : "She";
            if (type == "2")
                strmomreport.Append(@"\par\fs32\ul \b TO WHOMSOEVER IT MAY CONCERN \b0 \ul0\cf0\qc");

            string Tense = "is";
            string[] arr = Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim().Split('-');
            if (arr.Length > 0)
                if (arr[0] != Convert.ToString(DateTime.Now.Year))
                    Tense = "was";

            string strClass = Convert.ToString(dt.Rows[0]["division"]) == "" ? Convert.ToString(dt.Rows[0]["class"]) : Convert.ToString(dt.Rows[0]["class"]) + "/" + Convert.ToString(dt.Rows[0]["division"]);
            strmomreport.Append(@"\par");
            if (type == "1")
            {
                strmomreport.Append(@"\par \fs22 This is to certify that " + MrMrs + " " + Convert.ToString(dt.Rows[0]["Name"]).Trim() + " " + Tense + @"\cf0\ql");
                strmomreport.Append(@"\par \fs22 a bonafied student of standard " + strClass + " for the academic year " + Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim() + @",\cf0\ql");
                //strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 " + hisher + " date of birth as recorded in the General Register No " + Convert.ToString(dt.Rows[0]["gr_number"]).Trim() + " of the school is " + Convert.ToString(dt.Rows[0]["date"]) + @"\cf0\ql");
                strmomreport.Append(@"\par \fs22 " + heshe + " is studying in Standard " + Convert.ToString(dt.Rows[0]["Std"]) + "(" + Convert.ToString(dt.Rows[0]["Standard"]) + @"\cf0\ql");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 The following fee rates are applicable. \cf0\ql");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                //table start

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Sr \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b Description \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Amount (Per Month)  \b0\cell\qc");
                strmomreport.Append(@"}");

                for (int z = 1; z < 5; z++)
                {
                    strmomreport.Append(@"{");
                    strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\row }");

                    strmomreport.Append(@"{");
                    strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                    strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\trowd\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                    strmomreport.Append(@"{");
                    for (int i = 0; i < 3; i++)
                    {
                        switch (i)
                        {
                            case 0:
                                strmomreport.Append(@"\fs22  " + z + @" \cell\qc");
                                break;
                            case 1:
                                switch (z)
                                {
                                    case 1:
                                        strmomreport.Append(@"\pard\fs22  Tuition Fee \cell\ql");
                                        break;
                                    case 2:
                                        strmomreport.Append(@"\pard\fs22  Term Fee \cell\ql");
                                        break;
                                    case 3:
                                        strmomreport.Append(@"\pard\fs22  Computer Fee \cell\ql");
                                        break;
                                    case 4:
                                        strmomreport.Append(@"\pard\fs22  Exam Fee \cell\ql");
                                        break;

                                    //case 5:
                                    //    strmomreport.Append(@"\pard\fs22  Month Fee \cell\ql");
                                    //    break;
                                }
                                break;
                            case 2:
                                switch (z)
                                {
                                    case 1:
                                        strmomreport.Append(@"\fs22  " + dt.Rows[0]["month_fee"].ToString() + @" (Rs.)\cell\qc");
                                        break;
                                    case 2:
                                        strmomreport.Append(@"\fs22  " + dt.Rows[0]["Term_FeeI"].ToString() + @" (Rs.)\cell\qc");
                                        break;
                                    case 3:
                                        strmomreport.Append(@"\fs22  " + dt.Rows[0]["ITLabfee"].ToString() + @" (Rs.)\cell\qc");
                                        break;
                                    case 4:
                                        strmomreport.Append(@"\fs22  " + Convert.ToString(Convert.ToDecimal(dt.Rows[0]["Examfee"]) * 2).ToString() + @" (Rs.)\cell\qc");
                                        break;
                                    //case 5:
                                    //    strmomreport.Append(@"\fs22  " + dt.Rows[0]["month_fee"].ToString() + @" (Rs.)\cell\qc");
                                    //    break;
                                }

                                break;
                        }
                    }
                    strmomreport.Append(@"}");
                    strmomreport.Append(@"}");
                }
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth5000\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth3000\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\row }");

                //table end
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 I wish him / here all the best and success. \cf0\ql");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 Head Master / Head Mistress\cf0\qr");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 ___________________ \cf0\qr");

                strmomreport.Append(@"\par");
            }
            else
            {
                strmomreport.Append(@"\par \fs22 Certified that " + MrMrs + " " + Convert.ToString(dt.Rows[0]["Name"]).Trim());
                strmomreport.Append(@"\par Is studying in std /division " + Convert.ToString(dt.Rows[0]["class"]).Trim() + "/" + Convert.ToString(dt.Rows[0]["division"]).Trim() + @" is a bonafied student of this during \cf0\ql");
                strmomreport.Append(@"\par \fs22 the year " + Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim());
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 The fee for the year " + Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim() + @" is as followed. \cf0\ql");
                strmomreport.Append(@"\par");
                //table start
                strmomreport.Append(@"\par");
                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1  Admission \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b Term \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Tuition \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Other \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Computer \b0\cell\qc");
                strmomreport.Append(@"\fs22 \b \insrsid12612071 \hich\af1\dbch\af31505\loch\f1 Total \b0\cell\qc");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\row }");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\trautofit1\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\trowd\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");

                strmomreport.Append(@"{");
                for (int i = 0; i < 6; i++)
                {
                    switch (i)
                    {
                        case 0:
                            strmomreport.Append(@"\fs22  " + dt.Rows[0]["admission_Fee"].ToString() + @" (Rs.)\cell\qc");
                            break;
                        case 1:
                            strmomreport.Append(@"\fs22  " + dt.Rows[0]["Term_FeeI"].ToString() + @" (Rs.)\cell\qc");
                            break;
                        case 2:
                            strmomreport.Append(@"\fs22  " + dt.Rows[0]["month_fee"].ToString() + @" (Rs.)\cell\qc");
                            break;
                        case 3:
                            strmomreport.Append(@"\fs22  " + dt.Rows[0]["ITLabfee"].ToString() + @" (Rs.)\cell\qc");
                            break;
                        case 4:
                            strmomreport.Append(@"\fs22  " + Convert.ToInt32(Convert.ToDecimal(dt.Rows[0]["Examfee"].ToString()) * 2) + @" (Rs.)\cell\qc");
                            break;
                        case 5:
                            decimal total = Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : dt.Rows[0]["admission_Fee"].ToString()) +
                                Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : dt.Rows[0]["Term_FeeI"].ToString()) +
                                Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : dt.Rows[0]["month_fee"].ToString()) +
                                Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : dt.Rows[0]["ITLabfee"].ToString()) +
                                Convert.ToDecimal(dt.Rows[0]["admission_Fee"].ToString() == "" ? "0" : Convert.ToInt32(Convert.ToDecimal(dt.Rows[0]["Examfee"]) * 2).ToString());
                            strmomreport.Append(@"\fs22  " + total.ToString() + @" (Rs.)\cell\qc");

                            break;
                    }
                }
                strmomreport.Append(@"}");
                strmomreport.Append(@"}");

                strmomreport.Append(@"{");
                strmomreport.Append(@"\trowd\intbl\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx1\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx2\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx3\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx4\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx5\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\cltxlrtb\clftsWidth3\clwWidth1500\clshdrawnil\cellx6\clvertalt\clbrdrt\brdrs\brdrw10\brdrcf17 \clbrdrl\brdrs\brdrw10\brdrcf17 \clbrdrb\brdrs\brdrw10\brdrcf17 \clbrdrr\brdrs\brdrw10\brdrcf17 \cltxlrtb\clftsWidth3\clwWidth9576\clshdrawnil");
                strmomreport.Append(@"\row }");

                //table end
                strmomreport.Append(@"\par");
                strmomreport.Append(@"\par \fs22 Hence recommended help. \cf0\ql");

            }
            strmomreport.Append("}");



            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/BonafiedCertificate.doc"), false))
            {
                sw.Write(strmomreport);
                sw.Close();
                strmomreport = null;
            }

        }
        catch (Exception n)
        {
            return "Error";
        }
        return "Success";
    }

    [WebMethod]
    public static string CreateBonafiedRequestForm(string studentcode)
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dt = operation.GetTable4Command(string.Format(@"select distinct e.name as'name',e.class_name,upper(e.division) division,
acadmicyear,e.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,e.Gr_Number,e.roll_number,
e.Batch_Code,Roman_Keyword 'class',bonafied_type,e.No,b.Admission_Fee,b.Tution_Fee,b.Term_FeeI ,month_fee,
b.ITLabfee,b.other_fee,b.SchoolActivities,b.Sportsfee,isnull(b.Bookfee,0) Examfee,
Isissued 
from tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tblbonafieddetails e 
where a.student_code=e.studentcode and ltrim(rtrim(d.class_name))=ltrim(rtrim(e.class_name)) and e.acadmic_year = c.CompanyCode 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) and e.division=d.division and a.student_code={0} and e.acadmic_year={1}
            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dt != null)
                if (dt.Rows.Count > 0)
                {

                    if (strmsg == "Success")
                        operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set Isissued=1 where  no={0}", Convert.ToString(dt.Rows[0]["no"])));
                }
        }
        catch (Exception m)
        {
            strmsg = "Error";
        }
        return strmsg;
    }

    [WebMethod]
    public static string CreateBonafiedCertificateForm(string studentcode, string type, string other, string Isupdate,string bonno)
    {
        string strmsg = "Error", words = "", updt = "",upbona="";
        string reason_of_bonafide = "", type_bonafide="";

        try
        {
            Document_BonafiedCertificate bona = new Document_BonafiedCertificate();
            OperationClass operation = new OperationClass();
            DataTable dt = new DataTable();
            string sql = "";
             sql = string.Format(@"select bonafied_Reason  from tblbonafieddetails where studentCode={0}  and bonNo={1}", studentcode, bonno);
            reason_of_bonafide = operation.ExecuteScalar4Command(sql);
            other = reason_of_bonafide;
            sql = string.Format(@"select Bonafied_type  from tblbonafieddetails where studentCode={0}  and bonNo={1}", studentcode, bonno);
            type_bonafide = operation.ExecuteScalar4Command(sql);
            type = type_bonafide;
//            DataTable dt = operation.GetTable4Command(string.Format(@"select distinct e.name as'name',e.class_name,upper(e.division) division,
//acadmicyear,e.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,e.No,a.Res_Address,
//f.Gr_Number,e.roll_number,isnull(a.Religion,'') Religion,d.Roman_Keyword 'class',convert(varchar,a.Birth_date,105) 'Dob',f.imagepath,
//e.Batch_Code,Roman_Keyword 'class',e.bonafied_type,e.No,Isissued,a.per_Address,convert(varchar,f.Admission_Date,103)Admission_Date,f.Total_fee,a.birth_place,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,birth_date
//from  tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tblbonafieddetails e,tbladmissionfeemaster f
//where a.student_code=e.studentcode and ltrim(rtrim(d.class_name))=ltrim(rtrim(e.class_name)) and 
//e.acadmic_year = c.CompanyCode and b.Acadmic_Year=d.Acadmic_year and c.CompanyCode=b.Acadmic_Year and convert(varchar,e.studentCode)=f.applicant_type and e.Acadmic_Year=f.Acadmic_year
//and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) and e.division=d.division and a.student_code='{0}' and e.acadmic_year={1}
//            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            updt = operation.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set bonafied_type={2} ,IsissuedBona=1 where acadmic_year={0} and applicant_type='{1}' ", Convert.ToInt32(HttpContext.Current.Session["Year"]), studentcode, type));


           // upbona = operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set Isissued=1  where studentcode={0} and Bonafied_type={1} and bonafied_Reason='{2}' ", studentcode, type, other));
            if (Isupdate == "1")
            {

                dt = operation.GetTable4Command(string.Format(@"select distinct f.name+' '+f.father_name+' '+f.surname  as'name',f.class_name,upper(f.division) division,
acadmicyear,f.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Res_Address,
f.Gr_Number,f.roll_number,isnull(a.Religion,'') Religion,d.Roman_Keyword 'class',convert(varchar,a.Birth_date,105) 'Dob',
f.imagepath,
f.Batch_Code,Roman_Keyword 'class',f.bonafied_type,f.IsissuedBona,a.per_Address,convert(varchar,
f.Admission_Date,103)Admission_Date,f.Total_fee,a.birth_place,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,
birth_date,(select bonNo from  tblbonafieddetails where studentCode={0} and acadmic_year={1}  and bonNo={4})no,
(select bonafied_Reason from  tblbonafieddetails where studentCode={0} and acadmic_year={1} and bonNo={4})bonafied_Reason
from  tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tbladmissionfeemaster f
where convert(varchar(20),a.student_code)=f.applicant_type 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(f.class_name))
 and f.acadmic_year = c.CompanyCode and b.Acadmic_Year=d.Acadmic_year 
and c.CompanyCode=b.Acadmic_Year 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) 
and f.division=d.division and a.student_code='{0}' and f.acadmic_year={1}
            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), type, other, bonno));
//                dt = operation.GetTable4Command(string.Format(@"select distinct f.surname+' '+f.name+' '+f.father_name  as'name',f.class_name,upper(f.division) division,
//acadmicyear,f.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Res_Address,
//f.Gr_Number,f.roll_number,isnull(a.Religion,'') Religion,d.Roman_Keyword 'class',convert(varchar,a.Birth_date,105) 'Dob',
//f.imagepath,
//f.Batch_Code,Roman_Keyword 'class',f.bonafied_type,f.IsissuedBona,a.per_Address,convert(varchar,
//f.Admission_Date,103)Admission_Date,f.Total_fee,a.birth_place,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,
//birth_date,(select bonNo from  tblbonafieddetails where studentCode={0} and acadmic_year={1} and Bonafied_type={2} and bonafied_Reason='{3}')no
//from  tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tbladmissionfeemaster f
//where convert(varchar(20),a.student_code)=f.applicant_type 
//and ltrim(rtrim(d.class_name))=ltrim(rtrim(f.class_name))
// and f.acadmic_year = c.CompanyCode and b.Acadmic_Year=d.Acadmic_year 
//and c.CompanyCode=b.Acadmic_Year 
//and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) 
//and f.division=d.division and a.student_code='{0}' and f.acadmic_year={1}
//            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), type, other));
            }
            else 
            {
                dt = operation.GetTable4Command(string.Format(@"select distinct f.name+' '+f.father_name+' '+f.surname  as'name',f.class_name,upper(f.division) division,
acadmicyear,f.Batch_Code,convert(varchar(12),Birth_date,103) date,Gender,Caste +' '+Sub_Caste Caste,a.Res_Address,
f.Gr_Number,f.roll_number,isnull(a.Religion,'') Religion,d.Roman_Keyword 'class',convert(varchar,a.Birth_date,105) 'Dob',
f.imagepath,
f.Batch_Code,Roman_Keyword 'class',f.bonafied_type,f.IsissuedBona,a.per_Address,convert(varchar,
f.Admission_Date,103)Admission_Date,f.Total_fee,a.birth_place,isnull(convert(varchar(12),Birth_date,105),'') Birth_date,
birth_date,(select bonNo from  tblbonafieddetails where studentCode={0} and acadmic_year={1}  and bonNo={4})no,
(select bonafied_Reason from  tblbonafieddetails where studentCode={0} and acadmic_year={1} and bonNo={4})bonafied_Reason
from  tblstudentmaster a,tblbatchmaster b,tblcompanymaster c,tblclassmaster d,tbladmissionfeemaster f
where convert(varchar(20),a.student_code)=f.applicant_type 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(f.class_name))
 and f.acadmic_year = c.CompanyCode and b.Acadmic_Year=d.Acadmic_year 
and c.CompanyCode=b.Acadmic_Year 
and ltrim(rtrim(d.class_name))=ltrim(rtrim(b.batch_for)) 
and f.division=d.division and a.student_code='{0}' and f.acadmic_year={1}
            ", studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), type, other,bonno));
            }

            string MrMrs = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "Mst." : "Miss";
            string hisher = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "His" : "Her";
            string heshe = Convert.ToString(dt.Rows[0]["gender"]).Trim().ToLower() == "male" ? "He" : "She";
            //string romann = Convert.ToString(dt_Rows.Rows[0]["Class_name"]);
            string romann = Convert.ToString(dt.Rows[0]["Class"]);            
            HttpContext.Current.Session["romann"] = romann;
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            //DateTime dt1 = DateTime.Parse(Convert.ToString(dt.Rows[0]["Birth_date"]));
            string dates = Convert.ToString(dt.Rows[0]["date"]);
            DateTime dt4 = DateTime.ParseExact(dates, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            words = DateToText(dt4, true);

            if (dt != null)
                if (dt.Rows.Count > 0)
                {
                    DataSet ds = new DataSet();
                    ds = new BonafiedCertificate();
                    DataRow dr1 = ds.Tables["BonafiedCertificate"].NewRow();
                    //dr1["No"] = Convert.ToString(dt.Rows[0]["No"]);
                    dr1["No"] = Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"];

                    //dr1["Name"] = MrMrs + ". " + Convert.ToString(dt.Rows[0]["name"]).Trim();
                    dr1["Name"] =Convert.ToString(dt.Rows[0]["name"]).Trim();
                    dr1["AcadmicYear"] = Convert.ToString(dt.Rows[0]["acadmicyear"]).Trim();
                    dr1["Std"] = Convert.ToString(dt.Rows[0]["class"]).ToUpper();
                    dr1["Div"] = Convert.ToString(dt.Rows[0]["division"]).ToUpper();
                    dr1["MsMr"] = MrMrs;
                    dr1["RefNo"] = Convert.ToInt32(Convert.ToString(Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"]));
                   // dr1["RefNo"] = Convert.ToInt32(Convert.ToString(Convert.ToString(dt.Rows[0]["No"]).Trim().ToLower() == "" ? "1" : dt.Rows[0]["No"]));
                    dr1["birthdate"] = Convert.ToString(dt.Rows[0]["birth_date"]);
                    dr1["birthplace"] = Convert.ToString(dt.Rows[0]["birth_place"]);
                    dr1["GrNo"] = Convert.ToInt32(dt.Rows[0]["Gr_Number"] == "" ? "0" : dt.Rows[0]["Gr_Number"] == DBNull.Value ? "0" : dt.Rows[0]["Gr_Number"]);
                   // dr1["GrNo"] = Convert.ToInt32(dt.Rows[0]["Gr_Number"]);
                    dr1["Religion"] = Convert.ToString(dt.Rows[0]["Religion"]).ToUpper();
                    dr1["Caste"] = Convert.ToString(dt.Rows[0]["Caste"]).ToUpper();
                    dr1["DOB"] = Convert.ToString(dt.Rows[0]["Dob"]);
                    dr1["DOBWord"] = words + " ";
                    dr1["HisHer"] = Convert.ToString(hisher);
                    dr1["HeShe"] = Convert.ToString(heshe);
                    dr1["Admission_Date"] = Convert.ToString(dt.Rows[0]["Admission_Date"]);
                    dr1["per_Address"] = Convert.ToString(dt.Rows[0]["per_Address"]);
                    dr1["Total_fee"] = Convert.ToInt32(dt.Rows[0]["Total_fee"]);
                    dr1["imagepath"] = Convert.ToString(dt.Rows[0]["imagepath"]);                  
                    dr1["Res_Address"] = Convert.ToString(dt.Rows[0]["Res_Address"]);

                    if (romann == "I")
                    {
                        dr1["Standard"] = "First";
                    }
                    if (romann == "II")
                    {
                        dr1["Standard"] = "Second";
                    }
                    if (romann == "III")
                    {
                        dr1["Standard"] = "Third";
                    }
                    if (romann == "IV")
                    {
                        dr1["Standard"] = "Fourth";
                    }
                    if (romann == "V")
                    {
                        dr1["Standard"] = "Fifth";
                    }
                    if (romann == "VI")
                    {
                        dr1["Standard"] = "Sixth";
                    }
                    if (romann == "VII")
                    {
                        dr1["Standard"] = "Senveth";
                    }
                    if (romann == "VIII")
                    {
                        dr1["Standard"] = "Eight";
                    }
                    if (romann == "IX")
                    {
                        dr1["Standard"] = "Ninth";
                    }
                    if (romann == "X")
                    {
                        dr1["Standard"] = "Tenth";
                    }


                    ds.Tables["BonafiedCertificate"].Rows.Add(dr1);
                    HttpContext.Current.Session["BonafiedCertificates"] = ds;

                    operation.ExecuteScalar4Command(string.Format(@"update tblbonafieddetails set Isissued=1 where  bonNo={0}", Convert.ToString(dt.Rows[0]["no"])));

                    string bonreason = operation.ExecuteScalar4Command(string.Format(@"select bonafied_Reason from  tblbonafieddetails where studentCode={0} and acadmic_year={1} and Bonafied_type={2} and bonNo={4} ",
                        studentcode, Convert.ToInt32(HttpContext.Current.Session["Year"]), type, other, bonno));

                    DataTable dta = ds.Tables[0];
                    if (dta.Rows.Count > 0)
                    {
                        if (type == "2" || type == "1")
                        {
                            bona.createBonafiedCertificateinHtmlLeave(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN", other, type, bonreason,Isupdate);
                        }
                        if (type == "3")
                        {
                            bona.createBonafiedCertificateinHtmlaadhar(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                        }
                        if (type == "4")
                        {
                            bona.createBonafiedCertificateinHtmlother(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN", other);
                        }
                        else
                            bona.createBonafiedCertificateinHtmlLeave(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN", other, type, bonreason, Isupdate);
                            //bona.createBonafiedCertificateinHtmlaadhar(dta, "BonafideCertificate", "TO WHOME SO EVER IT MAY CONCERN");
                        //if (type == "4")
                        //{
                        //    operation.createBonafiedCertificateinHtmlAADHAR(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                        //}
                        //if (type == "5")
                        //{
                        //    operation.createBonafiedCertificateinHtmlDomisile(dta, "BonafideCertificate", "TO WHOM SO EVER IT MAY CONCERN");
                        //}

                     
                        //operation.createBonafiedCertificateinHtml(dta, "BonafideCertificate", "Bonafide Certificate");
                    }
                    strmsg = "Success";

                }
        }

        catch (Exception e)
        {
            strmsg = "Error";
        }
        return strmsg;
    }



    public void createBonafiedCertificateinHtmlother(DataTable dt, string FileName, string HeaderName, string other)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                //string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                DataTable trust = operation.GetTable4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";


                //      if (batch == "I" || batch == "II" || batch == "III" || batch == "IV" || batch == "V" || batch == "VI" || batch == "VII" || batch == "VIII" || batch == "IX" || batch == "X")
                //      {

                //          sb.Append("<div><img style='width:700; height:200;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRIS BONAFIED.png")) + "\"/></div>");
                //}
                //      else
                //      {
                //          sb.Append("<div><img style='width:700; height:200;' src=\" " + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/IRIS BONAFIED.png")) + "\"/></div>");


                //      }

                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                sb.Append(" <br/>");
                // sb.Append(" <br/>");
                //   sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                //sb.Append(" <br/>");
                sb.Append("<header valign='top'>");
                //sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:calibri;  width:100%;background:white; margin:0px auto;'>");
                sb.Append("<Tr>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                  <font style='font-size:12.0pt;text-align:left; font-family:Book Antiqua; marin:0px;'>" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                sb.Append("<Td align='right' rowspan='4' style='margin-right:200px; padding-left:20px'>");
                sb.Append("<img style='    width: 70px;margin-left: 0px;  height: 69px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                sb.Append("<tr><Td style='color:Black; font-size:11.0pt; font-family:Book Antiqua; text-transform: capitalize;padding-left: 10px;'> " + trust.Rows[0]["trust"].ToString().ToLower() + "</Td><tr/><br/>");
                sb.Append(@"<Td style='text-align:left;margin:0px; font-family:Book Antiqua; '> <font style='font-size:17.0pt;text-align:left; font-weight:bold; font-family:Book Antiqua; margin:0px; color:black;padding-left: 10px;'>" + dtmain.Rows[0]["CompanyName"] + "</font></Td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //         sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //           <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");
                //       sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //       <font style='font-size:12.0pt;text-align:center; font-family:cooper black; marin:0px;'>&emsp;SANATAN INTERNATIONAL ACADEMY</font></Td>");

                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:center;'> NEAR KAPODRA PATIYA, SWASTIK PARK, VALIA ROAD,</Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;'>  KOSAMDI, ANKLESHWAR, GUJRAT 393001</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; font-family:Book Antiqua; margin-top:0px; text-align:left;  color:black; font-size:11.0pt; text-transform: capitalize;padding-left: 10px;'> " + dtmain.Rows[0]["Address"] + "</Td></Tr>");
                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; text-align:left;  color:#147b88; font-size:14.0pt;padding-left: 34px;'>" + "Tel.:+91-22- 2377 5017" + "</Td></Tr>");

                sb.Append("</td></tr></Table>");
                sb.Append("</header>");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:14pt; font-family:calibri; width:100%;background:white; margin:0px auto; margin-left: 90px;'>");
                //sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'>&nbsp;Bonafied Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + "&emsp;&emsp;&emsp;&emsp;Date:&nbsp;" + Convert.ToString(date) + " </td></tr>");
                sb.Append("<tr><td  style=' font-size:14pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'><br/>Date:&nbsp;" + Convert.ToString(date) + "&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;Certificate No:" + Convert.ToString(dt.Rows[0]["No"]) + " </td></tr>");
                sb.Append("<tr><td  style='font-size:9pt;width:100%; text-align:center;font-family:Book Antiqua;    margin-left: -280px;' colspan='4'; ><h3 style='   margin-right: 200px;'> <br/> <br/><u>" + HeaderName + "</u></h></td></tr>");


                //if (Convert.ToString(dt.Rows[0]["imagepath"]) != "")
                //{
                //    if (File.Exists(Convert.ToString(dt.Rows[0]["imagepath"])))
                //    {
                //        sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/> </td> </tr>");

                //    }
                //    else
                //    {
                //        sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/> </td> </tr>");
                //    }
                //}
                //else
                //{
                //    sb.Append("<td colspan='1' style='width:0%;' align='center'> <img style=' width:100px; height:100px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/NoPhoto.jpg")) + "\"/> </td> </tr>");
                //}

                sb.Append(@"<tr rowspan='3'><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;'>This is to certify that   &nbsp; 
              <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;<br/>is a bonafide  student of our school. &nbsp;" + Convert.ToString(dt.Rows[0]["heshe"]) +
                "&nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + " (" + Convert.ToString(dt.Rows[0]["Standard"]) +
                ") &nbsp;in the <br/>  Academic &nbsp;&nbsp; Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + ". &nbsp; As per &nbsp; our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is <br/>  " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp(" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ").  </td> ");

                #region oldimg

                //                sb.Append(@"<tr rowspan='3'><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px;    padding-bottom: 0%; '>
                //&nbsp;&nbsp;This is to certify that &nbsp; <b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;is a bonafide student<br/> &nbsp;&nbsp;of our school. <br/> &nbsp;&nbsp;"
                //                                                + Convert.ToString(dt.Rows[0]["heshe"]) + " &nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) +
                //                                                " (" + Convert.ToString(dt.Rows[0]["Standard"]) + ")&nbsp;in the Academic  Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] +
                //                                                ". </td><td colspan='2' style='width:27%;' align='left'><img style=' width:100px; height:100px;margin-left: -94px;' border='4' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath(Convert.ToString(dt.Rows[0]["imagepath"]))) + "\"/></td></tr>");

                //   sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'> &nbsp; As per our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is " + Convert.ToString(dt.Rows[0]["DOB"]) + "  in words is <br/>&nbsp;&nbsp;" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ".</td></tr>");



                #endregion oldimg









                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                //var addressssss12 = Convert.ToString(dt.Rows[0]["per_Address"]);
                //var str1234 = addressssss12.Split(',');

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>" + Convert.ToString(dt.Rows[0]["hisher"]) + " place of birth is " + Convert.ToString(dt.Rows[0]["birthplace"]).ToLower() + " & " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " General Register Number is " + Convert.ToString(dt.Rows[0]["GrNo"]) + ". " + Convert.ToString(dt.Rows[0]["hisher"]) + "</br>" + " present address is &nbsp;" + Convert.ToString(dt.Rows[0]["per_Address"]) + ". </td><td></td><td></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4' rowspan='2'> </td></tr>");
                //sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>To the best of our knowledge, " + Convert.ToString(dt.Rows[0]["heshe"]).ToLower() + " bears a good moral character and conduct.  </u></td></tr>");
                //sb.Append("<tr>");
                //sb.Append("<td>&nbsp;</td>");
                //sb.Append("</tr>");
                //sb.Append("<tr><td style='font-size:14pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span style='text-decoration: underline;'> " + Convert.ToString(other).ToUpper() + " </span> on parents wish. </u></td></tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(other).ToUpper() + "  </span> on parents wish. </u></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                string moti2 = string.Format(@" https://barcode.tec-it.com/barcode.ashx?data=GR+Number%3A{0}&code=Code128&multiplebarcodes=false&translate-esc=true&unit=Fit&dpi=96&imagetype=Gif&rotation=0&color=%23000000&bgcolor=%23ffffff&codepage=Default&qunit=Mm&quiet=0&hidehrt=true&dmsize=Default", dt.Rows[0]["grno"]);
                sb.Append("<td style='margin-top: 50px;font-size:15pt;font-family:Arial;line-height: 25px;width:310px;' colspan='0'>__________&emsp;&emsp;&emsp;&emsp;__________ &emsp;&nbsp;<img style='width: 184px;height: 43px;  margin-bottom: -90px; margin-left: -20px; margin-top: -161px;' src=\"" + moti2 + "\"/><br/></td></tr>");
                sb.Append("<tr><td style='font-size:15pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;Principal</td></tr>");
                sb.Append("</Table>");

                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
                if (ff.Exists)
                    ff.Delete();
                if (ff1.Exists)
                    ff1.Delete();

                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception d)
        {

        }
    }

    public void createBonafiedCertificateinHtmlLeave(DataTable dt, string FileName, string HeaderName, string other, string type, string bonreason,string Isupdate)
    {

        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            //sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,phonenumber,Address,acadmicyear from tblcompanymaster where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                //string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                DataTable trust = operation.GetTable4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string batch = Convert.ToString(HttpContext.Current.Session["romann"]);
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                //var str1 = strp.Split(' ');
                //string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                string namess = "";
                DataTable orgdt = operation.GetTable4Command("Select * from tblOrgMaster");

                sb.Append("<header valign='top'>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:10.5pt; font-family:Book Antiqua; width:100%;background:white;'>");
                sb.Append("<Tr><Td align='right' rowspan='4' style='margin:0px;'>");
                sb.Append("<img style='width:85px; margin:0px; height:80px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; marin:0px;'>&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>




                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:algerian; color:red; marin:0px;'>&emsp;&emsp;&emsp;" + HttpContext.Current.Session["trust"].ToString() + @"</font><br/>
                //                <font style='font-size:16.0pt;text-align:center; font-family:cooper black; marin:0px;color:blue'>&emsp;&emsp;" + Convert.ToString(dt.Rows[0]["SchoolName"]) + "</font></Td>");

                sb.Append("<Td align='left' style='padding-left: 20px;'>");
                // sb.Append("<span style='font-size:13px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;SHREE SANATAN DHARAM EDUCATION SOCIETY (REGD.)</span><br/>");
                sb.Append("<span style='font-size:18px; font-family:Book Antiqua;'><b>" + Convert.ToString(orgdt.Rows[0]["orgname"]) + " </b></span></td>");
                // sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px; color:#03789c;  padding-left: 50px;'>" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;padding-left: 20px;'>" + Convert.ToString(orgdt.Rows[0]["address"]) + "</Td></Tr>");

                //sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;padding-left: 20px;'>Tel: " + Convert.ToString(orgdt.Rows[0]["telephoneno"]) + "  " + Convert.ToString(orgdt.Rows[0]["alternateno"]) + "</Td></Tr>");
                sb.Append("</td></tr></Table>");

                sb.Append("</header>");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:14pt; font-family:calibri; width:100%;background:white; margin:0px auto; /*margin-left: 30px;*/'>");
                sb.Append("<tr><td  style=' font-size:10pt;font-weight: bold;font-family:Book Antiqua;     ' colspan='4'><br/>Date : &nbsp;" + Convert.ToString(date) + "&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Certificate No : " + Convert.ToString(dt.Rows[0]["No"]) + " </td></tr>");
                sb.Append("<tr><td  style='font-size:11pt;width:100%; text-align:center;font-family:Book Antiqua;   /* margin-left: -280px;*/' colspan='4'; ><h4 style=' /*  margin-right: 100px;*/'> <br/> <br/><u style='font-size:11pt;'>" + HeaderName + "</u></h4></td></tr>");




                //  sb.Append(@"<tr rowspan='3'><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;'>This is to certify that   &nbsp; 
                //<b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b>&nbsp;<br/>is a bonafide  student of our school. &nbsp;" + Convert.ToString(dt.Rows[0]["heshe"]) +
                //  "&nbsp;is studying in Standard&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + " (" + Convert.ToString(dt.Rows[0]["Standard"]) +
                //  ") &nbsp;in the <br/>  Academic &nbsp;&nbsp; Year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + ". &nbsp; As per &nbsp; our school record  " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " date of birth is <br/>  " + Convert.ToString(dt.Rows[0]["DOB"]) + "&nbsp(" + Convert.ToString(dt.Rows[0]["DOBWord"]) + ").  </td> ");

                #region new add
                string input = Convert.ToString(dt.Rows[0]["MsMr"]);
                string inputs = Convert.ToString(dt.Rows[0]["heshe"]);
                sb.AppendFormat("<tr><td  style='width: 100%;font-size:10pt;font-family:Book Antiqua;line-height: 25px;text-align:justify;'>This is to certify that "+ char.ToUpper(input[0]) + input.Substring(1).ToLowerInvariant() +" <b>{0}</b> is a bonafide student" +
               " of our school. {1} is studying in Standard <b>{2}({3})</b> in the Academic Year {4}. As per our school record " +
               "{5} date of birth is {6} ({7}).</td></tr>", Convert.ToString(dt.Rows[0]["name"]).ToUpper(), (char.ToUpper(inputs[0]) + inputs.Substring(1).ToLowerInvariant()),
               Convert.ToString(dt.Rows[0]["Std"]).ToUpper(), Convert.ToString(dt.Rows[0]["Standard"]), HttpContext.Current.Session["AcadmicYear"], Convert.ToString(dt.Rows[0]["hisher"]).ToLower(), Convert.ToString(dt.Rows[0]["DOB"]), Convert.ToString(dt.Rows[0]["DOBWord"]));

                #endregion end









                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>" + Convert.ToString(dt.Rows[0]["hisher"]) + " place of birth is " + Convert.ToString(dt.Rows[0]["birthplace"]).ToLower() + " & " + Convert.ToString(dt.Rows[0]["hisher"]).ToLower() + " General Register Number is " + (Convert.ToString(dt.Rows[0]["GrNo"])=="0" ? "_____" : Convert.ToString(dt.Rows[0]["GrNo"])) + "." + Convert.ToString(dt.Rows[0]["hisher"]) + "" + " present address is  &nbsp;" + Convert.ToString(dt.Rows[0]["per_Address"]) + ". </td><td></td><td></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.AppendFormat("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>To the best of our knowledge, " + Convert.ToString(dt.Rows[0]["heshe"]).ToLower() + " bears a good moral character and conduct.  </u></td></tr>");
                sb.Append("</tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                if (type != "1")
                {
                    if (Isupdate == "2")
                    {
                        sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(bonreason).ToUpper() + " </span> on parents wish. </u></td></tr>");
                    }
                    else
                    {
                        sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > " + Convert.ToString(other).ToUpper() + " </span> on parents wish. </u></td></tr>");

                    }

                }
                else
                {
                    sb.AppendFormat("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 25px; ' colspan='4'>This certificate is being issued for <span > <u> LEAVING CERTIFICATE </u> </span> as per the wish of parents </td></tr>");

                }

                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.AppendFormat("<tr>");
                string moti2 = string.Format(@"https://barcode.tec-it.com/barcode.ashx?data=Certificate+No%3A{0}&code=Code128&multiplebarcodes=false&translate-esc=true&unit=Fit&dpi=96&imagetype=Gif&rotation=0&color=%23000000&bgcolor=%23ffffff&codepage=Default&qunit=Mm&quiet=0&hidehrt=true&dmsize=Default", Convert.ToString(dt.Rows[0]["No"]));
                sb.AppendFormat("&emsp;<td style='margin-top: 60px;font-size:15pt;font-family:Arial;line-height: 15px;width:330px;' colspan='0'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;_________&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;__________ &emsp;&nbsp;<img style='width: 225px;height: 43px;   margin-bottom: -100px;   margin-left: -120px;' src=\"" + moti2 + "\"/><br/></td></tr>");
                sb.AppendFormat("<tr><td style='font-size:15pt;line-height: 25px; width:310px; padding-bottom: 1em;' colspan='0'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&nbsp;&nbsp;Clerk&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;Principal</td></tr>");
                sb.Append("<tr>");
                sb.Append("<td><br><br>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("</Table>");

                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
                if (ff.Exists)
                    ff.Delete();
                if (ff1.Exists)
                    ff1.Delete();

                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception d)
        {

        }
    }
    public void createBonafiedCertificateinHtmlaadhar(DataTable dt, string FileName, string HeaderName)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            if (dt.Rows.Count < 65536)
            {
                OperationClass operation = new OperationClass();

                DataTable dtmain = operation.GetTable4Command(string.Format(@"select distinct CompanyCode,CompanyName,Address,acadmicyear from tblcompanymaster   where CompanyCode={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
                string trust = operation.ExecuteScalar4Command(string.Format(@"select distinct trust from tblorgmaster"));
                string date = System.DateTime.Today.ToString("dd/MM/yyyy");
                string strp = Convert.ToString(dt.Rows[0]["Name"]);
                var str1 = strp.Split(' ');
                string str2 = str1[3];


                string address = Convert.ToString(dtmain.Rows[0]["Address"]);
                var str = address.Split(','); string a = "", b = "";
                for (int ie = 0; ie < str.Length; ie++)
                {
                    if (ie > 2)
                        b = b + " " + str[ie];
                    else if (ie < 3)
                        a = a + " " + str[ie];
                }
                sb.Append("<Table border='0' cellspacing='0' cellpadding='0' style='font-size:11.5pt; font-family:calibri; width:100%;background:white; margin:0px auto;'>");
                sb.Append("<Tr><Td align='left' rowspan='3' style='margin:0px;'>");
                sb.Append("<img style='width:120px; margin:0px; height:100px;' src=\"" + operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png")) + "\"/></td>");
                //                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:14.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                //               <font style='font-size:18.5pt; font-family:cooper black; marin:0px;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]) + "</font></Td>");
                sb.Append(@"<Td style='text-align:left;margin:0px; '><font style='font-size:15.5pt; marin:0px;'>&emsp; &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;</font><br/>
                <font style='font-size:10.5pt; font-family:Book Antiqua; marin:0px;'>&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;" + Convert.ToString(trust) + "</font>" + "<br/><font style='font-size:14pt; font-family:Book Antiqua; font-weight:bolder; marin:0px;color:blue;'>" + Convert.ToString(dtmain.Rows[0]["CompanyName"]).ToUpper() + "</font></Td>");
                sb.Append("<tr><Td style='word-wrap: break-word; margin-top:0px;font-family:Book Antiqua; font-size:10.5pt; text-align:left;'>&emsp;&emsp;&emsp;" + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(a)) + "</Td></Tr>");
                //sb.Append("<Td style='word-wrap: break-word; margin-top:0px;font-family:Book Antiqua; font-size:15.5pt; text-align:left;'>&emsp;&emsp;&emsp;&emsp; " + System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Convert.ToString(b)) + "</Td>");
                sb.Append("</td></tr>");
                sb.Append("<td style='height:30px;' colspan='3'></td>");
                sb.Append("<tr><td style='font-size:12pt;font-family:Book Antiqua;font-weight: bold;padding-left:70%; ' colspan='3'>&emsp;&emsp;Date &nbsp;:&nbsp;" + Convert.ToString(date) + "</td></tr>");

                //sb.Append("<tr><td style='height:30px;' colspan='3'></td></tr>");
                sb.Append("<tr><td  style='width:100%; text-align:center;' colspan='3'><h3> <u>" + HeaderName + "</u></h3><br/></td></tr>");
                //sb.Append("<tr><td style='font-size:18pt;font-weight: bold;line-height: 30px; ' colspan='3'>&emsp;&emsp;Gr‎. ‎No :&nbsp;<u>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "<br/><br /><br /></td></tr>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'>This is to certify that&nbsp;<span style='text-decoration: underline;'><b>" + Convert.ToString(dt.Rows[0]["name"]) + "</b></span>&nbsp;is a bonafide student of this School Studying in std&nbsp;" + Convert.ToString(dt.Rows[0]["Std"]) + "&nbsp;in Academic year&nbsp;" + HttpContext.Current.Session["AcadmicYear"] + " &nbsp;" + Convert.ToString(dt.Rows[0]["hisher"]) + " G.R.No is&nbsp;<span style='text-decoration: underline;'>" + Convert.ToString(dt.Rows[0]["GrNo"]) + "</span>&nbsp;and D.O.B is" + Convert.ToString(dt.Rows[0]["DOB"]) + ".</td></tr>");
                sb.Append("<br/>");
                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; 'colspan='3'> " + Convert.ToString(dt.Rows[0]["hisher"]) + "&nbsp;persent address is &nbsp;<span style='text-decoration: underline;'>" + Convert.ToString(dt.Rows[0]["per_Address"]) + ".</span></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");


                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px; ' colspan='3'>This certificate is being issued for <span style='text-decoration: underline;'> AADHAR CARD </span> as per the wish of  the parents. </u></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td>&nbsp;</td>");
                sb.Append("</tr>");

                // sb.Append("<tr><td style='font-size:14pt; font-family:Arial; line-height: 25px; width:310px;' colspan='1'>____________&emsp;&nbsp;&nbsp;&nbsp; ___________</td></tr>");
                // sb.Append("<tr><td style='font-size:14pt;line-height: 25px; width:310px;' colspan='0'>&emsp;Clerk&emsp;&emsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Principal</td></tr>");

                sb.Append("<tr><td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px;text-align:left;text-decoration:overline;' colspan='1'>Clerk </u></td>");
                sb.Append("<td style='font-size:10pt;font-family:Book Antiqua;line-height: 30px;text-align:right;text-decoration:overline;' colspan='2'>&nbsp;Principal&nbsp;&nbsp; </u></td></tr>");
                sb.Append("</Table>");
                if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                    Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

                FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
                FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
                if (ff.Exists)
                    ff.Delete();
                if (ff1.Exists)
                    ff1.Delete();

                StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
                StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
                sw.WriteLine(sb);
                sw.Close();

                sw1.WriteLine(sb);
                sw1.Close();
                sb = null;
            }
        }
        catch (Exception d)
        {

        }
    }







    [WebMethod]
    public static string GetDateinWords(string Dates)
    {

        OperationClass opration = new OperationClass();
        string words = "";
        try
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            DateTime dt4 = DateTime.Parse(Dates);
            words = DateToText(dt4, true);
        }
        catch (Exception ex)
        {
        }
        return words;
    }

    public static string DateToText(DateTime dt, bool isUK)
    {
        string[] ordinals =
        {
           "First","Second","Third","Fourth","Fifth","Sixth","Seventh","Eighth","Ninth","Tenth","Eleventh","Twelfth","Thirteenth","Fourteenth","Fifteenth",
           "Sixteenth","Seventeenth","Eighteenth","Nineteenth","Twentieth","Twenty First","Twenty Second","Twenty Third","Twenty Fourth", 
           "Twenty Fifth","Twenty Sixth","Twenty Seventh","Twenty Eighth","Twenty Ninth","Thirtieth","Thirty First"
        };
        int day = dt.Day;
        int month = dt.Month;
        int year = dt.Year;
        DateTime dtm = new DateTime(1, month, 1);
        string date;
        if (isUK)
        {
            date = ordinals[day - 1] + " " + dtm.ToString("MMMM") + " " + NumberToText(year, true);
        }
        else
        {
            date = dtm.ToString("MMMM") + " " + ordinals[day - 1] + " " + NumberToText(year, false);
        }

        return date;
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
        string[] words0 = { "", "One ", "Two ", "Three ", "Four ", "Five ", "Six ", "Seven ", "Eight ", "Nine " };
        string[] words1 = { "Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ", "Fifteen ", "Sixteen ", "Seventeen ", "Eighteen ", "Nineteen " };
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
    public static List<string> GetStudentCode_Newwithstudencode(Int32 isCondition, string surname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = "";
            
             if (isCondition == 24)
                selectstatment = string.Format(@"select distinct Student_Code,a.SurName,a.Name,a.Father_Name,b.Gr_Number,b.roll_number,
Class_name,b.batch_code,division from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c where
convert(varchar,b.batch_code) =convert(varchar,c.batchcode)    and convert(varchar,student_code)=applicant_type and (rtrim(ltrim(lower(a.surname))) like '%{0}%' or 
rtrim(ltrim(lower(a.Name))) like '%{0}%' or rtrim(ltrim(a.student_code)) like '%{0}%')  and b.acadmic_year={1} and isnull(iscancelled,0)=0 and batch_for=class_name order by student_code", surname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
           
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {                                           
                     if (isCondition == 24)
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + " | " + Convert.ToString(rows["Student_Code"]) + " | " + Convert.ToString(rows["Class_name"]) + "  |  " + Convert.ToString(rows["batch_code"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper() + "  |  " + Convert.ToString(rows["division"]).ToUpper());                    
                    else
                        ilist.Add(Convert.ToString(rows["SurName"]).ToUpper() + "  |  " + Convert.ToString(rows["Name"]).ToUpper() + "  |  " + Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " + Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " + Convert.ToString(rows["GR_Number"]).ToUpper() + "  |  " + Convert.ToString(rows["Batch_for"]).ToUpper() + "  |  " + Convert.ToString(rows["Roll_number"]).ToUpper() + "  |  " + Convert.ToString(rows["Balance_fee"]).ToUpper() + "  |  " + Convert.ToString(rows["Due_Date"]).ToUpper() + "  |  " + Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " + Convert.ToString(rows["Student_Code"]) + "  |  " + Convert.ToString(rows["Class"]) + "  |  " + Convert.ToString(rows["Division"]));
                }
            }
        }

        catch (Exception EX)
        {
        }
        return ilist;
    }
}
