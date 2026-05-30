using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Globalization;
public partial class HR_Increament : System.Web.UI.Page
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
    public static IList<string> getname(string ProfessorName)
    {
        OperationClass op = new OperationClass();
        List<string> iList = new List<string>();
        try
        {
            string getnameinfo = string.Format(@"select t.Teacher_Code,t.Teacher_Name,t.approvedby,Convert(varchar,c.date,103)Joining_Date,a.Amount,s.Basic,s.Hra,s.Convey,s.book,s.Cca,s.ChildEducation,s.Medical,s.Telephone,s.Bus,s.others from tblAppointmentLetter a,tblteachermaster t ,tblstaffsalary s ,tblConfirmation c where Teacher_Name like '{0}%' 
and Acadamic_Year={1} and a.Professor_Name=t.Teacher_Name and s.name=c.Name and c.ConfirmationID=s.SalaryID"
                    , ProfessorName, HttpContext.Current.Session["year"]);


            DataTable dt = op.GetTable4Command(getnameinfo);
            if (dt.Rows.Count >= 1)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    iList.Add(Convert.ToString(row["Teacher_Name"]) + "|" + Convert.ToString(row["approvedby"]) + "|" + Convert.ToString(row["Joining_Date"]) + "|" + Convert.ToString(row["Amount"]) + "|" + Convert.ToString(row["Basic"]) + "|" + Convert.ToString(row["Hra"]) + "|" + Convert.ToString(row["Convey"]) + "|" + Convert.ToString(row["book"]) + "|" + Convert.ToString(row["Cca"]) + "|" + Convert.ToString(row["ChildEducation"]) + "|" + Convert.ToString(row["Medical"]) + "|" + Convert.ToString(row["Telephone"]) + "|" + Convert.ToString(row["Bus"]) + "|" + Convert.ToString(row["others"]));
                }
            }
        }
        catch (Exception e)
        {
        }
        return iList;



    }

    [WebMethod]
    public static string CreateFile(List<string> ilist)
    {

        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();
        string insertstatement = "", result = "";



        try
        {
            if (ilist[0] != "null" && ilist[0] != "" && ilist[0] != "dd/MM/yyyy")
            {
                DateTime date = DateTime.ParseExact(ilist[0], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[0] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[0] = null;
            }


            if (ilist[2] != "null" && ilist[2] != "" && ilist[2] != "dd/MM/yyyy")
            {
                DateTime date = DateTime.ParseExact(ilist[2], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[2] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[2] = null;
            }





            if (ilist[18] == "1")
            {

                insertstatement = string.Format(@"if not exists(select * from tblincreament where name='{1}')
begin
insert into tblincreament(Date,name,JoiningDate,ApprovedBy,Basic,HRA,Convey,Book,CCA,ChildEdu,Medium,Number,Bus,other,NewGross,Increament,LeaveApproved,created_on)
                            values('{0}','{1}','{2}','{3}',{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},getdate())select 100
end else begin select -2 end", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13],
                             ilist[14], ilist[15], ilist[16], ilist[17], HttpContext.Current.Session["year"]);

                result = op.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                insertstatement = string.Format(@"select * from tblincreament where name='{1}' 
                begin
                update tblincreament set date='{0}',name='{1}',JoiningDate='{2}',ApprovedBy='{3}',Basic={5},HRA={6},Convey={7},Book={8},CCA={9},ChildEdu={10},Medium={11},
                Number={12},Bus={13},other={14},NewGross={15},Increament={16},LeaveApproved={17} where increamentid={18}  select 1 end
                ", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15], ilist[16], ilist[17], ilist[19], HttpContext.Current.Session["year"]
                 );

            }


            insertstatement = string.Format(@"select * from tblstaffsalary where name='{1}' 
                begin
                update tblstaffsalary set Basic={5},HRA={6},Convey={7},Book={8},CCA={9},ChildEducation={10},medical={11},
                Telephone={12},Bus={13},others={14},total={15} where name='{1}'  select 120 end
                ", ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15], ilist[16], ilist[17], ilist[19], HttpContext.Current.Session["year"]);

             result = op.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception e)
        {
        }


        return result;
    }

    [WebMethod]
    public static IList<BusinessEntities> GetExistingDetailss(string code)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string sql;
            if (code == "0")
            {
                sql = string.Format(@"select distinct increamentID,Date,number,name,Convert(varchar,joiningDate,103)JoiningDate,Approvedby,newGross,basic,hra,cca,childedu,Convey,Book,Medium,Number,Bus,other,Increament,LeaveApproved  from tblincreament", HttpContext.Current.Session["year"]);
            }
            else
            {
                sql = string.Format(@"select distinct increamentID,Date,name,number,Convert(varchar,joiningDate,103)JoiningDate,Approvedby,newGross,basic,hra,cca,childedu,Convey,Book,Medium,Number,Bus,other,Increament,LeaveApproved from tblincreament where increamentID={1}", HttpContext.Current.Session["year"], code);
            }

            DataTable dt = operation.GetTable4Command(sql);
            if (dt.Rows.Count >= 1)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.ID = Convert.ToInt32(row["increamentID"]);
                    business.Name = Convert.ToString(row["name"]);
                    business.Date = Convert.ToString(row["JoiningDate"]);
                    business.Applicant = Convert.ToString(row["Approvedby"]);
                //   business.audiovisualfee = Convert.ToDecimal(row["grosssalary"]);
                    business.balanceamount = Convert.ToDecimal(row["newGross"]);
                    business.Aug = Convert.ToInt32(row["basic"]);
                    business.April = Convert.ToInt32(row["hra"]);
                    business.BookSet = Convert.ToInt32(row["cca"]);
                    business.BookSet = Convert.ToInt32(row["cca"]);
                    business.BookSetNo = Convert.ToInt32(row["childedu"]);
                    business.Busmonth = Convert.ToInt32(row["Convey"]);
                    business.ChildCount = Convert.ToInt32(row["Book"]);
                    business.Class = Convert.ToInt32(row["Medium"]);
                    business.Colnum = Convert.ToInt32(row["Bus"]);
                    business.Oct = Convert.ToInt32(row["other"]);
                    business.Feb = Convert.ToInt32(row["Increament"]);
                    business.March = Convert.ToInt32(row["LeaveApproved"]);
                    business.balanceamount = Convert.ToDecimal(row["newGross"]);
                    business.num = Convert.ToInt32(row["number"]);

                    ilist.Add(business);
                }
            }
        }
        catch (Exception e)
        {
        }
        return ilist;
    }
}