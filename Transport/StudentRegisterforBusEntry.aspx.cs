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

public partial class Entry_StudentRegisterforBusEntry : System.Web.UI.Page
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
    public static string InsertupdateBus(List<string> ilist)
    {
        string strResult = "Error";
        int d = 0, d1 = 0, endmnth=0,d2=0;
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            endmnth = 12;
            DateTime date = new DateTime();
            if (ilist[9] != "null" && ilist[9] != "" && ilist[9] != "dd/MM/yyyy" && ilist[9] != null)
            {
                date = DateTime.ParseExact(ilist[9], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[9] = date.ToString("MM/dd/yyyy");
              
            }
            else
            {
                ilist[9] = null;
            }
            DateTime startdate = new DateTime();
            if (ilist[7] != "null" && ilist[7] != "" && ilist[7] != "dd/MM/yyyy" && ilist[7] != null)
            {
                startdate = DateTime.ParseExact(ilist[7], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[7] = startdate.ToString("MM/dd/yyyy");
               
                d2 = startdate.Month;
            }
            else
            {
                ilist[7] = null;
            }
            //int[] month=new int[12]{4,5,6,7,8,9,10,11,12,1,2,3};
            int[] month = new int[12] {6, 7, 8, 9, 10, 11, 12, 1, 2,3,4, 5 };//this is start month which is checking no of month from academic year 
            for (int i = 0; i < month.Length; i++)                              //eg. if academic year starts from april then start month will be 1.
            {
                if (d2 == month[i])
                {
                    d1 = i + 1;
                    break;
                }
            }
            string sql = string.Format(@"select fare from tblbusdetailsinfo where id={0} and Acadmic_year={1}", ilist[17], HttpContext.Current.Session["Year"]);
            string busfare = operationclass.ExecuteScalar4Command(sql);
            string sql1 = string.Format(@"select Serialno from tblbusdetailsinfo where id={0} and Acadmic_year={1}", ilist[17], HttpContext.Current.Session["Year"]);
            string busno = operationclass.ExecuteScalar4Command(sql1);

            string insertstatement = "";
            if (ilist[10] == "1")
            {
//                insertstatement = string.Format(@"if not exists(select * from tblStudentRegisterforBus where applicant_type='{1}' and acadmic_year='{0}')
//Begin  INSERT INTO tblStudentRegisterforBus
//   (Acadmic_year,applicant_type,batch_code,class_name ,division ,roll_number ,gr_number ,Source,
//Destination,BusFee,created_on,created_by,registrationdate,startmonth,endmonth)
//     VALUES
//({0},'{1}','{2}','{3}','{4}',{5},{6},'{7}','{8}',{9},Getdate(),{10},'{11}',{12},{13})
//select 100 end else begin select 50 end ",
//                                   Convert.ToInt32(HttpContext.Current.Session["Year"]), 
//                                   ilist[0], ilist[1], ilist[2],
//   ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], ilist[11], ilist[12]);

//                strResult = operationclass.ExecuteScalar4Command(insertstatement);
             
                insertstatement = string.Format(@"if not exists(select * from tblStudentRegisterforBus where applicant_type='{1}' and acadmic_year='{0}')
Begin  INSERT INTO tblStudentRegisterforBus
   (Acadmic_year,applicant_type,batch_code,class_name ,division ,roll_number ,Cur_address,
Destination,ServiceStart,BusFee,created_on,created_by,registrationdate,startmonth,endmonth,Totalmonth,Smonth,emonth,BFees,Serialno,IsCanceled)
     VALUES
({0},'{1}','{2}','{3}','{4}',{5},'{14}',
'{7}','{8}',{20},Getdate(),{10},'{11}',{12},{13},{15},'{16}','{17}',{9},'{19}',0)
select 100 end else begin select 50 end ",
                                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                  ilist[0], ilist[1], ilist[2],
  ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], d1, endmnth, ilist[15], ilist[16], ilist[11].ToUpper(), ilist[12].ToUpper(), ilist[17].ToUpper(), busno,busfare);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                string entryfeebus = operationclass.ExecuteScalar4Command(string.Format(@"select count(Receipt_No) No from tblfeemaster where Applicant_No={1} and Acadmic_Year={0} and Fee_Type=11", HttpContext.Current.Session["Year"], ilist[0]));
                //if (entryfeebus == "0")
               // {
                    insertstatement = string.Format(@"if  exists(select * from tblStudentRegisterforBus where applicant_type='{4}' and acadmic_year={5})
Begin  Update  tblStudentRegisterforBus set
Destination='{0}',BusFee={14},Modified_on=Getdate(),Modified_by='{3}',registrationdate='{6}',Smonth='{7}', emonth='{8}',startmonth={9},endmonth={10},Cur_address='{11}',ServiceStart='{1}',Totalmonth={12},Serialno='{15}',BFees={2} where applicant_type='{4}' and acadmic_year={5}
select 150 end else begin select 50 end 
", ilist[6], ilist[7], ilist[8], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
     ilist[0], Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[9], ilist[11], ilist[12], d1, endmnth, ilist[15], ilist[16], ilist[17], busfare, busno);

                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                //}
                //else {
                //    strResult =  "10";
                //}
            }



         string   sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.ID,a.gr_number,
isnull(convert(varchar,a.registrationdate,103),'') registrationdate,
upper(surname) 'surname',upper(name) 'name',upper(Father_Name) 'Father_Name',a.class_name 'STD',upper(a.Division) as 'DIV',
b.batchcode 'Batch',isnull(d.ID,0)ID,upper(d.stopname) stopname,Busfee,startmonth,endmonth,Cur_address,Convert(varchar(20),ServiceStart,103) ServiceStart,Totalmonth,Smonth,emonth,BFees,a.Serialno,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number    
from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c,tblbusdetailsinfo d
where a.class_name collate database_default =b.class_name collate database_default  and applicant_type=student_code and a.division=b.division and a.acadmic_year={0} and a.applicant_type='{1}'   and a.Destination=d.stopname  
and a.batch_code collate database_default =b.BatchCode collate database_default and a.Serialno collate database_default =d.Serialno collate database_default  and d.Acadmic_year=a.acadmic_year
", Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0]);
         DataTable dtform = operationclass.GetTable4Command(sqladmisson);  //sets details in session for registraion form
         HttpContext.Current.Session["registerbusstudent"] = dtform;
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
                List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
                string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
                string sqlgetstudent = string.Format(@"select distinct applicant_type, surname,name,father_name,
batch_code,class_name,isnull(gr_number,0)gr_number,roll_number,division from tbladmissionfeemaster where lower(applicant_type)!='new' and 
applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0  and batch_code in ({2})",
                       student, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
                DataTable dtadmission = operation.GetTable4Command(sqlgetstudent);
                string address = operation.ExecuteScalar4Command(string.Format(@"select Res_Address from tblstudentmaster where Student_Code={0} ", student));
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.StudentCode = Convert.ToString(row["applicant_type"]).ToLower();
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        bussiness.SurName = Convert.ToString(row["surname"]);
                        bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        bussiness.strClass = Convert.ToString(row["class_name"]);
                        bussiness.BatchCode = Convert.ToString(row["batch_code"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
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
        string selectstatement = string.Format(@"select ID,Source,Destination,bus_no,Amount from tblbusmaster where bus_no={0} and Acadmic_year={1}",no,HttpContext.Current.Session["Year"]);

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
                        bussiness.Amount=Convert.ToInt32(row["Amount"]);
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
            if (code == "0")

                sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',
isnull(convert(varchar,a.registrationdate,103),'') Date,a.registrationdate,
a.roll_number,a.gr_number,
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',upper(surname)surname,Roman_Keyword+'/'+upper(a.Division)  'Std',b.batchcode 'Batch',
upper(Destination) Destination,Busfee,startmonth,endmonth,a.Serialno from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c
where a.class_name=b.class_name and applicant_type=student_code and a.division=b.division and 
a.batch_code=b.BatchCode and a.acadmic_year={0} and a.batch_code in ({1})
order by registrationdate
", Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);

            else
                sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.ID,a.gr_number,
isnull(convert(varchar,a.registrationdate,103),'') Date,a.registrationdate,
upper(surname) 'surname',upper(name) 'name',upper(Father_Name) 'Father_Name',a.class_name 'STD',upper(a.Division) as 'DIV',
b.batchcode 'Batch',isnull(d.ID,0)ID,upper(d.stopname) stopname,Busfee,startmonth,endmonth,Cur_address,Convert(varchar(20),ServiceStart,103) ServiceStart,Totalmonth,Smonth,emonth,BFees,a.Serialno,Self_Moblie_Number,Father_Mobile_number,Mother_Mobile_Number    
from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c,tblbusdetailsinfo d
where a.class_name collate Database_default=b.class_name collate Database_default and applicant_type=student_code and a.division=b.division and a.acadmic_year={0} and a.ID='{1}'   and a.Destination=d.stopname  and a.batch_code=b.BatchCode 
and a.Serialno collate Database_default=d.Serialno collate Database_default and d.Acadmic_year=a.acadmic_year
and a.batch_code in ({2})
order by registrationdate ", Convert.ToInt32(HttpContext.Current.Session["Year"]), code,BatchCodeList);

            DataTable dtadmission = operation.GetTable4Command(sqladmisson);
            DateTime date = new DateTime();
            if (dtadmission.Rows.Count > 0)
            {
                //HttpContext.Current.Session["registerbusstudent"] = dtadmission;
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
                        bussiness.Date = Convert.ToString(row["Date"]);
                        bussiness.Name = Convert.ToString(row["Name"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"]);
                        bussiness.strClass = Convert.ToString(row["STD"]);
                        bussiness.BatchCode = Convert.ToString(row["Batch"]);
                        bussiness.Amount = Convert.ToDecimal(row["Busfee"]);
                        bussiness.Destination = Convert.ToString(row["Destination"]);
                        bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                        bussiness.ServiceTax = Convert.ToString(row["Serialno"]);
                        ilist.Add(bussiness);
                    }
                }
                else
                {
                    HttpContext.Current.Session["registerbusstudent"] = dtadmission;
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        date = DateTime.ParseExact(Convert.ToString(row["ServiceStart"]), "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                        string startdate = date.ToString("MMMM");
                        string yr = operation.ExecuteScalar4Command(string.Format(@"select acadmicyear from tblcompanymaster where CompanyCode={0}", HttpContext.Current.Session["Year"]));
                        string[] yr1 = yr.Split('-');
                        string year = yr1[0];
                        string y = year.Substring(year.Length-2);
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
                        bussiness.Date = Convert.ToString(row["Date"]);
                        bussiness.EmailAddress = Convert.ToString(row["Smonth"]);
                        bussiness.ATD = Convert.ToString(row["emonth"] == DBNull.Value ? "" : row["emonth"]);
                        bussiness.CompanyAddress = Convert.ToString(row["Cur_address"]);
                        bussiness.DueDate = Convert.ToString(row["Totalmonth"]);
                        bussiness.EnqDate = Convert.ToString(row["ServiceStart"]);
                        bussiness.AdditionalFee = Convert.ToDecimal(row["BFees"]);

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
           DataTable dtmain = (DataTable)HttpContext.Current.Session["registerbusstudent"];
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
            DataTable dtorg = operation.GetTable4Command(string.Format(@"select * from tblorgmaster"));
           // dtfeedetails = operation.GetTable4Command(sql);
            sb.Append("   <div>");
            sb.Append("   <table border='0' cellspacing='0' cellpadding='0' style='margin: auto;'>");
            sb.Append("       <tbody>");
            sb.Append("           <tr>");
            sb.Append("               <td width='197' rowspan='2' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       <img");
            sb.Append("                           width='71'");
            sb.Append("                           height='71'");
            sb.Append("                           src=\'../Images/Picture3.png\'");
            sb.Append("                       />");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='590' valign='top'>");
           //s sb.Append("<tr><td  style='width:100%; text-align:center;font-size: 11px;white-space: nowrap;overflow: hidden;' colspan='4'><h1 style='HEIGHT: 15px;'><u style='margin-left: -191px;'> " + "IRIS INTERNATIONAL SCHOOL" + "</u></h1></td></tr>");
            sb.Append("                   <p style='font-family:Arial Black;font-size: 24px; font-style: normal; font-variant: normal; font-weight: 700; line-height: 26.4px;  '>");
            sb.Append("                       " + dtorg.Rows[0]["OrgName"] + "");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("           <tr>");
            sb.Append("               <td width='590' valign='top'>");
            sb.Append("                   <p style='  font-size: 12px;  margin-block-end: 0px;' ><b>");
            //sb.Append("                       NALASOPARA (EAST) CBSE Aff. No. 1131176");
            sb.Append("                     " + dtorg.Rows[0]["address"] + "</b><b style='font-size: 12px; margin-left: 72px'>");
            sb.Append("         CBSE Aff. No. 1131176             </b>");
            sb.Append("                   </p>");
            sb.Append("                   <p style='font-size: 14px; margin-left: 50px; font-weight: bolder; margin-top: 1px;'>");
            sb.Append("                       (We are SCHOOL with very NEW concept)");
            sb.Append("                   </b></p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("       </tbody>");
            sb.Append("   </table>");
            sb.Append("   <p style='text-align:center;border-top:solid 2px; margin: 0px;'>");
            sb.Append("       <u>ENROLLMENT FORM FOR SCHOOL BUS SERVICE</u>");
            sb.Append("   </p>");
            //sb.Append("   <p >");
            //sb.Append("       <img");
            //sb.Append("           width='141'");
            //sb.Append("           height='64'");
            //sb.Append("           src=\'../Images/bus.png\'");
            //sb.Append("           alt='Bus Clipart - Etsy'");
            //sb.Append("       />");
            //sb.Append("   </p>");
            sb.Append("   <table cellpadding='0' cellspacing='0'>");
            sb.Append("       <tbody>");
            sb.Append("           <tr>");
            sb.Append("               <td width='101' height='120'>");
            //sb.Append("   <p style='padding-left:140px; padding-right:180px'>");
            sb.Append("   <p style='padding-left:90px; padding-right:100px'>");
            sb.Append("       <img");
            sb.Append("           src=\'../Images/bus.png\'");
            sb.Append("           alt='Bus Clipart - Etsy'");
            sb.Append("       />");
            sb.Append("   </p>");
            sb.Append("</td>");
            sb.Append("               <td width='280' height='120'>");
            //sb.Append("   <p style='padding:1px;line-height:30px;'>");
            sb.Append("   <p style='padding:1px;line-height:22px; font-size: 14px;'>");
            
            string year = Convert.ToString(HttpContext.Current.Session["acadmicyear"]);
            string y = year.Substring(2, 2);
            string yn = year.Substring(7, 2);

            sb.Append(" <strong>      ACD. YEAR : 20" + y + "- " + yn + " </br>FORM NO.:" + Convert.ToString(dt.Rows[0]["ID"]) + "</br>BUS NO.:" + dt.Rows[0]["Serialno"] + " </br> STOP");
            sb.Append("       NAME :" + dt.Rows[0]["stopname"] + " ");
           sb.Append("   </strong>");
            sb.Append("   </p>");
            sb.Append("</td>");
            sb.Append("               <td width='101' height='120' border=1px;>");
            sb.Append("                   <table cellpadding='0' border=1 cellspacing='0' width='100%' height='100%'>");
            sb.Append("                       <tbody>");
            sb.Append("                           <tr>");
            sb.Append("                               <td>");
            sb.Append("                                   <div>");
            sb.Append("                                       <p>");
            sb.Append("                                           <strong></strong>");
            sb.Append("                                       </p>");
            sb.Append("                                       <p>");
            sb.Append("                                           <strong></strong>");
            sb.Append("                                       </p>");
            sb.Append("                                       <p align='center' > ");
            sb.Append("                                           Paste &amp; Staple Photos of the");
            sb.Append("                                           Students");
            sb.Append("                                       </p>");
            sb.Append("                                   </div>");
            sb.Append("                               </td>");
            sb.Append("                           </tr>");
            sb.Append("                       </tbody>");
            sb.Append("                   </table>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("       </tbody>");
            sb.Append("   </table>");
       //     sb.Append("   <strong>");
       ////     string year = Convert.ToString(HttpContext.Current.Session["acadmicyear"]);
       ////    string y= year.Substring(2,2);
       // //    string yn= year.Substring(7,2);

       //     sb.Append("       ACD. YEAR : 20" + y + "- " + yn + " FORM NO.:" + Convert.ToString(dt.Rows[0]["ID"]) + "BUS NO.:" + dt.Rows[0]["Serialno"] + " <u> </u> STOP");
       //      sb.Append("       NAME :" + dt.Rows[0]["stopname"] + " ");
       //     sb.Append("   </strong>");
            sb.Append("   <p>");
            sb.Append("       <strong></strong>");
            sb.Append("   </p>");
            sb.Append("   <p>");
            sb.Append("       <strong></strong>");
            sb.Append("   </p>");
            sb.Append("   <p style='font-size: 14px;'>");
            sb.Append("       <strong>I, Mr. / Mrs." + dt.Rows[0]["Father_Name"] + "</strong>");
            sb.Append("       Parent / Guardian of");
            sb.Append("       <strong>");
            sb.Append("           Mast. / Ms." + dt.Rows[0]["Name"] + "  &nbsp;&nbsp;&nbsp;&nbsp;Std." + dt.Rows[0]["STD"] + "  &nbsp;&nbsp;&nbsp;&nbsp;Div." + dt.Rows[0]["DIV"] + "  &nbsp;&nbsp;&nbsp;&nbsp;Roll No." + dt.Rows[0]["roll_number"] + "");
            sb.Append("       </strong>");
            sb.Append("       wish to enrol my child for the use of your bus service(s) for my Son /");
            sb.Append("       Daughter. I agree to the rules specified overleaf and shall abide by");
            sb.Append("       the undertaking annexed, herewith.");
            sb.Append("   <br>");
            //sb.Append("   <p style='font-size: 14px;'>");
            sb.Append("       I understand that the Bus Fee will be determined and made known, well");
            sb.Append("       in advance, before commencement of the school session, after compiling");
            sb.Append("       the Bus Routes, cost of transportation and other operative expenses.");
            sb.Append("   <br>");
            //sb.Append("   <p style='font-size: 14px;'>");
            sb.Append("       I also understand that the buses operated by and on behalf of the");
            sb.Append("       School, comply with all safety and security norms and rules as");
            sb.Append("       prescribed by the Regional Transport Commissioner.");
            sb.Append("   </p>");
            sb.Append("   <p style=' margin: 6px 0px; font-size: 13px;'>");
            sb.Append("       <strong>1. </strong>");
            sb.Append("       <strong>Address. " + dt.Rows[0]["Cur_address"] + "</strong>");
            sb.Append("   </p>");
            //sb.Append("   <table cellpadding='0' cellspacing='0' align='left'>");
            //sb.Append("       <tbody>");
            //sb.Append("           <tr>");
            //sb.Append("               <td width='35' height='0'>");
            //sb.Append("               </td>");
            //sb.Append("           </tr>");
            //sb.Append("           <tr>");
            //sb.Append("               <td>");
            //sb.Append("               </td>");
            //sb.Append("               <td>");
            //sb.Append("                   <img");
            //sb.Append("                       width='722'");
            //sb.Append("                       height='2'");
            //sb.Append("                       src='file:///C:/Users/SSd2/AppData/Local/Temp/msohtmlclip1/01/clip_image005.gif'");
            //sb.Append("                   />");
            //sb.Append("               </td>");
            //sb.Append("           </tr>");
            //sb.Append("       </tbody>");
            //sb.Append("   </table>");
            //sb.Append("   <br clear='ALL'/>");
            sb.Append("   <strong></strong>");
            sb.Append("   <p style='  font-size: 13px;    margin: 6px 0px;'>");
            sb.Append("       <strong>2. </strong>");
            sb.Append("       <strong>Contact Nos : (Father) 1." + Convert.ToString(dt.Rows[0]["Father_Mobile_number"] == "" ? " ___________" : Convert.ToString(dt.Rows[0]["Father_Mobile_number"]) == "0" ? "___________" : dt.Rows[0]["Father_Mobile_number"]) + "  2.___________</strong>");
            sb.Append("   </p>");
            sb.Append("   <p style=' font-size: 13px; margin: 6px 0px;'>");
            sb.Append("     &nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <strong>(Mother) 1." + Convert.ToString(dt.Rows[0]["Mother_Mobile_Number"] == "" ? "___________" : Convert.ToString(dt.Rows[0]["Mother_Mobile_Number"]) == "0" ? "___________" : dt.Rows[0]["Mother_Mobile_Number"]) + "  2.___________(Res.) " + Convert.ToString(dt.Rows[0]["Self_Moblie_Number"] == "0" ? "___________" : dt.Rows[0]["Self_Moblie_Number"]) + "</strong>");
            sb.Append("   </p>");
            sb.Append("   <p  style=' font-size: 13px;  margin: 6px 0px;'>");
            sb.Append("       <strong>3. </strong>");
            sb.Append("       <strong>");
            sb.Append("           Bus Service Start Date :" +dt.Rows[0]["ServiceStart"]+ " Start");
            sb.Append("           Month :" + dt.Rows[0]["Smonth"] + "  End Month :" + dt.Rows[0]["emonth"] + "  Total Months :" + dt.Rows[0]["Totalmonth"] + "");
            sb.Append("       </strong>");
            sb.Append("   </p>");
            sb.Append("   <p style='  font-size: 13px;     margin: 6px 0px;'>");
            sb.Append("       <strong>4. </strong>");
            sb.Append("       <strong>");
            string bmfees =NumberToText( Convert.ToInt16(dt.Rows[0]["BFees"]),true);
            sb.Append("           (a) Bus fee per Month : Rs." + dt.Rows[0]["Busfee"] + "(in figure) (in word)" + bmfees + "");
            sb.Append("       </strong>");
            sb.Append("       <strong> </strong>");
            sb.Append("       <strong><u> </u></strong>");
            sb.Append("       <strong><u> </u></strong>");
            sb.Append("       <strong></strong>");
            sb.Append("   </p>");
            sb.Append("   <p  style='  font-size: 13px;   margin: 6px 0px;'>");
            sb.Append("       <strong>");
            sb.Append("           &nbsp;&nbsp;&nbsp;&nbsp;(b) Total Bus Fee for the year : Rs. :" + dt.Rows[0]["BFees"] + " (in figure) (in");
            string bfees =NumberToText( Convert.ToInt16(dt.Rows[0]["BFees"]),true);
            sb.Append("           word) " + bfees + "");
            sb.Append("       </strong>");
            sb.Append("   </p>");
            sb.Append("   <p style='   font-size: 13px;   margin: 6px 0px;'>");
            sb.Append("       <strong></strong>");
            sb.Append("   </p>");
            sb.Append("   <p  style=' font-size: 13px;  margin: 6px 0px;'>");
            sb.Append("       <strong>5. </strong>");
            sb.Append("       <strong>Bus Fees Payment Schedule</strong>");
           
            sb.Append("   <table border='1' cellspacing='0' cellpadding='0'>");
            sb.Append("       <tbody style='font-size:13px;'>");
            sb.Append("           <tr>");
            sb.Append("               <td width='67' valign='top'>");
            sb.Append("                   <p align='center'>");
            sb.Append("                       Sr. No.");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='161' valign='top'>");
            sb.Append("                   <p align='center'>");
            sb.Append("                       Period");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='215' valign='top' style='text-align:center'>");
            sb.Append("                   <p>");
            sb.Append("                       Date of Instalments");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("           <tr>");
            sb.Append("               <td width='67' valign='top'>");
            sb.Append("                   <p align='center'>");
            sb.Append("                       1.");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='161' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       April to June");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='215' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       On or Before 20th March");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("           <tr>");
            sb.Append("               <td width='67' valign='top'>");
            sb.Append("                   <p align='center'>");
            sb.Append("                       2.");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='161' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       July to September");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='215' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       On or Before 10th June");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("           <tr>");
            sb.Append("               <td width='67' valign='top'>");
            sb.Append("                   <p align='center'>");
            sb.Append("                       3.");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='161' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       October to December");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='215' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       On or Before 10th September");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("           <tr>");
            sb.Append("               <td width='67' valign='top'>");
            sb.Append("                   <p align='center'>");
            sb.Append("                       4.");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='161' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       January to March");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("               <td width='215' valign='top'>");
            sb.Append("                   <p>");
            sb.Append("                       On or Before 10th December");
            sb.Append("                   </p>");
            sb.Append("               </td>");
            sb.Append("           </tr>");
            sb.Append("       </tbody>");
            sb.Append("   </table>");
            sb.Append("   </p>");
            sb.Append("   <p>");
            sb.Append("       <strong></strong>");
            sb.Append("   </p>");
            sb.Append("   <div align='center' style='    font-size: 14px;'>");
            sb.Append("       <strong><u>RULES AND REGULATIONS</u></strong>");
            sb.Append("       <strong></strong>");
            sb.Append("   </div>");
            sb.Append("   <p style='  font-size: 14px;   margin-top: 0px;  margin-bottom: 0px;' >");
            sb.Append("       The Parents,");
            //sb.Append("   </p>");
            sb.Append("   <br>");
            sb.Append("       In order to provide safe and efficient transportation services for your");
            sb.Append("       child please review and discuss the following rules/regulations.");
            sb.Append("       <strong>");
            sb.Append("           The school bus is an extension of the classroom. All violations");
            sb.Append("           will be addressed accordingly.");
            sb.Append("       </strong>");
            sb.Append("       Therefore, students should be aware of and obey the following safety");
            sb.Append("       rules:");
            sb.Append("   </p>");
            sb.Append(" <ol type='1' style='font-size: 14px; margin: 0px 1px;'>  ");
            sb.Append("      <li>  Cooperate with the driver. Your safety and your life depend on it!</li>");
            sb.Append("      <li> Arrive before time to the bus stop. The bus will not wait. Due to");
            sb.Append("       traffic, inclement weather or route changes, the bus may arrive 5");
            sb.Append("       minutes earlier or 5 minutes later than the designated bus stop time.</li>");
            sb.Append("  <li>");
            sb.Append("      Follow the driver's instructions and obey the driver's signals when");
            sb.Append("       loading or unloading, or waiting for the bus.");
            sb.Append("   </li>");
            sb.Append("   <li>");
            sb.Append("        Boarding or exiting the bus at a stop other than your assigned stop");
            sb.Append("       will not be allowed without written permission from a parent/guardian,");
            sb.Append("       signed by   the principal.");
            sb.Append("  </li> ");
            sb.Append("   <li>");
            sb.Append("        Remain quiet so as not to distract the driver &amp; do not extend");
            sb.Append("       head, arms, or hands out of the bus windows.");
            sb.Append("   </li>");
            sb.Append("   <li>");
            sb.Append("        Do not make any noise when the bus is stopping at intersections or");
            sb.Append("       railroad tracks.");
            sb.Append("   </li>");
            sb.Append("  <li>");
            sb.Append("        Stay in your assigned seat and keep the aisle and rear emergency");
            sb.Append("       exit clear.");
            sb.Append("  </li>");
            sb.Append("   <li>");
            sb.Append("       Remain seated while the bus is in motion &amp; sit facing forward,");
            sb.Append("       with your belongings on your lap or under the seat.");
            sb.Append("   </li>");
            sb.Append("   <li>");
            sb.Append("        Do not throw paper or objects on bus floor or out of windows &amp;");
            sb.Append("       do not eat or drink in the bus.");
            sb.Append("   </li>");
            sb.Append("   <li>");
            sb.Append("        Do not use emergency door except for emergencies.");
            sb.Append("   </li>");
            sb.Append("   <li>");
            sb.Append("        Do not bring any glass objects in the bus (except eye-glasses");
            sb.Append("       prescribed by a doctor).");
            sb.Append("   </li>");
            sb.Append("   <li>");
            sb.Append("        Do not hold any sharp objects, including pencils or ink pens, in");
            sb.Append("       your hands or in your shirt pockets.");
            sb.Append("   </li>");
            sb.Append("   <li>");
            sb.Append("        Do not use or bring in the bus: tobacco, matches, lighters, obscene");
            sb.Append("       materials, alcohol, drugs, or weapons.");
            sb.Append("   </li>");
            sb.Append("   <li>");
            sb.Append("        During the examinations the buses may be delayed in taking students");
            sb.Append("       home by an hour or more.");
            sb.Append("   </li></ol>");
            sb.Append("</div>");
            sb.Append("<br clear='all'/>");
            sb.Append("<div>");
            sb.Append("   <p style='  font-size: 14px;  margin-top: 0px;'>");
            sb.Append("   <br>");
            sb.Append("       Date :" +date + "");
            //sb.Append("   </p>");
            //sb.Append("   <br clear='all'/>");

            sb.Append("   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;  Signature of Parents / Guardian: ______________ &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;  &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; <strong>1/2</strong>");
            sb.Append("   </p>");
            sb.Append("   <br clear='all'/>");
            //sb.Append("   <p align='center'>");
            //sb.Append("       <strong>1/2</strong>");
            //sb.Append("   </p>");
            sb.Append("</div>");
            sb.Append("<br clear='all'/>");
            sb.Append("<div>");
            sb.Append("   <p align='center'>");
            sb.Append("       <strong><u>IMPORTANT TERMS AND CONDITIONS</u></strong>");
            sb.Append("       <strong></strong>");
            sb.Append("   </p>");
            sb.Append("   <ol type='1' style='font-size: 13px;'><p><li>");
            sb.Append("        The buses are operated on contract basis and the bus contractor");
            sb.Append("       decides the routes, timings and also takes predicted safety measures");
            sb.Append("       for the children traveling in the school bus. The school is just acting");
            sb.Append("       as a catalyst / agent for the convenience of the parents and");
            sb.Append("       facilitating cost effective, and efficient service and it is stipulated");
            sb.Append("       and understood that the School (including its management and");
            sb.Append("       administration) shall not incur any liability, legal / financial or");
            sb.Append("       otherwise arising out of and in connection with providing such services");
            sb.Append("       and the students, their parents, guardians and legal assigns shall be");
            sb.Append("       deemed to accept and acknowledge this stipulation.");
            sb.Append("   </li></p>");
            sb.Append("  <p><li>");
            sb.Append("        The pickup point is based on the profile of the addresses where the");
            sb.Append("       child stays in the locality. The bus charges are decided according to");
            sb.Append("       the distance of the pickup point from the school and also may increase");
            sb.Append("       from time to time as and when there is a hike in the fuel charges,");
            sb.Append("       taxes, insurance etc are levied by the government on the bus");
            sb.Append("       contractors.");
            sb.Append("   </li></p>");
            sb.Append("  <p><li>");
            sb.Append("       <strong> </strong>");
            sb.Append("       The contractor is solely responsible for the safety of the children");
            sb.Append("       traveling in the school bus only when the child is in the bus, and not");
            sb.Append("       after getting down either at school or at the opted bus stop");
            sb.Append("       (residence). Bus contractor will take utmost care of the students and");
            sb.Append("       will take all the necessary steps required for the safety of children");
            sb.Append("       traveling.");
            sb.Append("       <strong>");
            sb.Append("           Please note that school authority or the bus contractor is not");
            sb.Append("           responsible for any unforeseen circumstances or mishap if any");
            sb.Append("           occurs which is beyond their control.");
            sb.Append("       </strong>");
            sb.Append("   </li></p>");
            sb.Append("  <p> <li>");
            sb.Append("        The School is providing this facility of contract school buses");
            sb.Append("       purely as a help and assistance to the students and undertakes no");
            sb.Append("       responsibility and liability for any loss or injury that may be");
            sb.Append("       sustained by a student or a parent arising out of availing such");
            sb.Append("       facilities. Responsibility or liability for any negligence or breach of");
            sb.Append("       duty in this connection, shall exclusively rest with the Contractor,");
            sb.Append("       his driver(s), conductor(s) or attendant(s) and NOT with the school.");
            sb.Append("       The parents and students undertake and agree not to initiate or");
            sb.Append("       maintain any action against the School and hereby waive all rights and");
            sb.Append("       remedies in this behalf, against the School.");
            sb.Append("   </li></p>");
            sb.Append("   <p><li>");
            sb.Append("       <strong> </strong>");
            sb.Append("       <strong>");
            sb.Append("           Students Withdrawing from the bus service in Mid of the academic");
            sb.Append("           year Full Years Fees will be Charged. Except if the child leaves");
            sb.Append("           the school or transfers the school or residence for which 1 months");
            sb.Append("           advance written notice with the proof for the same is required.");
            sb.Append("           Refunds of actual only will be given.");
            sb.Append("       </strong>");
            sb.Append("   </li></p>");
            sb.Append("   <p><li>");
            sb.Append("       <strong> </strong>");
            sb.Append("       <strong>");
            sb.Append("           Full fees for both ways will be charged even if students are");
            sb.Append("           traveling one way only.");
            sb.Append("       </strong>");
            sb.Append("   </li></p>");
            sb.Append("   <p><li>");
            sb.Append("       <strong> </strong>");
            sb.Append("       <strong>");
            sb.Append("           In case of dishonour of a cheque, penalty of Rs. 500 /- will be");
            sb.Append("           charged per transaction as Bank Charges. Any delay in payment");
            sb.Append("       </strong>");
            sb.Append("       <strong>");
            sb.Append("           or stop payments or under pending of bus fees, the school exam");
            sb.Append("           result(s) will stand hold till its complete clearance.");
            sb.Append("       </strong>");
            sb.Append("   </li></p>");
            sb.Append("      <p><li> <strong>8) </strong>");
            sb.Append("       <strong>");
            sb.Append("           Complaints regarding the school bus service will be entertained");
            sb.Append("           only by the concerned supervisor of the school.");
            sb.Append("       </strong>");
            sb.Append("   </li></p>");
            sb.Append("   <p><li>");
            sb.Append("       <strong> </strong>");
            sb.Append("       <strong>");
            sb.Append("           In case of any breakdown, a service vehicle will be deputed within");
            sb.Append("           15-20 minutes at the breakdown site. Similarly, there may be");
            sb.Append("           abnormal delays in cases of heavy rainfall and other unforeseen and");
            sb.Append("           unavoidable circumstances resulting in Traffic Jams &amp; resultant");
            sb.Append("           delay. Parents are requested to bear with such eventualities and");
            sb.Append("           cooperate whole-heartedly, which will be highly appreciated.");
            sb.Append("       </strong>");
            sb.Append("   </li></p>");
            sb.Append("   <p><li>");
            sb.Append("       <strong> </strong>");
            sb.Append("       <strong>");
            sb.Append("           The bus fees are charged from the month of service up to the month");
            sb.Append("           of April of the academic year.");
            sb.Append("       </strong>");
            sb.Append("   </li><p>");
            sb.Append("   <p><li>");
            sb.Append("       <strong> </strong>");
            sb.Append("       <strong>");
            sb.Append("           Before filling the bus form, parents are requested to be satisfied");
            sb.Append("           with the bus route, pick-up and drop-off points, timings and");
            sb.Append("           service.");
            sb.Append("       </strong>");
            sb.Append("   </li><p>");
            sb.Append("   <p><li>");
            sb.Append("       <strong> </strong>");
            sb.Append("       <strong>");
            sb.Append("           Fees amount is subject to change without any prior notice if there");
            sb.Append("           is a suitable reason e.g. hike in fuel, taxes, insurance etc.");
            sb.Append("       </strong>");
            sb.Append("   </li></p>");
 

            sb.Append("       <strong>PLEASE NOTE :- </strong>");
            sb.Append("Students will be enrolled on<strong>'First come First served' </strong>basis and rest will be        <strong><u>Waitlisted</u></strong>");

            sb.Append("       I shall not hold school or its bus contractor or its staff responsible");
            sb.Append("       for any inconvenience or problems e.g. untoward incident or mishap");
            sb.Append("       regarding transporting of my son / daughter / ward.");

            sb.Append("       <strong>");
            sb.Append("           <u>");
            sb.Append("             <p> I am aware that the conveyance facility provided to me is a");
            sb.Append("               privilege and not a right.");
            sb.Append("           </u>");
            sb.Append("       </strong>");
            sb.Append("       <strong></strong>");
  
            sb.Append("       <br>I agree to abide by the above terms and conditions to enrol my son /");
            sb.Append("       daughter / ward for school bus service and request you to kindly accept");
            sb.Append("       my requisition form.</p>");

            sb.Append("      <p style='  margin: 6px 0px;'> <strong>Sign. Parents / Guardian:<u> </u></strong></p>");

            sb.Append("       <strong></strong>");

            sb.Append("       <p style='  margin: 6px 0px;'><strong>Student’s Name: " + dt.Rows[0]["Name"] + "</strong>");
            sb.Append("   </p>");
            sb.Append("   <p style='  margin: 6px 0px;'>");
            //sb.Append("       <strong></strong>");
            //sb.Append("   </p>");
            //sb.Append("</div>");
            //sb.Append("<br clear='all'/>");
            //sb.Append("<div>");
            //sb.Append("   <p>");
            sb.Append("       <strong>  Standard:" + dt.Rows[0]["STD"] + "</strong>");
            //sb.Append("   </p>");
            //sb.Append("   <br clear='all'/>");
            //sb.Append("   <p>");
            sb.Append("     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  <strong>  Div: " + dt.Rows[0]["DIV"] + "</strong>");
            //sb.Append("   </p>");
            //sb.Append("   <br clear='all'/>");
            //sb.Append("   <p>");
            sb.Append("   &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;    <strong>  Roll No.: " + dt.Rows[0]["roll_number"] + "</strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;  &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;  &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;  &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp;  &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; &nbsp;&nbsp; ");
            sb.Append("   <strong>2/2</strong></p>");
            sb.Append("</div>");
            sb.Append("<br clear='all'/>");
            sb.Append("<p>");
            sb.Append("   <strong></strong>");
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append("   <strong></strong>");
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append("   <strong></strong>");
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append("   <strong></strong>");
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append("   <strong></strong>");
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append("   <strong></strong>");
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append("   <strong></strong>");
            sb.Append("</p>");
            sb.Append("<p>");
            sb.Append("   <strong></strong>");
            sb.Append("</p>");
            //sb.Append("<p align='right'>");
            //sb.Append("   <strong>2/2</strong>");
            //sb.Append("</p>");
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
        string busno="";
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
            select = string.Format(@"select id,Serialno,RTORegistrationNo,stopname,Driver_Name,Attendant_Name,distance from tblbusdetailsinfo where stopname like '{0}%' and Acadmic_year={1};", sstop,HttpContext.Current.Session["Year"]);
            DataTable dt = op.GetTable4Command(select);

            if (dt.Rows.Count > 0) {
                foreach (DataRow Rows in dt.Rows) {
                    ilist.Add(Convert.ToString(Rows["Serialno"]).ToUpper() + "|" + Convert.ToString(Rows["stopname"]).ToUpper() + "|" + Convert.ToString(Rows["id"]).ToUpper() + "|" + Convert.ToString(Rows["distance"]).ToUpper()+ "|" + Convert.ToString(Rows["Driver_Name"]) + "|" + Convert.ToString(Rows["Attendant_Name"]));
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
    public static List<string> getmonth(string month)
    {
        //string[] dt;
        //dt = month.Split('/');
        BusinessEntities business = new BusinessEntities();
        List<string> ilist=new List<string>();
        DateTime m = DateTime.ParseExact(month, "dd/MM/yyyy", CultureInfo.InvariantCulture);
       
       string mo=  m.ToString("MMMM");
       int m1 = m.Month;
       int year = m.Year;
       string yr = Convert.ToString(year);
       string y = yr.Substring(yr.Length-2);
       
        int totalmonth=0;
    //  string totalmonth=(5-Convert.ToInt32(dt[1]))+1;
        //string[] ttlmnth = {"MARCH", "FEBRUARY", "JANUARY", "DECEMBER", "NOVEMBER", "OCTOBER", "SEPTEMBER", "AUGUST", "JULY", "JUNE", "MAY", "APRIL"};
        string[] ttlmnth = { "MAY","APRIL", "MARCH", "FEBRUARY", "JANUARY", "DECEMBER", "NOVEMBER", "OCTOBER", "SEPTEMBER", "AUGUST", "JULY", "JUNE" };
        for (int i = 0; i < ttlmnth.Length; i++) 
        {
            if (mo.ToUpper() == ttlmnth[i]) 
            {                            //it wil calculate total month .month start from april. eg: student
                totalmonth = i + 1;                                      //pay month of march then it will calulate month start march as 1 month.
                break;                                                  // if feburuary then it will  go in loop and caluculate 2 where it array start from march and go to february.
            }                                                         //it will calcute 1 from array and will add 1 then it become 2. it caculate month from array to till that month and add 1 in that and return result.
        }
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
        string sql = string.Format(@"select acadmicyear from tblcompanymaster where CompanyCode={0}",yr);
        OperationClass op = new OperationClass();
       string y= op.ExecuteScalar4Command(sql);
       string[] spyear = y.Split('-');
       string year = spyear[1];
       string r = year.Substring(year.Length - 2);
       string yearlast = spyear[0];
       string  rlast = year.Substring(year.Length - 2);
       return r;
    }
    [WebMethod]
    public static string getfee(string busid,string noofmonth)
    {
        string bus;
        OperationClass op = new OperationClass();
        string sql = string.Format(@"select fare from tblbusdetailsinfo where id={0} and Acadmic_year={1}", busid, HttpContext.Current.Session["Year"]);
        string busfee = op.ExecuteScalar4Command(sql);
        busfee = Convert.ToString(Convert.ToInt32(noofmonth) * Convert.ToInt32(busfee));
        return busfee;
    }

    [WebMethod]
    public static string checkdate(string date)
    {
        string result;
        OperationClass op = new OperationClass();
        string sql = string.Format(@"if exists(select *  from  tblcompanymaster where CompanyCode={0} and DATEDIFF(DAY,Financial_start,Convert(date,'{1}',105))>=0 and DATEDIFF(DAY,Financial_end,Convert(date,'{1}',105))<=0)
 begin select 100 end else begin select 150 end ", HttpContext.Current.Session["Year"],date);
          result = op.ExecuteScalar4Command(sql);


        return result;
    }
 
}

