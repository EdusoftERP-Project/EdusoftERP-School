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
using System.Web.Services;

public partial class Entry_frmgrassignment : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}
        //if (Session["Acadmicyear"] == null)
        //{
        //    Response.Redirect("~/Master/CompanyMaster.aspx", false);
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
    public static List<BusinessEntities> Getdataforgrnumber(string BatchCode, string ClassID, string Division, Int32 Isupdate)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "";
            if (BatchCode != "" && BatchCode != "0" && BatchCode.ToUpper() != "YYY")
                condition += " and convert(varchar,a.batch_code) in (select distinct batchCode from tblbatchmaster where lower(batchCode)=lower('" + BatchCode + "') and acadmic_year=" + Convert.ToInt32(HttpContext.Current.Session["Year"]) + ")";
            if (ClassID != "" && ClassID != "0")
                condition += " and lower(c.class_Name) ='" + ClassID.Trim().ToLower()  + "'";
            if (Division.Trim() != "" && Division != "0" && Division.ToLower() != "null" && Division != null && Division.ToLower() != "select")
                condition += " and lower(c.division)='" + Division.Trim().ToLower() + "'";
            if (Isupdate == 1)
            {
                condition += "and (isnull(GR_Number,'0')='0' or GR_Number is null or GR_Number='')";
            }
            else { condition += "and (isnull(GR_Number,'0')!='0' and GR_Number  is not  null and GR_Number !='')"; }

            string sql = string.Format(@"select distinct isnull(Roll_Number,0) RN,Receipt_No 'Receipt No',acadmicyear 'Year',upper(Applicant_type) as ID,Surname +' '+Name+' '+ Father_Name as 'Name',
upper(a.Batch_Code) BatchCode,upper(GR_Number) GR,convert(varchar,a.Admission_Date,103) Date,Roman_Keyword 'STD',a.class_Name,
a.Division,a.batch_code from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,tblcompanymaster d 
where a.acadmic_year=d.CompanyCode and ltrim(rtrim(a.class_name))=ltrim(rtrim(c.class_name)) and ltrim(rtrim(a.class_name))=ltrim(rtrim(b.batch_for)) and
a.division=c.division and convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.acadmic_year={0}  and 
isnull(iscancelled,0)!=1 {1} and c.acadmic_year={0} order by RN asc", Convert.ToInt32(HttpContext.Current.Session["Year"]), condition, ClassID, Isupdate == 2 ? " and isnull(a.gr_Number,'0')!='0'" : " and (GR_Number is null or GR_Number ='' or GR_Number='0')");

            DataTable dtadmission = operation.GetTable4Command(sql);
            if (dtadmission.Rows.Count > 0)
            {
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["batch_id"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["Receipt No"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RN"]);
                    bussiness.StudentCode = Convert.ToString(row["ID"]).ToUpper();
                    bussiness.Name = Convert.ToString(row["Name"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.GRNumber = Convert.ToString(row["GR"]);
                    bussiness.strClass = Convert.ToString(row["class_Name"]);
                    bussiness.Date = Convert.ToString(row["date"]);
                    bussiness.strClass = Convert.ToString(row["STD"]);
                    bussiness.Division = Convert.ToString(row["Division"]);
                    ilist.Add(bussiness);
                }
            }

        }
        catch (Exception er)
        {
            throw;
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertupdateMarkDetails(List<string> ilist)
     {
        string strResult = ""; string sql_chk_stdcode = ""; string sqlDuplicate_Gr = "";
        string strResult1 = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        string sql_gr = "";
        try
        {
            
            string insertstatement = "";

            if (ilist[1].ToString().ToUpper().Trim() == "NEW")// checks student code=NEW
            {
                sql_chk_stdcode = string.Format(@"if exists(select * from tbladmissionfeemaster where applicant_type='{0}' 
and acadmic_year={1}) begin select 101 end else begin select 0 end", ilist[1], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                strResult1 = operationclass.ExecuteScalar4Command(sql_chk_stdcode);
            }
            if (ilist[4] == "1")
            {
                if (ilist[3].ToString().ToUpper().Trim() != "")//checks duplicate GR
                {
                    //if (ilist[0].ToString().ToUpper().Trim() == "PRE PRIMARY" || ilist[0].ToString().ToUpper().Trim() == "PREPRIMARY" || ilist[0].ToString().ToUpper().Trim() == "PRE-PRIMARY")
                    //{
                        sqlDuplicate_Gr = string.Format(@"if exists(select * from tbladmissionfeemaster where gr_number='{0}'
 and Batch_Code='{2}' and acadmic_year={1} ) begin select 10 end else begin select 0 end", ilist[3], System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0]);
                    //}
//                    if (ilist[0].ToString().ToUpper().Trim() == "PRIMARY")
//                    {
//                        sqlDuplicate_Gr = string.Format(@"if exists(select * from tbladmissionfeemaster where gr_number='{0}'
//and acadmic_year={1} and Batch_Code='{2}' ) begin select 10 end else begin select 0 end", ilist[3], System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0]);
//                    }
                    strResult = operationclass.ExecuteScalar4Command(sqlDuplicate_Gr);
                }
            }
            else
            {
                strResult = "0";
            }

            if (ilist[4] == "1")
            {          
                if (strResult1 != "101" && strResult != "10")
                {

                    insertstatement = string.Format(@"if not exists(select * from tbladmissionfeemaster where batch_code='{0}' and lower(gr_number)=lower('{3}') and acadmic_year={5})
begin 
update tbladmissionfeemaster set gr_number='{3}',Modified_On=getdate(),Modified_By={4} where applicant_type='{1}' and acadmic_year={5}  select {2}
end else begin select -3 end", ilist[0], ilist[1], ilist[2],
                                  ilist[3], Convert.ToInt32(HttpContext.Current.Session["UserID"]),
                                  Convert.ToInt32(HttpContext.Current.Session["Year"]));


                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    sql_gr = string.Format(@"update tblstudentmaster set Gr_Number='{0}' where student_code='{1}'",
                      ilist[3], ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    }
                    else
                    {
                        return "102";
                    }
           
                
            }
            else
            {
                if (ilist[3] != "0" && ilist[3] != "00")
                {
                    if (strResult != "10")
                    {
                        #region
                        //                        insertstatement = string.Format(@"
                        // update tbladmissionfeemaster set Gr_Number='{3}' ,Modified_on=getdate(),
                        //Modified_by={4} where receipt_no={5} and Acadmic_year={2} and applicant_type='{1}'  and isnull(iscancelled,0)=0
                        //select 103 
                        //", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3],
                        //Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[2]);
                        #endregion
                        insertstatement = string.Format(@"
 update tbladmissionfeemaster set Gr_Number='{3}' ,Modified_on=getdate(),
Modified_by={4} where Acadmic_year={2} and applicant_type='{1}'  and isnull(iscancelled,0)=0
select 103 
", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[3],
Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[2]);
                        strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        if (strResult == "103")
                        {
                            sql_gr = string.Format(@"update tblstudentmaster set Gr_Number='{0}' where student_code='{1}'",
                           ilist[3], ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]));
                        }
                    }
                    else
                    {
                        return "10";
                    }
                }
            }
            operationclass.ExecuteScalar4Command(sql_gr);
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            // string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select  BatchCode, batchId from tblbatchcodemaster where acadmic_year={0}
order by  case
when BatchCode= 'PRE-PRIMARY' THEN 1
WHEN BatchCode= 'PRIMARY' THEN 2
WHEN BatchCode= 'SECONDARY' THEN 3
WHEN BatchCode= 'JR.COLLEGE' THEN 4
END ",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();

                business.BatchCode = Convert.ToString(dtstandard.Rows[i]["batchcode"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }


}
