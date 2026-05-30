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

public partial class Entry_StudentRegisterforBusEntry : System.Web.UI.Page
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
    public static string InsertupdateBus(List<string> ilist)
    {
        string strResult = "Error";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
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

            string insertstatement = "";
            if (ilist[10] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblStudentRegisterforBus where applicant_type='{1}' and acadmic_year='{0}')
Begin  INSERT INTO tblStudentRegisterforBus
   (Acadmic_year,applicant_type,batch_code,class_name ,division ,roll_number ,gr_number ,Source,
Destination,BusFee,created_on,created_by,registrationdate,startmonth,endmonth)
     VALUES
({0},'{1}','{2}','{3}','{4}',{5},{6},'{7}','{8}',{9},Getdate(),{10},'{11}',{12},{13})
select 100 end else begin select 50 end ",
                                   Convert.ToInt32(HttpContext.Current.Session["Year"]), 
                                   ilist[0], ilist[1], ilist[2],
   ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], ilist[11], ilist[12]);

                //strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                insertstatement = string.Format(@"if  exists(select * from tblStudentRegisterforBus where applicant_type='{4}' and acadmic_year={5})
Begin  Update  tblStudentRegisterforBus set
Source='{0}',Destination='{1}',BusFee={2},Modified_on=Getdate(),Modified_by='{3}',registrationdate='{6}',startmonth={7}, endmonth={8} where applicant_type='{4}' and acadmic_year={5}
select 150 end else begin select 50 end 
", ilist[6], ilist[7], ilist[8], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
 ilist[0], Convert.ToInt32(HttpContext.Current.Session["year"]), ilist[9], ilist[11], ilist[12]);

                
            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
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
                string sqlgetstudent = string.Format(@"select distinct applicant_type, surname,name,father_name,
batch_code,class_name,isnull(gr_number,0)gr_number,roll_number,division from tbladmissionfeemaster where lower(applicant_type)!='new' and 
applicant_type='{0}' and acadmic_year={1} and isnull(iscancelled,0)=0 ",
                       student, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dtadmission = operation.GetTable4Command(sqlgetstudent);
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
    public static List<BusinessEntities> GetDetails(string code)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string sqladmisson = "";
            if (code == "0")

                sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.gr_number,
upper(surname)+' '+upper(name)+' '+upper(Father_Name) as 'Name',Roman_Keyword+'/'+upper(a.Division)  'Std',b.batchcode 'Batch',
Source,Destination,Busfee,startmonth,endmonth from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c
where a.class_name=b.class_name and applicant_type=student_code and a.division=b.division and a.batch_code=b.BatchCode and a.acadmic_year={0}
", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            else
                sqladmisson = string.Format(@"select distinct convert(varchar,applicant_type) 'Code',a.roll_number,a.ID,a.gr_number,
isnull(convert(varchar,a.registrationdate,103),'') registrationdate,
upper(surname) 'surname',upper(name) 'name',upper(Father_Name) 'Father_Name',a.class_name 'STD',upper(a.Division) as 'DIV',
a.Division Div ,b.batchcode 'Batch',a.Source,isnull(d.ID,0)ID,d.Destination,Busfee,startmonth,endmonth  
from tblStudentRegisterforBus a,tblclassmaster b ,tblstudentmaster c,tblbusmaster d
where a.class_name=b.class_name and applicant_type=student_code and a.division=b.division and a.acadmic_year={0} and a.ID='{1}'  and a.Destination=d.Destination
", Convert.ToInt32(HttpContext.Current.Session["Year"]), code);

            DataTable dtadmission = operation.GetTable4Command(sqladmisson);

            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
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
                        bussiness.Source = Convert.ToString(row["source"]);
                        bussiness.GRNumber = Convert.ToString(row["gr_number"]);
                        ilist.Add(bussiness);
                    }
                }
                else
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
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
                        bussiness.Destination = Convert.ToString(row["Destination"]);
                        bussiness.Source = Convert.ToString(row["source"]);
                        bussiness.Date = Convert.ToString(row["registrationdate"]);
                        bussiness.Noofmonth = Convert.ToInt32(row["startmonth"] == DBNull.Value ? 1 : row["startmonth"]);
                        bussiness.TotalNoofMonth = Convert.ToInt32(row["endmonth"] == DBNull.Value ? 12 : row["endmonth"]);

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
    public static void ViewFile()
    {
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dtmain = (DataTable)HttpContext.Current.Session["dt"];
            operation.createhtml_BusEntry(dtmain, "StudentRegisterforbusEntry", "Student Register For Bus", 0);

        }
        catch (Exception)
        {
            throw;
        }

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

}
