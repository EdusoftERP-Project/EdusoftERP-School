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

public partial class HOSTEL_HostelRegistration : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    [WebMethod]
    public static List<string> GetDetailsOnStudentCode1(string ID, string RadioVal)
    {
        string selectStatement = "";
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        if (RadioVal == "1")
        {
            selectStatement = string.Format(@"select GirlsFees,BoysFees,a.Applicant_type , a.Surname, a.Name, a.Father_Name,b.BatchCode,a.Class_Name,a.Division,a.Roll_Number,a.Acadmic_Year,c.gender
from tbladmissionfeemaster a,tblbatchmaster b ,tblstudentmaster c,tblhostelfooding d
where RTRIM(LTRIM(lower(a.Applicant_type )))!='new' and a.Acadmic_Year=b.Acadmic_Year and   a.Batch_Code=b.BatchCode and
a.class_name=b.Batch_for and a.Applicant_type=c.student_code  and a.Acadmic_Year={0} and Applicant_type='{1}' and a.batch_code in ({2})", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID,BatchCodeList);
        }

        DataTable dt = operation.GetTable4Command(selectStatement);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ilist.Add(row["Applicant_type"].ToString() + " | " + row["Surname"].ToString() + " | " + row["Name"].ToString() + " | " + row["Father_Name"].ToString()
                    + " | " + row["BatchCode"].ToString() + " | " + row["Roll_Number"].ToString() + "| " + row["Class_Name"].ToString() + "|" + row["Division"].ToString()
                    + "|" + row["Acadmic_Year"].ToString() + "|" + row["gender"].ToString()
                      + " | " + row["GirlsFees"].ToString() + " | " + row["BoysFees"].ToString());
            }
        }

        return ilist;
    }

    [WebMethod]
    public static List<string> GetstudentCodeByClass(string StudentCode)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
            string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";

            string selectstatement = string.Format(@"select distinct Applicant_type, a.SurName,a.Name,a.Father_Name,
    batchCode,a.batch_id,
    class,a.Roll_Number from tbladmissionfeemaster a,tblbatchmaster_new c where 
    a.batch_id=c.batch_id
    and rtrim(ltrim(lower(a.applicant_type)))!='new' and 
    (Ltrim(Rtrim(a.surname)) like '{0}%' or Ltrim(Rtrim(a.name)) like '{0}%' or Ltrim(Rtrim(a.Applicant_type)) like '{0}%') and a.Acadmic_Year={1} and a.batch_code in ({2})
    order by batchCode ;", StudentCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);

            DataTable dt = opration.GetTable4Command(selectstatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    ilist.Add(Convert.ToString(rows["Applicant_type"]) + "  |  " +
                        Convert.ToString(rows["SurName"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["Father_Name"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["batchCode"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["batch_id"]).ToUpper() + "  |  " +
                        Convert.ToString(rows["class"]).ToUpper() + "  |  " +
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
    public static string GetDetailsOnStudentCode(string ID, string Val1, string Val2)
    {
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        string qry = "";
        if (Val1 == "3")
        {
            qry = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
 Gender,batchCode,a.Gr_Number,Batch_for,
a.roll_number,c.batch_id ,b.Acadmic_year
from tbladmissionfeemaster a,tblstudentmaster b, tblbatchmaster_new c 
where a.batch_id=c.batch_id and b.Student_Code=a.Applicant_type and
a.acadmic_year={0} and a.batch_code in ({2}) and lower(applicant_type)!='new' and applicant_type='{1}'  and isnull(iscancelled,0)!=1 and applicant_type=convert(varchar,student_code)",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), ID,BatchCodeList);
            DataTable dt = opration.GetTable4Command(qry);
            strResult = operation.ConvertDataTableTojSonString(dt);
        }
        else
        {
            if (Val2 == "5")
            {
                qry = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
 Gender,batchCode,a.Gr_Number,Batch_for,
a.roll_number,c.batch_id ,b.Acadmic_year,d.BoysFees
from tbladmissionfeemaster a,tblstudentmaster b, tblbatchmaster_new c,tblhostelfooding d 
where a.batch_id=c.batch_id and b.Student_Code=a.Applicant_type and
a.acadmic_year={0} and a.batch_code in ({2}) and lower(applicant_type)!='new' and applicant_type='{1}'  and isnull(iscancelled,0)!=1 and applicant_type=convert(varchar,student_code)",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), ID,BatchCodeList);
                DataTable dt = opration.GetTable4Command(qry);
                strResult = operation.ConvertDataTableTojSonString(dt);
            }
            else
            {
                qry = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,
 Gender,batchCode,a.Gr_Number,Batch_for,
a.roll_number,c.batch_id ,b.Acadmic_year,d.GirlsFees
from tbladmissionfeemaster a,tblstudentmaster b, tblbatchmaster_new c,tblhostelfooding d 
where a.batch_id=c.batch_id and b.Student_Code=a.Applicant_type and
a.acadmic_year={0} and a.batch_code in ({2}) and lower(applicant_type)!='new' and applicant_type='{1}'  and isnull(iscancelled,0)!=1 and applicant_type=convert(varchar,student_code)",
                                 Convert.ToInt32(HttpContext.Current.Session["Year"]), ID,BatchCodeList);
                DataTable dt = opration.GetTable4Command(qry);
                strResult = operation.ConvertDataTableTojSonString(dt);
            }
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

        qry = string.Format(@"select  ID ,RoomNo from tblBoarding_RoomMaster where Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }

    [WebMethod]
    public static string GetDetails1(string Id, string Val1, string Val2)
    {
        string str = string.Empty;
        string result = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        // select BoysFees,GirlsFees ,SecurityDeposite from tblBoarding_RoomMaster where RoomNo=5 and Academic_year=7

        if (Val2 == "3")
        {

            if (Val1 == "5")
            {
                str = string.Format(@"select BoysFees,SecurityDeposite ,MaximumStudent, booked , vacant from tblBoarding_RoomMaster where roomno={0} and Academic_year={1} order by roomno", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(str);
                result = operation.ConvertDataTableTojSonString(dt);
            }

            else
            {
                str = string.Format(@"select GirlsFees as fees ,SecurityDeposite ,MaximumStudent, booked , vacant from tblBoarding_RoomMaster where roomno={0} and Academic_year={1} order by roomno", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(str);
                result = operation.ConvertDataTableTojSonString(dt);
            }
        }
        else
        {
            if (Val1 == "5")
            {
                str = string.Format(@"select BoysFees from tblhostelfooding where  Academic_year={1}", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(str);
                result = operation.ConvertDataTableTojSonString(dt);
            }

            else
            {
                str = string.Format(@"select GirlsFees from tblhostelfooding where  Academic_year={1}", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(str);
                result = operation.ConvertDataTableTojSonString(dt);
            }
        }

        return result;

    }

    [WebMethod]
    public static string GetDetails12(string Val1, string Val2)
    {
        string str = string.Empty;
        string result = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        // select BoysFees,GirlsFees ,SecurityDeposite from tblBoarding_RoomMaster where RoomNo=5 and Academic_year=7

        if (Val2 == "3")
        {

            if (Val1 == "5")
            {
                str = string.Format(@"select BoysFees,SecurityDeposite ,MaximumStudent, booked , vacant from tblBoarding_RoomMaster where roomno={0} and Academic_year={1} order by roomno", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(str);
                result = operation.ConvertDataTableTojSonString(dt);
            }

            else
            {
                str = string.Format(@"select GirlsFees as fees ,SecurityDeposite ,MaximumStudent, booked , vacant from tblBoarding_RoomMaster where roomno={0} and Academic_year={1} order by roomno", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(str);
                result = operation.ConvertDataTableTojSonString(dt);
            }
        }
        else
        {
            if (Val1 == "5")
            {
                str = string.Format(@"select BoysFees from tblhostelfooding where  Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(str);
                result = operation.ConvertDataTableTojSonString(dt);
            }

            else
            {
                str = string.Format(@"select GirlsFees from tblhostelfooding where  Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                dt = operation.GetTable4Command(str);
                result = operation.ConvertDataTableTojSonString(dt);
            }
        }

        return result;

    }

    [WebMethod]
    public static string GetDetailsMess(string Id, string Val1)
    {
        string str = string.Empty;
        string result = string.Empty;
        DataTable dt = new DataTable();
        OperationClass operation = new OperationClass();
        // select BoysFees,GirlsFees ,SecurityDeposite from tblBoarding_RoomMaster where RoomNo=5 and Academic_year=7

        if (Val1 == "5")
        {
            str = string.Format(@"select BoysFees,SecurityDeposite ,MaximumStudent, booked , vacant from tblBoarding_RoomMaster where id={0} and Academic_year={1} order by roomno", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = operation.GetTable4Command(str);
            result = operation.ConvertDataTableTojSonString(dt);
        }

        else
        {
            str = string.Format(@"select GirlsFees as fees ,SecurityDeposite ,MaximumStudent, booked , vacant from tblBoarding_RoomMaster where id={0} and Academic_year={1} order by roomno", Id, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            dt = operation.GetTable4Command(str);
            result = operation.ConvertDataTableTojSonString(dt);
        }
        return result;

    }

    [WebMethod]
    public static string InsertData(string StudentCode, string Surname, string Name, string Fathername, string Batchcode, string Class, string Division, string Rollno, string Year, string RoomNo, string Date, string Gender, string chkH, string Hostelfees, string Messfees, string Securityfees, string Total, string Totalhos, string MaximumCapacity, string Val, string Val1)
    //   public static string InsertData(string StudentCode, string Date, string Surname, string Name, string Fathername, string Batchcode, string Rollno, string Year, string RoomNo, string Gender, string Hostelfees, string Messfees, string Securityfees, string Total, string Val)
    {
        string strResult = string.Empty;
        string qry = "",newDate="";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();


        if (Val == "1")
        {
            if (Val1 == "3")
            {
                string selectstatment = string.Format(@"select vacant from tblBoarding_RoomMaster where Academic_year={0} and RoomNo={1}  ", Convert.ToInt32(HttpContext.Current.Session["Year"]), RoomNo);

                DataTable dt = operation.GetTable4Command(selectstatment);
                string number = dt.Rows[0]["vacant"].ToString();
                if (number != "0")
                {
                  //Date1 = DateTime.ParseExact(Date, "mm/dd/yyyy", CultureInfo.InvariantCulture);
                    Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    newDate = Date1.ToString("MM/dd/yyyy");
                // Date = Date1.ToString("dd/MM/yyyy");

                    qry = string.Format(@" if not exists(select * from tblhostelregistration where StudentCode='{1}' and Acadmic_Year='{15}') begin 
insert into tblhostelregistration (date, StudentCode, Surname, Name, FatherName, BatchCode, RollNo, Year, RoomNo, Gender,
Hostel,HostelFees,SecurityFees,TotalFees,Maximumcapacity,Created_on,Acadmic_Year,Created_By,class_name , division ,In_Active)
 VALUES('{0}','{1}','{2}','{3}','{4}','{5}',{6},'{7}',{8},'{9}',
'{10}',{11},{12},{13},{14},GETDATE(),{15},{16}, '{17}', '{18}',0);
SELECT @@IDENTITY begin
update tblBoarding_RoomMaster
set booked=booked+1
where RoomNo={8} end
update tblBoarding_RoomMaster set Vacant=isnull(Vacant,0)-1 where RoomNo={8} 
end else begin
select -2 end", newDate, StudentCode, Surname, Name, Fathername, Batchcode, Rollno, Year, RoomNo, Gender,

             chkH, Hostelfees, Securityfees, Totalhos, MaximumCapacity,
                           Convert.ToInt32(HttpContext.Current.Session["Year"]),
                           Convert.ToInt32(HttpContext.Current.Session["UserId"]), Class, Division

                           );

                    strResult = operation.ExecuteScalar4Command(qry);
                }
            }
            //strResult = operation.ExecuteScalar4Command(qry);
            //return strResult;
            else
            {
                Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                newDate = Date1.ToString("MM/dd/yyyy");
               // Date = Date1.ToString("dd/MM/yyyy");

                qry = string.Format(@" if not exists(select * from tblMessregistration where StudentCode='{1}') begin 
insert into tblMessregistration (date, StudentCode, Surname, Name, FatherName, BatchCode, RollNo, Gender,Year,Messfees,TotalFees,class_name,division)
                                VALUES('{0}', '{1}',  '{2}',   '{3}',  '{4}',      '{5}',    {6},   {7}, {8}, {9},  {10},'{11}','{12}');
SELECT @@IDENTITY end select 100 ",
                                     newDate, StudentCode, Surname, Name, Fathername, Batchcode, Rollno, Gender, Year, Messfees, Total, Class, Division,
                                           Convert.ToInt32(HttpContext.Current.Session["Year"]),
                                           Convert.ToInt32(HttpContext.Current.Session["UserId"]));


                strResult = operation.ExecuteScalar4Command(qry);

            }
        }
        return strResult;

    }

    [WebMethod]
    public static string DisplayHostelRegistration()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        //qry = string.Format(@"select RegisterID,isnull(convert(varchar,a.date,103),'')Date,StudentCode,b.BatchCode,c.RoomNo,c.SecurityDeposite,a.Duration,a.Total from tblBoarding_HostelRegister a,tblbatchmaster_new b,tblBoarding_RoomMaster c where a.BatchID=b.Batch_ID and a.RoomNo=c.ID and  a.Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        qry = string.Format(@"select RegistrationID, ISNULL(convert(varchar,date,103),'') date, StudentCode, BatchCode, class_name,division,
RoomNo,SecurityFees, TotalFees from tblhostelregistration
where Year='{0}' and BatchCode in ({1}) ", Convert.ToInt32(HttpContext.Current.Session["Year"]),BatchCodeList);
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string DisplaymessRegistration()
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //qry = string.Format(@"select RegisterID,isnull(convert(varchar,a.date,103),'')Date,StudentCode,b.BatchCode,c.RoomNo,c.SecurityDeposite,a.Duration,a.Total from tblBoarding_HostelRegister a,tblbatchmaster_new b,tblBoarding_RoomMaster c where a.BatchID=b.Batch_ID and a.RoomNo=c.ID and  a.Academic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        qry = string.Format(@"select RegistrationID, ISNULL(convert(varchar,date,103),'') date, StudentCode, BatchCode,class_name,division, ISNULL(TotalFees,0)TotalFees from tblMessregistration", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);
        return strResult;
    }
    [WebMethod]
    public static string EditHostelInfo3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //        qry = string.Format(@"select distinct e.RegisterID,ISNULL(CONVERT(varchar,e.date,103),'')as Date, Applicant_Type as 'Student_Code',a.SurName,a.Name,a.Father_Name,batchCode,
        //a.roll_number,c.Class ,c.batch_id ,e.RoomNo,f.Fees,e.Duration,f.SecurityDeposite,e.Total from tbladmissionfeemaster a,tblbatchmaster_new c,tblstudentmaster d,tblBoarding_HostelRegister e,tblBoarding_RoomMaster f where a.batch_id=c.batch_id 
        //and a.acadmic_year={1} and lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and applicant_type=convert(varchar,student_code) and a.Applicant_type=e.StudentCode and e.BatchID=c.Batch_ID and e.RoomNo=f.id and RegisterID={0};", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        qry = string.Format(@"select distinct RegistrationID, ISNULL(CONVERT(varchar,date,103),'')as Date, StudentCode, Surname, Name, FatherName, BatchCode,
RollNo,Year, RoomNo, CASE WHEN Gender=3 then 'MALE' ELSE 'FEMALE' END Gender, Hostel, Mess, HostelFees, MessFees, SecurityFees, TotalFees, Maximumcapacity,class_name,division
 from tblhostelregistration where RegistrationID={0}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }


    [WebMethod]
    public static string EditmessInfo3(string ID)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = string.Empty;
        OperationClass operation = new OperationClass();

        //        qry = string.Format(@"select distinct e.RegisterID,ISNULL(CONVERT(varchar,e.date,103),'')as Date, Applicant_Type as 'Student_Code',a.SurName,a.Name,a.Father_Name,batchCode,
        //a.roll_number,c.Class ,c.batch_id ,e.RoomNo,f.Fees,e.Duration,f.SecurityDeposite,e.Total from tbladmissionfeemaster a,tblbatchmaster_new c,tblstudentmaster d,tblBoarding_HostelRegister e,tblBoarding_RoomMaster f where a.batch_id=c.batch_id 
        //and a.acadmic_year={1} and lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and applicant_type=convert(varchar,student_code) and a.Applicant_type=e.StudentCode and e.BatchID=c.Batch_ID and e.RoomNo=f.id and RegisterID={0};", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        qry = string.Format(@"select distinct RegistrationID,ISNULL(CONVERT(varchar,date,103),'')as Date, StudentCode, Surname, Name, FatherName, BatchCode,
RollNo,Year,  CASE WHEN Gender=3 then 'MALE' ELSE 'FEMALE' END Gender, MessFees, TotalFees,class_name,division
 from tblMessregistration where RegistrationID={0}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;
    }

    [WebMethod]
    //string StudentCode, string Surname, string Name, string Fathername, string Batchcode, string Rollno, string Year, string RoomNo, string Date, string Gender,string chk,  string Hostelfees, string Messfees, string Securityfees, string Total, string Val)
    //public static string UpdateHostelInfo(string RoomNo, string Date, string StudentCode, string BatchID, string Duration, string Total, string Val, string ID, string SecurityDeposite)
    //public static string UpdateHostelInfo(string StudentCode, string Surname, string Name, string Fathername, string Batchcode, string Rollno, string Year, string RoomNo, string Date, string Gender, string chkH, string chkM, string Hostelfees, string Messfees, string Securityfees, string Total, string Val, string MaximumCapacity, string Val1, string Totalhos)
    public static string UpdateHostelInf(string StudentCode, string Surname, string Name, string Fathername, string Batchcode, string Class, string Division, string Rollno, string Year, string RoomNo, string Date, string Gender, string Hostelfees, string Messfees, string Securityfees, string Total, string Totalhos, string MaximumCapacity, string Val, string Val1)
    {
        string strResult = string.Empty;
        DataTable dt = new DataTable();
        string qry = "";
        DateTime Date1 = DateTime.Now;
        OperationClass operation = new OperationClass();
        if (Val == "2")
        {
            if (Val1 == "3")
            {

                Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                // date,       StudentCode,    Surname,         Name,       FatherName,       BatchCode,       RollNo,      Year,     RoomNo,    Gender,     Hostel,     HostelFees,       MessFees,       SecurityFees,       TotalFees, Created_on, Created_By)    
                qry = string.Format(@"update tblhostelregistration set date='{0}', Surname='{1}', Name='{2}', FatherName='{3}', BatchCode='{4}', RollNo={5}, Year={6}, RoomNo={7}, 
Gender='{8}',HostelFees={9}, SecurityFees={10}, TotalFees={11}, Maximumcapacity={12}, Modified_on = GETDATE(),  Modified_by={13} ,class_name='{15}',division='{16}' where StudentCode='{14}'	SELECT '200' ",
Date1, Surname, Name, Fathername, Batchcode, Rollno, Year, RoomNo, Gender, Hostelfees, Securityfees, Totalhos, MaximumCapacity, Convert.ToInt32(HttpContext.Current.Session["UserId"]), StudentCode,Class,Division);

                dt = operation.GetTable4Command(qry);
                strResult = operation.ConvertDataTableTojSonString(dt);
            }

        }
        else
        {

            Date1 = DateTime.ParseExact(Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            // date,       StudentCode,    Surname,         Name,       FatherName,       BatchCode,       RollNo,      Year,     RoomNo,    Gender,     Hostel,     HostelFees,       MessFees,       SecurityFees,       TotalFees, Created_on, Created_By)    
            qry = string.Format(@"update tblMessregistration set date='{0}', Surname='{1}', Name='{2}', FatherName='{3}', BatchCode='{4}', RollNo={5}, Year={6}, RoomNo={7}, Gender='{8}',  MessFees={9},  TotalFees={10},
  Maximumcapacity={11} ,Modified_on = GETDATE(),  Modified_by={12},class_name='{14}',division='{15}'  where StudentCode='{13}';
	SELECT '200';",
          Date, Surname, Name, Fathername, Batchcode, Rollno, Year, RoomNo, Gender, Hostelfees, Total, MaximumCapacity, Convert.ToInt32(HttpContext.Current.Session["UserId"]), StudentCode,Class, Division);
            dt = operation.GetTable4Command(qry);

            strResult = operation.ConvertDataTableTojSonString(dt);

        }

        return strResult;
    }
}