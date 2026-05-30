using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Windows.Forms;

public partial class Entry_HouseEntry : System.Web.UI.Page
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
    }

    [WebMethod]
    public static List<BusinessEntities> GethouseName(string HouseName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string condition = "";
            if (HouseName != "" && HouseName != "0" && HouseName.ToUpper() != "SELECT")
            {
                condition = "where and Housename='" + HouseName + "'";
            }
            string kinghouse = string.Format(@"select distinct Housename,House_Id from tblhousemaster  {0}",  condition);
            DataTable sk = opration.GetTable4Command(kinghouse);

            if (sk.Rows.Count > 0)
            {
                foreach (DataRow rows in sk.Rows)
                {
                    BusinessEntities sgk = new BusinessEntities();
                    sgk.HCW = Convert.ToString(rows["Housename"]).ToUpper();
                    sgk.ID = Convert.ToInt32(rows["House_Id"]);
                    ilist.Add(sgk);
                }
            }

        }
        catch
        { 
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetStudentDetails(string BatchCode, string ClassID, string Division, int IsUpdate)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataView dvstudentwise = new DataView();
        DataTable dtadmin = new DataTable();
        string moti = "";
        string condition = "";
        try
        {
            if (Convert.ToInt32(IsUpdate) == 1)

                moti = string.Format(@"select distinct Applicant_type ,UPPER(Surname+' '+name+' '+Father_Name) Name,a.roll_number,

a.Class_name,Roman_Keyword+' / '+a.division 'Std',GR_Number,a.Batch_Code,Form_Number/*, studentFeeGroup */
from tbladmissionfeemaster a,tblclassmaster c
where a.Acadmic_Year={1} and  a.Acadmic_Year=c.Acadmic_year and a.Division='{3}'  and
a.Class_name=c.Class_Name and a.Class_name='{0}' and Applicant_type!='NEW' and ISNULL(IsCancelled,0)=0 and a.Batch_Code='{2}'
order by a.roll_number",
ClassID, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, Division);

            DataTable dt = opration.GetTable4Command(moti);

            
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities babu = new BusinessEntities();

                        babu.StudentCode = Convert.ToString(row["Applicant_type"]);
                        babu.Name = Convert.ToString(row["Name"]);
                        babu.RollNumber = Convert.ToInt32(row["roll_number"]);
                        babu.strClass = Convert.ToString(row["Std"]);
                        babu.GRNumber = Convert.ToString(row["GR_Number"]);
                        babu.FormNumber = Convert.ToString(row["Form_Number"]);
                        ilist.Add(babu);
                    }
                }
            }

        catch (Exception sale)
        {
            MessageBox.Show(sale.Message);
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertStudentTransferDetails(string Code, string Form, string ClassID, string Divisions, string HouseName, string HouseID)
    {
        string HouseAdd = "";
        OperationClass opera = new OperationClass();
        try
        {
            string data1 = Code.Replace(" ", ",");
            //            string[] splits = data1.Split(',');
            //            foreach (string dw in splits)
            //            {                
            //                HouseAdd = opera.ExecuteScalar4Command(string.Format(@"update tbladmissionfeemaster set 
            //House_Id='{4}' where class_name='{2}' and Acadmic_Year={0} and Applicant_type='{1}' select 100",
            //Convert.ToInt32(HttpContext.Current.Session["Year"]), dw, ClassID, Divisions, HouseID));

            //            }
            opera.ExecuteScalar4Command(string.Format(@"if not exists (select * from sys.objects where object_id = object_id(N'dbo.splitstring') and type in (N'FN', N'IF', N'TF'))
begin
    exec('create function dbo.splitstring( @string nvarchar(max),@delimiter char(1))
    returns @output table (value nvarchar(100))
    as
    begin
        declare @start int, @end int
        set @start = 1
        set @end = charindex(@delimiter, @string)
        while @start <= len(@string)
        begin
            if @end = 0 
                set @end = len(@string) + 1
            insert into @output(value)
            values(substring(@string, @start, @end - @start))
            set @start = @end + 1
            set @end = charindex(@delimiter, @string, @start)
        end
        return
    end
    ')
end
if col_length('tbladmissionfeemaster', 'House_Id') is null
    begin
        exec('alter table tbladmissionfeemaster add House_Id int')
    end
"));
            HouseAdd = opera.ExecuteScalar4Command(string.Format(@"update a set a.House_Id = '{3}'
from tbladmissionfeemaster a
inner join dbo.SplitString('{4}', ',') s on a.Applicant_type collate database_default= s.value
where a.class_name = '{1}' and a.Acadmic_Year ='{0}' select 100",
       Convert.ToInt32(HttpContext.Current.Session["Year"]), ClassID, Divisions, HouseID, data1));
        }
        catch (Exception sale)
        {
            MessageBox.Show(sale.Message);
        }
        return HouseAdd;
    }


    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {    
            string chal_be = string.Format(@"select distinct batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(chal_be);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities moti123 = new BusinessEntities();

                    moti123.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    moti123.Class = Convert.ToInt32(rows["class_id"]);
                    moti123.Division = Convert.ToString(rows["division"]).ToUpper();
                    moti123.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(moti123);
                }
            }
        }
        catch (Exception sale)
        {
            MessageBox.Show(sale.Message);
        }
        return ilist;
    }


}