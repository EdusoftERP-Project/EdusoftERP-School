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
using System.IO;

public partial class Master_workingdaymaster : System.Web.UI.Page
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
            return;
        }
        if (!string.IsNullOrEmpty(myCookie.Values["UName"]))
        {
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();

            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;

            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
        }
    }

    [WebMethod]
    public static List<BusinessEntities> fngetmonthcountdata()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"SELECT EXAM_ID,EXAM_NAME,ISNULL (month_count,'0') as month_count, 
isnull(months,'0-0')months 
FROM (select A.*,B.month_count,months from (
SELECT * FROM TBL_EXAM_MASTER  xx
) as A
left join  

(
 SELECT month_count,sem,months  FROM  tbl_exam_selection_month WHERE acadmic_year={0}
 )
 as B
 on a.EXAM_ID=b.sem
 ) AS FINL  ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                string str = "";
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.ID = Convert.ToInt32(dr["EXAM_ID"]);
                bussiness.Exam = Convert.ToString(dr["EXAM_NAME"]);
                bussiness.Name = Convert.ToString(dr["month_count"]);
                string[] months = dr["months"].ToString().Split('-');
                //str = "<input  value='" + months[0] + "'   style='flex: 1; width: 25px;background-color: #abffd0;' ><b> TO </b><input  value='" + months[1] + "'   style='flex: 1; width: 25px;    background-color: #abffd0;' >";
                str = "<input  value='" + months[0] + "'  id='stmonth_" + Convert.ToInt32(dr["EXAM_ID"]) + "' style='flex: 1; width: 25px;text-align: center;' oninput ='validateInput(this);'><b> TO </b><input readonly value='" + months[1] + "' id='endmonth_" + Convert.ToInt32(dr["EXAM_ID"]) + "' style='flex: 1; width: 25px;text-align: center;' >";
                bussiness.Month_String = str;
                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> update_test_header(string id, string name, string discription, string std)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussiness = new BusinessEntities();

        string[] split = id.Split('_');
        if (split[1] == "3")
        {
            string insertstatement = string.Format(@"IF EXISTS ( SELECT * FROM tbl_test_type WHERE acadmic_year='{2}' AND class_id='{5}' AND id='{0}'AND semester='{4}')
begin 
update tbl_test_type set test_name ='{1}',test_description='{3}'  where  acadmic_year='{2}' AND class_id='{5}' AND id='{0}'
end
else
begin 
insert into tbl_test_type (id,	test_name,	semester,	acadmic_year,	test_description,	class_id) values ({0},'{1}','{4}','{2}','{3}','{5}')
--insert into tbl_test_type (id,	test_name,	semester,	acadmic_year,	test_description,	class_id) values ({0},'{1}','4','{2}','{3}','{5}')
end",
            split[0], name, Convert.ToInt32(HttpContext.Current.Session["Year"]), discription, split[1], std);
            string strResult = opration.ExecuteScalar4Command(insertstatement);
        }
        if (split[1] == "1")
        {
            string insertstatement = string.Format(@"IF EXISTS ( SELECT * FROM tbl_test_type WHERE acadmic_year='{2}' AND class_id='{5}' AND id='{0}'AND semester='{4}')
begin 
update tbl_test_type set test_name ='{1}',test_description='{3}'  where  acadmic_year='{2}' AND class_id='{5}' AND id='{0}'
end
else
begin 
insert into tbl_test_type (id,	test_name,	semester,	acadmic_year,	test_description,	class_id) values ({0},'{1}','{4}','{2}','{3}','{5}')
--insert into tbl_test_type (id,	test_name,	semester,	acadmic_year,	test_description,	class_id) values ({0},'{1}','2','{2}','{3}','{5}')
end",
            split[0], name, Convert.ToInt32(HttpContext.Current.Session["Year"]), discription, split[1], std);
            string strResult = opration.ExecuteScalar4Command(insertstatement);
        }

        //






        ilist.Add(bussiness);
        return ilist;
    }




    [WebMethod]
    public static List<BusinessEntities> fntrnasfertestheader(string stdtestheader, string stdtestnonheader)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussiness = new BusinessEntities();
        string strResult = "";


        string insertstatement = string.Format(@"
IF EXISTS (SELECT * FROM tbl_test_type WHERE  acadmic_year={0}  AND class_id='{2}')
begin 
SELECT 'ALREADY EXIST'
end
else
begin 
insert into tbl_test_type (
id,	test_name,	semester,	acadmic_year,	test_description,	class_id)
 
(SELECT id,	test_name,	semester,	acadmic_year,	test_description,	'{2}' FROM tbl_test_type WHERE acadmic_year={0} AND class_id='{1}')
SELECT 'DATA INSERTED'
END


",
Convert.ToInt32(HttpContext.Current.Session["Year"]), stdtestheader, stdtestnonheader);
        strResult = opration.ExecuteScalar4Command(insertstatement);





        bussiness.Name = strResult;


        ilist.Add(bussiness);
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetBatchcodemaster_forworkingday()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        List<BusinessEntities> sectionBatchList = OperationClass.CheckSectionBatchmaster(Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));
        List<string> batchCodes = sectionBatchList.Select(x => x.BatchCode).Where(code1 => !string.IsNullOrWhiteSpace(code1)).ToList();
        string BatchCodeList = "'" + string.Join("','", batchCodes) + "'";
        try
        {
            //  string sql = string.Format("select distinct batchcode from tblbatchcodemaster where acadmic_year={0} order by batchcode asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            // string sql = string.Format("select distinct batchcode,BatchId from tblbatchcodemaster where acadmic_year={0} order by BatchId asc", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select  BatchCode, batchId from tblbatchcodemaster where acadmic_year={0}
and isnull(isactive,0)=1 and BatchCode in ({1}) 
order by seqence_no  ",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCodeList);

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
    [WebMethod]
    public static List<BusinessEntities> fngetexammaster()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {






            string abc = string.Format(@" SELECT *FROM TBL_EXAM_MASTER", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.ID = Convert.ToInt32(dr["EXAM_ID"]);
                bussiness.Exam = Convert.ToString(dr["EXAM_NAME"]).ToUpper();
                bussiness.Name = Convert.ToString(dr["ID"]);
                if (Convert.ToInt32(dr["EXAM_ID"]) == 3)
                    bussiness.StuSchool = "UNIT TEST I";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 4)
                    bussiness.StuSchool = "UNIT TEST II";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 1)
                    bussiness.StuSchool = "SEMESTER I";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 2)
                    bussiness.StuSchool = "SEMESTER II";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 5)
                    bussiness.StuSchool = "UNIT - FIRST PRIMLNARY";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 6)
                    bussiness.StuSchool = "FIRST PRIMLNARY";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 7)
                    bussiness.StuSchool = "UNIT - SECOND PRIMLNARY";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 8)
                    bussiness.StuSchool = "SECOND PRIMLNARY";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 9)
                    bussiness.StuSchool = "UNIT - THIRD PRIMLNARY";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 10)
                    bussiness.StuSchool = "THIRD PRIMLNARY";
                if (Convert.ToInt32(dr["EXAM_ID"]) == 11)
                    bussiness.StuSchool = "ANNUAL REPORT";

                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> fngetmonth_master()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select * from  GetMonth order by MonthID ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.ID = Convert.ToInt32(dr["month_no"]);
                bussiness.Month = Convert.ToInt32(dr["MonthID"]);
                bussiness.Name = Convert.ToString(dr["MonthName"]).ToUpper();
                //bussiness.Name1 = Convert.ToString(dr["SECOND_HEADER_NAME"]).ToUpper();
                //bussiness.subject1 = Convert.ToString(dr["THIRD_HEADER_NAME"]).ToUpper();

                ///bussiness.BatchCode = Convert.ToString(dr["BatchCode"]);


                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> fnget_standard()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select distinct tblcoursemaster.class_name,tblbatchmaster.seqence_no   from tblcoursemaster , tblbatchmaster where tblcoursemaster.acadmic_year={0}
and  tblcoursemaster.acadmic_year=tblbatchmaster.acadmic_year and  tblcoursemaster.class_name=tblbatchmaster.Batch_for
order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.Name = Convert.ToString(dr["class_name"]).ToUpper();



                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> fnget_standard_examheader()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select seqence_no,Batch_for from tblbatchmaster where acadmic_year={0} order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.Name = Convert.ToString(dr["Batch_for"]).ToUpper();



                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> fnget_standard_for_testheader()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select seqence_no,Batch_for from tblbatchmaster where acadmic_year={0} and Batch_for in (
select class_id from tbl_test_type where  acadmic_year={0}) order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.Name = Convert.ToString(dr["Batch_for"]).ToUpper();



                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fnget_standard_for_nontestheader()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select seqence_no,Batch_for from tblbatchmaster where acadmic_year={0} and Batch_for not in (
select class_id from tbl_test_type where  acadmic_year={0}) order by seqence_no", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.Name = Convert.ToString(dr["Batch_for"]).ToUpper();



                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fnget_subject(string Std)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();

        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select distinct Title, subjectCode,isnull(group_id,0)group_id,isnull(upper(group_Name),'GROUP')group_Name
  from tblcoursemaster where acadmic_year={0} and class_name='{1}' 
  order by subjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), Std);
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                string group_count = "";
                bussiness.ID = Convert.ToInt32(dr["group_id"]);
                bussiness.subject1 = Convert.ToString(dr["Title"]).ToUpper();
                bussiness.GRNumber = Convert.ToString(dr["subjectCode"]).ToUpper();
                bussiness.Name = Convert.ToString(dr["group_Name"]).ToUpper();
                if (Convert.ToInt32(dr["group_id"]) == 0)
                {

                    group_count = "0";
                }
                else
                {
                    group_count = string.Format(@"select  count (distinct subjectCode )  from tblcoursemaster where acadmic_year={0} and class_name='{1}' and group_id={2}", Convert.ToInt32(HttpContext.Current.Session["Year"]), Std, Convert.ToInt32(dr["group_id"]));
                    group_count = opration.ExecuteScalar4Command(group_count);
                }

                bussiness.Monday = group_count;

                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> fngetsignature_header()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select A.*,ISNULL (B.FIRST_HEADER_NAME,'')FIRST_HEADER_NAME,
 ISNULL (B.SECOND_HEADER_NAME,'')SECOND_HEADER_NAME,
 ISNULL (B.THIRD_HEADER_NAME,'')THIRD_HEADER_NAME from (
select BatchId,BatchCode,seqence_no from tblbatchcodeMaster WHERE Acadmic_year={0}  and isnull(isactive,0)=1
) as A
left join  

(
 SELECT *
  FROM  DISPLAY_signature_header_NAME WHERE acadmic_year={0}
 )
 as B
 on a.BatchId=b.BatchId
order by seqence_no ", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.ID = Convert.ToInt32(dr["BatchId"]);
                bussiness.Name = Convert.ToString(dr["FIRST_HEADER_NAME"]).ToUpper();
                bussiness.Name1 = Convert.ToString(dr["SECOND_HEADER_NAME"]).ToUpper();
                bussiness.subject1 = Convert.ToString(dr["THIRD_HEADER_NAME"]).ToUpper();

                bussiness.BatchCode = Convert.ToString(dr["BatchCode"]);


                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> update_logo_header(string logo, string header, string addressed, string barcode, string watermark, string layout)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {

            BusinessEntities bussiness = new BusinessEntities();
            string sql = string.Format(@"update   TBLLOGO_HEADER set ISLOGO ='{0}', ISHEADER ='{1}',ISADRESS='{2}',ISBARCODE='{3}',WATERMARK='{4}',LAYOUT='{5}'    ",
                    logo, header, addressed, barcode, watermark, layout);
            string strResult = opration.ExecuteScalar4Command(sql);
            bussiness.Remark1 = strResult;
            ilist.Add(bussiness);
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> insert_stdardseq(string ID, string sqno)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {

            BusinessEntities bussiness = new BusinessEntities();
            string sql = string.Format(@" update tblbatchmaster set seqence_no={2} where Batch_ID='{1}'  and acadmic_year={0} select 100", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID, sqno);
            string strResult = opration.ExecuteScalar4Command(sql);
            bussiness.Remark1 = strResult;
            ilist.Add(bussiness);
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> fnget_logo_header()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {

            BusinessEntities bussiness = new BusinessEntities();

            string LOGO = opration.ExecuteScalar4Command(" SELECT ISLOGO FROM   TBLLOGO_HEADER");
            string header = opration.ExecuteScalar4Command(" SELECT ISHEADER FROM   TBLLOGO_HEADER");
            string name = opration.ExecuteScalar4Command(" SELECT ISADRESS FROM   TBLLOGO_HEADER");
            string BARCODE = opration.ExecuteScalar4Command(" SELECT ISBARCODE FROM   TBLLOGO_HEADER");
            string WATERMARK = opration.ExecuteScalar4Command(" SELECT WATERMARK FROM   TBLLOGO_HEADER");
            string LAYOUT = opration.ExecuteScalar4Command(" SELECT LAYOUT FROM   TBLLOGO_HEADER");
            // bussiness.isbounced = Convert.ToInt32(LOGO);
            bussiness.School = LOGO;
            bussiness.Stream = header;
            bussiness.Name = name;
            bussiness.Monday = BARCODE;
            bussiness.Wednesday = WATERMARK;
            bussiness.THE = LAYOUT;
            ilist.Add(bussiness);
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fngetexamnamedata()
    {
        OperationClass opration = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
       

        try
        {
            string abc = string.Format(@"
SELECT EXAM_ID,EXAM_NAME,ISNULL (DISPLAYNAME,'') as DISPLAYNAME FROM (select A.*,B.DISPLAYNAME from (
SELECT * FROM TBL_EXAM_MASTER  xx
) as A
left join  

(
 SELECT EXAM_ID,ISNULL (EXAM_NAME,'') as DISPLAYNAME FROM  DISPLAY_EXAM_NAME WHERE acadmic_year={0}
 )
 as B
 on a.EXAM_ID=b.EXAM_ID
 ) AS FINL ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);

            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.ID = Convert.ToInt32(dr["EXAM_ID"]);
                bussiness.Exam = Convert.ToString(dr["EXAM_NAME"]);
                bussiness.Name = Convert.ToString(dr["DISPLAYNAME"]);





                ilist.Add(bussiness);

            }




        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fngestandardseqnce()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"SELECT Batch_for,isnull (seqence_no,'0')seqence_no,Batch_ID  FROM tblbatchmaster  where acadmic_year={0} order by seqence_no ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.Jun = Convert.ToInt32(dr["seqence_no"]);

                bussiness.strClass = Convert.ToString(dr["Batch_for"]);
                bussiness.ID = Convert.ToInt32(dr["Batch_ID"]);
                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingAttendanceDetails(string BatchCode, string Std)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        try
        {
            string abc = string.Format(@"select a.*,isnull (b.workingdaycount,0)workingdaycount from (
select xx.[Month],xx.MonthID,yy.Batch_for  from [GetMonth] xx, tblbatchmaster yy where yy.acadmic_year={0}
and Batch_for='{1}'

) as A
left join  

(
 select isnull (workingdaycount,0)workingdaycount,class_id,acadmic_year,month_id from tbl_working_day_examination  where acadmic_year={0}
 )
 as B
 on a.MonthID=b.month_id 
 and A.Batch_for='{1}'
 and b.class_id='{1}'
 order by a.MonthID ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Std);
            DataTable dt = opration.GetTable4Command(abc);
            foreach (DataRow dr in dt.Rows)
            {
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.Month_String = Convert.ToString(dr["Month"]);
                bussiness.Jun = Convert.ToInt32(dr["MonthID"]);
                bussiness.Day = Convert.ToInt32(dr["workingdaycount"]);
                bussiness.strClass = Convert.ToString(dr["Batch_for"]);
                ilist.Add(bussiness);




            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fninsert_exammaster(string exam, string id)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string ischeck = "";
        try
        {
            string selectStatement = string.Format(@"If Exists(Select * from TBL_EXAM_MASTER  where EXAM_NAME ='{0}')
begin Select 1  end else begin select 0 end", exam);

            ischeck = opration.ExecuteScalar4Command(selectStatement);
            if (ischeck == "0")
            {
                string insertstatement = string.Format(@"insert into TBL_EXAM_MASTER values('{0}','{1}')",
                       id, exam);
                string strResult = opration.ExecuteScalar4Command(insertstatement);

            }
            else
            {
                string insertstatement = string.Format(@"update   TBL_EXAM_MASTER set EXAM_NAME ='{1}' where EXAM_ID={0} ",
                     id, exam);
                string strResult = opration.ExecuteScalar4Command(insertstatement);
            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }



    [WebMethod]
    public static string insertgradesubject(string std, string subject_code_grade, string subject_code_display)
    {

        OperationClass opration = new OperationClass();
        string maxgroupno = "0";
        string update = "";
        string strResult = "";

        if (!string.IsNullOrEmpty(subject_code_grade))
        {
            update = string.Format(@"update tblcoursemaster set only_For_grade=0 where acadmic_year={0}  and class_name='{1}' ",
                         Convert.ToInt32(HttpContext.Current.Session["Year"]), std, subject_code_grade);
            strResult = opration.ExecuteScalar4Command(update);
            update = string.Format(@"update tblcoursemaster set only_For_grade=1 where acadmic_year={0}  and class_name='{1}' and subjectcode in ({2}) ",
                        Convert.ToInt32(HttpContext.Current.Session["Year"]), std, subject_code_grade);
            strResult = opration.ExecuteScalar4Command(update);
        }
        else
        {
            update = string.Format(@"update tblcoursemaster set only_For_grade=0 where acadmic_year={0}  and class_name='{1}' ",
                           Convert.ToInt32(HttpContext.Current.Session["Year"]), std, subject_code_grade);
            strResult = opration.ExecuteScalar4Command(update);

        }




        /////////////////////////////display/////////////////////////////

        if (!string.IsNullOrEmpty(subject_code_display))
        {
            update = string.Format(@"update tblcoursemaster set for_only_display=0 where acadmic_year={0}  and class_name='{1}' ",
                   Convert.ToInt32(HttpContext.Current.Session["Year"]), std, subject_code_display);
            strResult = opration.ExecuteScalar4Command(update);

            update = string.Format(@"update tblcoursemaster set for_only_display=1 where acadmic_year={0}  and class_name='{1}' and subjectcode in ({2}) ",
                        Convert.ToInt32(HttpContext.Current.Session["Year"]), std, subject_code_display);
            strResult = opration.ExecuteScalar4Command(update);
        }
        else
        {
            update = string.Format(@"update tblcoursemaster set for_only_display=0 where acadmic_year={0}  and class_name='{1}' ",
                 Convert.ToInt32(HttpContext.Current.Session["Year"]), std, subject_code_display);
            strResult = opration.ExecuteScalar4Command(update);

        }








        return "100";
    }
    [WebMethod]
    public static string insertgroupsubject(string std, string subject_code, string ismerged, string GroupName)
    {

        ///subject_code = subject_code.ToUpper().Replace(",", "','").Trim();
        OperationClass opration = new OperationClass();
        string maxgroupno = "0";
        if (ismerged == "1")
        {
            maxgroupno = string.Format(@"select max (isnull(group_id,0)) +1 from tblcoursemaster where acadmic_year={0} and class_name='{1}'",
                       Convert.ToInt32(HttpContext.Current.Session["Year"]), std);
            maxgroupno = opration.ExecuteScalar4Command(maxgroupno);
        }

        string update = string.Format(@"update tblcoursemaster set group_id={3},group_Name=case when '{4}'='' then null else '{4}'end  where acadmic_year={0}  and class_name='{1}' and subjectcode in ({2}) ",
                     Convert.ToInt32(HttpContext.Current.Session["Year"]), std, subject_code, maxgroupno, GroupName);
        string strResult = opration.ExecuteScalar4Command(update);
        return "100";
    }
    [WebMethod]
    public static string funupdate_signaturehead(List<string> ilist)
    {
        OperationClass opration = new OperationClass();
        ilist[0] = ilist[0].ToUpper().Replace("'", "''").Trim();
        ilist[1] = ilist[1].ToUpper().Replace("'", "''").Trim();
        ilist[2] = ilist[2].ToUpper().Replace("'", "''").Trim();
        string insertstatement = string.Format(@"if exists (select * from DISPLAY_signature_header_NAME where acadmic_year={4} and BatchId={0})
begin 
update DISPLAY_signature_header_NAME  set FIRST_HEADER_NAME='{1}', SECOND_HEADER_NAME='{2}',THIRD_HEADER_NAME='{3}' where acadmic_year={4} and BatchId={0}

end 
else
begin 
insert into DISPLAY_signature_header_NAME values ({0},'{1}','{2}','{3}',{4})
end

",
                        ilist[3], ilist[0], ilist[1], ilist[2], Convert.ToInt32(HttpContext.Current.Session["Year"]));
        string strResult = opration.ExecuteScalar4Command(insertstatement);

        return "100";
    }

    [WebMethod]
    public static List<BusinessEntities> insertdata(string days, string monthnumber, string standard)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussiness = new BusinessEntities();
        string ischeck = "";
        try
        {
            string selectStatement = string.Format(@"If Exists(Select * from tbl_working_day_examination where acadmic_year ={0} and month_id={2} and class_id='{1}')
begin Select 1  end else begin select 0 end", Convert.ToInt32(HttpContext.Current.Session["Year"]), standard, monthnumber);

            ischeck = opration.ExecuteScalar4Command(selectStatement);
            if (ischeck == "0")
            {
                string insertstatement = string.Format(@"insert into tbl_working_day_examination values('{0}','{1}','{2}','{3}',getdate(),'{5}') select 1",
                       standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), monthnumber, days, "", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                string strResult = opration.ExecuteScalar4Command(insertstatement);
                bussiness.Name = strResult;
                ilist.Add(bussiness);
                return ilist;

            }
            else
            {
                string insertstatement = string.Format(@"update   tbl_working_day_examination set workingdaycount ='{3}' where acadmic_year={1} and month_id='{2}' and class_id='{0}'",
                    standard, Convert.ToInt32(HttpContext.Current.Session["Year"]), monthnumber, days, "", Convert.ToInt32(HttpContext.Current.Session["UserID"]));
                string strResult = opration.ExecuteScalar4Command(insertstatement);
                strResult = "1";
                bussiness.Name = strResult;
                ilist.Add(bussiness);
                return ilist;

            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> signature(string batchcode)

    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();

        string ischeck = "";
        try
        {
            string insertstatement = string.Format(@"select FIRST_HEADER_NAME [1],SECOND_HEADER_NAME[2],THIRD_HEADER_NAME[3] from  (
 select A.*,ISNULL (B.FIRST_HEADER_NAME,'')FIRST_HEADER_NAME,
 ISNULL (B.SECOND_HEADER_NAME,'')SECOND_HEADER_NAME,
 ISNULL (B.THIRD_HEADER_NAME,'')THIRD_HEADER_NAME from (
select BatchId,BatchCode from tblbatchcodeMaster WHERE Acadmic_year={0} 
) as A
left join  

(
 SELECT * FROM  DISPLAY_signature_header_NAME WHERE acadmic_year={0}
 )
 as B
 on a.BatchId=b.BatchId
 ) as final where 
BatchCode='{1}'", HttpContext.Current.Session["Year"], batchcode);//
            DataTable dt = opration.GetTable4Command(insertstatement);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                BusinessEntities bs = new BusinessEntities();
                bs.ID = i + 1;
                bs.Name = dt.Rows[0][i].ToString() == "" ? "Insert Name" : dt.Rows[0][i].ToString();
                ilist.Add(bs);
            }


            return ilist;

        }
        catch (Exception rt)
        {

        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> fnisertdata_monthmaster(string MonthID, string month_no)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussiness = new BusinessEntities();
        string ischeck = "";
        try
        {
            string insertstatement = string.Format(@"update GetMonth set MonthID={0} where month_no={1}", MonthID, month_no);//
            string strResult = opration.ExecuteScalar4Command(insertstatement);
            strResult = "1";
            bussiness.Name = strResult;
            ilist.Add(bussiness);
            return ilist;

        }
        catch (Exception rt)
        {

        }
        return ilist;
    }
    [WebMethod]
    public static string insertdata_exam_name(string id, string name)
    {
        OperationClass opration = new OperationClass();
        string strResult = "";
        string ischeck = "";
        try
        {
            string selectStatement = string.Format(@"If Exists(SELECT * FROM DISPLAY_EXAM_NAME  where acadmic_year ={0} and EXAM_ID={1} )
begin Select 1  end else begin select 0 end", Convert.ToInt32(HttpContext.Current.Session["Year"]), id);

            ischeck = opration.ExecuteScalar4Command(selectStatement);
            if (ischeck == "0")
            {
                string insertstatement = string.Format(@"insert into DISPLAY_EXAM_NAME values('{0}','{1}','{2}')  select 1",
                       id, name, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                 strResult = opration.ExecuteScalar4Command(insertstatement);

            }
            else
            {
                string insertstatement = string.Format(@"update   DISPLAY_EXAM_NAME set EXAM_NAME ='{0}' where acadmic_year={1} and EXAM_ID='{2}' select 1",
                    name, Convert.ToInt32(HttpContext.Current.Session["Year"]), id);
                 strResult = opration.ExecuteScalar4Command(insertstatement);
            }
        }
        catch (Exception rt)
        {
            return null;
        }
        return  strResult;
    }
    [WebMethod]
    public static string GetImage(string batchcode, string classa, string SingteacherId)
    {
        OperationClass opration = new OperationClass();
        string strresul = null;
        string ischeck = "";
        try
        {
            string createtable = opration.ExecuteScalar4Command(string.Format(@"IF not EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblExaminatonImage' )
BEGIN 
create table tblExaminatonImage(ID	int	IDENTITY(1,1),Std	varchar(20),Division	varchar(20),
SignatureId	int,ImagePath	nvarchar(max), Acadmicyear	int	NULL) select 'Table Created';
END 
else
begin
select 'Table Already Exists'
end"));

            
            string insertstatement = string.Format(@"select a.Class_Name,a.Division,a.AssigneTeacher,b.ImagePath from 
(select a.Class_Name,a.Division,a.AssigneTeacher,seqence_no from tblclassmaster a,tblbatchmaster b where  a.Acadmic_year=b.Acadmic_year
and a.BatchCode=b.BatchCode and Batch_for=a.Class_Name and a.Acadmic_year={0} and a.BatchCode='{1}'  and Class_Name=case when '{2}'='SELECT' then Class_Name else '{2}' end)a
left join (select *  from tblExaminatonImage where Acadmicyear={0} and SignatureId={3})b
ON Class_Name=Std and a.Division=b.Division   
order by seqence_no,Division",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode, classa, SingteacherId);
            DataTable dt = opration.GetTable4Command(insertstatement);

            if (dt.Rows.Count > 0)
            {
                if (classa == "SELECT")
                {
                    strresul += "<tr style='background-color:LIGHTSEAGREEN;color: FloralWhite;font-family:Book Antiqua;padding-left:0px;'><td  colspan='3'>STD</td><td>SELECT FILE</td><td>INSERT</td><td>IMAGE</td></tr>";
                    strresul += "<tr>";
                    strresul += "<td  colspan='3'>" + batchcode + " ALL STD APPLY</td>";
                    strresul += "<td> <input type='file' id='uploadFile' accept='image/*' /></td>";
                    strresul += "<td><input type='button' id='uploadBtn_uploadFile_imageContainerXXAllXXAll' value='Upload' OnClick='fnCompressImage(this);' /></td>";
                    strresul += "<td><div id='imageContainerXXAllXXAll'></div></td>";
                    strresul += "</tr><tr><td colspan='6'>&nbsp;&nbsp;</td></tr>";

                }

                int count = 0;
                strresul += "<tr style='background-color:LIGHTSEAGREEN;color: FloralWhite;font-family:Book Antiqua;padding-left:0px;'><td>STD</td><td>DIVISION</td><td>ASSIGNE TEACHER</td><td>SELECT FILE</td><td>INSERT</td><td>IMAGE</td></tr>";
                foreach (DataRow item in dt.Rows)
                {
                    count++;
                    strresul += "<tr>";
                    strresul += "<td>" + item[0] + "</td>";
                    strresul += "<td>" + item[1] + "</td>";
                    strresul += "<td>" + item[2] + "</td>";
                    strresul += "<td> <input type='file' id='uploadFile" + count + "' accept='image/*' /></td>";
                    strresul += "<td><input type='button' id='uploadBtn" + count + "_uploadFile" + count + "_imageContainer" + count + "XX" + item[1] + "XX" + item[0] + "' value='Upload' OnClick='fnCompressImage(this);' /></td>";
                    strresul += "<td><div id='imageContainer" + count + "XX" + item[1] + "XX"+ item[0] + "'>";
                    if (item["ImagePath"] != null && item["ImagePath"].ToString() != "")
                    {
                        strresul += "<img src = '" + item["ImagePath"] + "' style = 'width:158px;height:71px;'>";
                    }
                    strresul += "</div></td >";
                    strresul += "</tr>";
                }


            }

            return strresul;
        }
        catch
        {


        }
        return strresul;
    }

    [WebMethod]
    public static List<BusinessEntities> fn_update_remark(string ids, string remark)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussiness = new BusinessEntities();
        string ischeck = "";
        try
        {
            string insertstatement = string.Format(@"update   tbl_diciplineremark set remark ='{2}' where acadmic_year={0} and id='{1}'
select 'update successfully'",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]), ids, remark);
            string strResult = opration.ExecuteScalar4Command(insertstatement);
            bussiness.Remark1 = strResult.ToUpper();
            ilist.Add(bussiness);
            return ilist;
        }
        catch
        {


        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> insertdata_month_count(string id, string monthcount, string munths)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        BusinessEntities bussiness = new BusinessEntities();
        string ischeck = "";
        try
        {
            string selectStatement = string.Format(@"If Exists(SELECT * FROM tbl_exam_selection_month  where acadmic_year ={0} and sem={1} )
begin Select 1  end else begin select 0 end", Convert.ToInt32(HttpContext.Current.Session["Year"]), id);

            ischeck = opration.ExecuteScalar4Command(selectStatement);
            if (ischeck == "0")
            {
                string insertstatement = string.Format(@"insert into tbl_exam_selection_month values('{0}','{2}','{1}','{3}') ",
                       id, monthcount, Convert.ToInt32(HttpContext.Current.Session["Year"]), munths);
                string strResult = opration.ExecuteScalar4Command(insertstatement);

            }
            else
            {
                string insertstatement = string.Format(@"update   tbl_exam_selection_month set month_count ='{0}',months='{3}' where acadmic_year={1} and sem='{2}' ",
                    monthcount, Convert.ToInt32(HttpContext.Current.Session["Year"]), id, munths);
                string strResult = opration.ExecuteScalar4Command(insertstatement);
                strResult = "1";
                bussiness.Name = strResult;
                ilist.Add(bussiness);
                return ilist;
            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> getdata_teacher_remark()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strResult = string.Empty;
        try
        {
            strResult += string.Format(@" <div>");

            strResult += ("<input name='test_header'  id='text_teacher_remark' type='text' style='width: 40%;text-align: center;'>");
            strResult += ("&emsp;&emsp;&emsp;&emsp;&emsp;<a href='#' onclick=insert_teacherreamarkmaster($('#text_teacher_remark')[0].value)    class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a> ");
            strResult += string.Format(@"</div>");
            strResult += string.Format(@"</BR>");
            strResult += string.Format(@"</BR>");
            strResult += string.Format(@"</BR>");

            strResult += string.Format(@" <table id='displinmaster_tbl' class='table table-condensed table-bordered data-table' align='center' style='width:60%;  font-family:Book Antiqua'>");
            string abc = string.Format(@"select * from TEACHER_REMARK_MASTER where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            int ColumnNo = dt.Columns.Count;

            strResult += ("<TR   align='center'>");
            strResult += ("<Td  style='width:500px;' align='center'>");
            strResult += ("<B>REMARK HEADER");

            strResult += ("</B>");
            strResult += ("</Td>");
            strResult += ("<Td  style='width:10px;' align='center'>  UPDATE");

            strResult += ("</Td>");
            strResult += ("</TR>");
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < ColumnNo; i++)
                {


                    if (i == 0)
                    {
                        strResult += ("<TR   align='center'>");
                        strResult += ("<Td  style='width:500px;' align='center'>");

                        strResult += "<input onkeypress=fn_update_remark(event,'" + row[0].ToString() + "',this.value) class='standard_seq' name='standard_seq' style='width:100%;' id='existsteacherremark_" + row[0].ToString() + "' value='" + row[1].ToString().ToUpper() + "' >";

                        strResult += ("</Td>");

                        strResult += ("<Td  style='width:50px;' align='center'>");
                        strResult += ("<a href='#' onclick=edit_teacher_remark('#existsteacherremark_" + row[0].ToString() + "')    class='btn btn-info btn-xs'><b>EDIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>");


                        strResult += ("</Td>");

                        strResult += ("</TR>");


                    }


                }

            }



            strResult += string.Format(@" </table>");
            BusinessEntities bussiness = new BusinessEntities();

            bussiness.Name = strResult;
            ilist.Add(bussiness);

        }
        catch
        {


        }

        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> getdisplinemasterdata()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strResult = string.Empty;
        try
        {
            strResult += string.Format(@" <div>");

            strResult += ("<input name='test_header'  id='text_diciplin_remark' type='text' style='width: 40%;text-align: center;'>");
            strResult += ("&emsp;&emsp;&emsp;&emsp;&emsp;<a href='#' onclick=insert_displinmaster($('#text_diciplin_remark')[0].value)    class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a> ");
            strResult += string.Format(@"</div>");
            strResult += string.Format(@"</BR>");
            strResult += string.Format(@"</BR>");
            strResult += string.Format(@"</BR>");

            strResult += string.Format(@" <table id='displinmaster_tbl' class='table table-condensed table-bordered data-table' align='center' style='width:60%;  font-family:Book Antiqua'>");
            string abc = string.Format(@"select * from tbl_diciplineremark where acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(abc);
            int ColumnNo = dt.Columns.Count;

            strResult += ("<TR   align='center'>");
            strResult += ("<Td  style='width:500px;' align='center'>");
            strResult += ("<B>REMARK HEADER");

            strResult += ("</B>");
            strResult += ("</Td>");
            strResult += ("<Td  style='width:10px;' align='center'>  UPDATE");

            strResult += ("</Td>");
            strResult += ("</TR>");
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < ColumnNo; i++)
                {


                    if (i == 0)
                    {
                        strResult += ("<TR   align='center'>");
                        strResult += ("<Td  style='width:500px;' align='center'>");

                        strResult += "<input onkeypress=fn_update_remark(event,'" + row[0].ToString() + "',this.value) class='standard_seq' name='standard_seq' style='width:100%;' id='existsremark_" + row[0].ToString() + "' value='" + row[1].ToString() + "' >";

                        strResult += ("</Td>");

                        strResult += ("<Td  style='width:50px;' align='center'>");
                        strResult += ("<a href='#' onclick=edit_remark('#existsremark_" + row[0].ToString() + "')    class='btn btn-info btn-xs'><b>EDIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>");


                        strResult += ("</Td>");

                        strResult += ("</TR>");


                    }


                }

            }



            strResult += string.Format(@" </table>");
            BusinessEntities bussiness = new BusinessEntities();

            bussiness.Name = strResult;
            ilist.Add(bussiness);

        }
        catch
        {


        }

        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> getdata()
    {
        string ClassID = "";
        Int32 Semester = 0;
        string SubjectCode = ""; string Division = "";
        ClassID = "vi";
        Division = "alpha";

        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        BusinessEntities bussinesss = new BusinessEntities();
        string s1 = "", s2 = "", s3 = "", s4 = "", s5 = "", finalquery = "";

        string sql1 = string.Format(@"select remark [Name],id[ID]from tbl_diciplineremark ", ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        DataTable dt_exam_id = operation.GetTable4Command(sql1);



        s1 += string.Format(@"select * from (select Roll_Number,Applicant_type [student code],NAME ");
        s3 += string.Format(@")as final where [student code]!='new'{0} order by Roll_Number  ", "");

        s2 += string.Format(@"  from (select  b.Name+' ' + b.Father_Name +' '+b.Surname AS NAME, a.Applicant_type, a.Roll_Number
from tbladmissionfeemaster  a,tblstudentmaster b where a.acadmic_year={4}   and a.Applicant_type!='new' and b.Student_Code=a.Applicant_type and a.IsCancelled !=1
and Class_Name='{0}' and division='{3}'

) as xx

 




", ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));

        if (dt_exam_id.Columns.Count > 0)
        {
            foreach (DataRow dr in dt_exam_id.Rows)
            {
                s1 += ",[" + dr["NAME"] + "].[" + dr["NAME"] + "]";
                s2 += string.Format(@"  left join 
(
select  a.remark{0},a.applicant_no from  TBLDISCIPLINE_ENTRY a, tbl_diciplineremark b where a.acadmic_year=b.acadmic_year and b.id=a.ID and b.id='{1}' and a.acadmic_year='{6}'
) {0} 
on xx.Applicant_type={0}.applicant_no ", "[" + dr["NAME"] + "]", dr["ID"], ClassID, Semester, SubjectCode, Division, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
        }


        finalquery = s1 + "  " + s2 + " " + s3;
        dt = operation.GetTable4Command(finalquery);
        return ilist;

    }



    [WebMethod]
    public static List<BusinessEntities> insert_teacherreamarkmaster(string remarkmaster)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strResult = string.Empty;
        BusinessEntities bussiness = new BusinessEntities();

        string insertstatement = string.Format(@"if exists (select * from TEACHER_REMARK_MASTER where acadmic_year={0} and NAME='{1}')
BEGIN 
select 'ALREADY EXIST'
END 
ELSE
BEGIN 
INSERT INTO TEACHER_REMARK_MASTER  VALUES ('{1}',{0})
select 'DATA INSERT'
END 
 ",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), remarkmaster);
        strResult = opration.ExecuteScalar4Command(insertstatement);

        bussiness.Remark1 = strResult;
        ilist.Add(bussiness);
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> insert_displinmaster(string remarkmaster)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strResult = string.Empty;
        BusinessEntities bussiness = new BusinessEntities();

        string insertstatement = string.Format(@"if exists (select * from tbl_diciplineremark where acadmic_year={0} and remark='{1}')
BEGIN 
select 'ALREADY EXIST'
END 
ELSE
BEGIN 
INSERT INTO tbl_diciplineremark  VALUES ('{1}',{0})
select 'DATA INSERT'
END 
 ",
                 Convert.ToInt32(HttpContext.Current.Session["Year"]), remarkmaster);
        strResult = opration.ExecuteScalar4Command(insertstatement);

        bussiness.Remark1 = strResult;
        ilist.Add(bussiness);
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fngettestheader(string std)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strResult = string.Empty;

        try
        {

            BusinessEntities bussiness = new BusinessEntities();



            //            string sql = string.Format(@"select distinct case 
            //when semester=3 then 'FORMATIVE'
            //when semester=1 then 'SUMMETIVE'
            //END EXAM ,test_name[TEST NAME],isnull(test_description,'')[TEST DESCRIPTION],id ,semester from tbl_test_type where acadmic_year={0} and  semester in(1,3) ORDER BY ID", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string sql = string.Format(@"select DISTINCT a.EXAM,b.[TEST NAME],b.[TEST], a.id,a.semester from (
select case 
when semester=3 then 'FORMATIVE'
when semester=1 then 'SUMMETIVE' END EXAM,id ,semester from  examid_master where semester in(1,3)


) as A
left join  

(
select id,test_name [TEST NAME],isnull(test_description,'') [TEST] from tbl_test_type WHERE class_id='{1}' and acadmic_year={0}


 )
 as B
 on a.id=b.id  order by id", Convert.ToInt32(HttpContext.Current.Session["Year"]), std);



            DataTable dt_ = opration.GetTable4Command(sql);
            int ColumnNo = dt_.Columns.Count;

            strResult += ("<TR class='header'>");
            for (int i = 0; i < ColumnNo; i++)
            {


                if (i < 3)
                {
                    strResult += ("<Td  style='width:50px;' align='center'>");
                    strResult += ("<B>");
                    strResult += (dt_.Columns[i].ColumnName.ToUpper());
                    strResult += ("</B>");
                    strResult += ("</Td>");




                }



            }
            strResult += ("</TR >");

            foreach (DataRow row in dt_.Rows)
            {
                strResult += ("<TR >");
                for (int i = 0; i < ColumnNo; i++)
                {

                    if (i < 3)
                    {

                        if (i == 0)
                        {

                            if (row[4].ToString() == "3")
                            {
                                strResult += ("<Td  style='background-color:#ffa269;' 'width:50px;' align='center'>");
                                strResult += ("<B>");
                                strResult += (row[i].ToString());
                                strResult += ("</B>");
                            }
                            else
                            {
                                strResult += ("<Td  style='background-color:#83a269;' 'width:50px;' align='center'>");
                                strResult += ("<B>");
                                strResult += (row[i].ToString());
                                strResult += ("</B>");
                            }
                            strResult += ("</Td>");
                        }
                        if (i == 1)
                        {
                            strResult += ("<Td  style='width:50px;' align='center'>");

                            strResult += ("<input name='test_header' value='" + row[i].ToString() + "' id='" + row[3].ToString() + "_" + row[4].ToString() + "'  type='text' class='test_headrname' style='width: 100%;text-align: center;'>");
                            strResult += ("</Td>");
                        }
                        if (i == 2)
                        {
                            strResult += ("<Td  style='width:50px;' align='center'>");
                            strResult += ("<input name='test_description' value='" + row[i].ToString() + "' id='" + row[3].ToString() + "' type='text' class='test_description' style='width: 100%;text-align: center;'>");
                            strResult += ("</Td>");

                        }

                    }



                }
                strResult += ("</TR >");
            }

            strResult += ("<TR>");

            strResult += ("<Td  style='width:10px;' align='center' colspan='3'>");
            strResult += "<a href='#' onclick=\"fninsert_test_header('" + std + "')\" class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>";

            strResult += ("</Td>");
            strResult += ("</TR>");

            bussiness.Name = strResult;
            ilist.Add(bussiness);
            return ilist;




        }
        catch (Exception rt)
        {

        }

        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> fnget_subject_garde(string std)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string strResult = string.Empty;

        try
        {
            string abc = string.Format(@"select distinct Title, subjectCode,isnull(only_For_grade,0)only_For_grade,isnull(for_only_display,0)for_only_display
  from tblcoursemaster where acadmic_year={0} and class_name='{1}' 
  order by subjectCode", Convert.ToInt32(HttpContext.Current.Session["Year"]), std);
            DataTable dt = opration.GetTable4Command(abc);
            int ColumnNo = dt.Columns.Count;
            BusinessEntities bussiness = new BusinessEntities();
            strResult += ("<TR >");
            for (int i = 0; i < ColumnNo; i++)
            {


                if (i == 0)
                {
                    strResult += ("<Td  style='width:50px;' align='center'>");
                    strResult += ("<B>");
                    strResult += (dt.Columns[i].ColumnName.ToUpper());
                    strResult += ("</B>");
                    strResult += ("</Td>");
                    strResult += ("<Td  style='width:10px;' align='center'>GRADE");

                    strResult += ("</Td>");
                    strResult += ("<Td  style='width:10px;' align='center'>ONLY DISPLAY");

                    strResult += ("</Td>");

                }

                else
                {



                }
            }
            strResult += ("</TR>");
            foreach (DataRow row in dt.Rows)
            {




                strResult += ("<TR>");
                for (int i = 0; i < ColumnNo; i++)
                {
                    if (i == 0)
                    {
                        strResult += ("<Td style='width:20px;'>  ");
                        strResult += (row[i].ToString());
                        strResult += ("</Td>");


                    }
                    if (i == 2)
                    {
                        if (row[i].ToString() == "1")
                        {
                            strResult += ("<Td  style='width:10px;' align='center'>");
                            strResult += ("<input name='checkbox_subject_for_grade' type='checkbox' checked  value='" + row[1].ToString() + "' >");
                            strResult += ("</Td>");
                        }
                        else
                        {
                            strResult += ("<Td  style='width:10px;' align='center'>");
                            strResult += ("<input name='checkbox_subject_for_grade' type='checkbox'   value='" + row[1].ToString() + "' >");
                            strResult += ("</Td>");
                        }




                    }
                    if (i == 3)
                    {
                        if (row[i].ToString() == "1")
                        {
                            strResult += ("<Td  style='width:10px;' align='center'>");
                            strResult += ("<input name='checkbox_subject_for_display' type='checkbox' checked  value='" + row[1].ToString() + "' >");
                            strResult += ("</Td>");
                        }
                        else
                        {
                            strResult += ("<Td  style='width:10px;' align='center'>");
                            strResult += ("<input name='checkbox_subject_for_display' type='checkbox'   value='" + row[1].ToString() + "' >");
                            strResult += ("</Td>");
                        }




                    }


                }
                strResult += ("</TR>");


            }
            strResult += ("<TR>");
            strResult += ("<Td  style='width:10px;' align='center'>");
            strResult += ("</Td>");
            strResult += ("<Td  style='width:10px;' align='center' colspan='3'>");
            strResult += ("<a href='#' onclick=fnget_grade_subjectinsert() class='btn btn-info btn-xs'><b>SUBMIT</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a> ");

            strResult += ("</Td>");
            strResult += ("</TR>");



            bussiness.Name = strResult;
            ilist.Add(bussiness);
            return ilist;




        }
        catch (Exception rt)
        {

        }

        return ilist;
    }






    [WebMethod]
    public static List<BusinessEntities> updatetdata_exammaster(string id, string exam_name)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        string ischeck = "";
        BusinessEntities bussiness = new BusinessEntities();
        try
        {
            string selectStatement = string.Format(@"If Exists( SELECT *FROM TBL_EXAM_MASTER   )
begin Select 1  end else begin select 0 end", Convert.ToInt32(HttpContext.Current.Session["Year"]), id);

            ischeck = opration.ExecuteScalar4Command(selectStatement);
            if (ischeck == "0")
            {
                string insertstatement = string.Format(@"insert into TBL_EXAM_MASTER values('{0}','{1}') ",
                       id, exam_name);
                string strResult = opration.ExecuteScalar4Command(insertstatement);

            }
            else
            {
                string insertstatement = string.Format(@"update   TBL_EXAM_MASTER set EXAM_NAME ='{1}' where EXAM_ID='{0}' ",
                  id, exam_name);
                string strResult = opration.ExecuteScalar4Command(insertstatement);
                strResult = "1";
                bussiness.Name = strResult;
                ilist.Add(bussiness);

            }
        }
        catch (Exception rt)
        {

        }
        return ilist;
    }



    [WebMethod]
    public static string SaveImage(string imageData, string std, string SingteacherId, string division, string batchcode)
    {
        try
        {
            string insertstatement = "";
            string strResult = "";
            OperationClass opration = new OperationClass();
            string base64String = imageData.Replace("data:image/jpeg;base64,", "").Replace(" ", "+");
            byte[] imageBytes = Convert.FromBase64String(base64String);

            string folderPath = HttpContext.Current.Server.MapPath("~/Images/Examination/");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fileName = "signature_" + DateTime.Now.Ticks + ".jpg";
            string filePath = Path.Combine(folderPath, fileName);
            insertstatement = string.Format(@"select a.Class_Name,a.Division,a.AssigneTeacher from tblclassmaster a,tblbatchmaster b where  a.Acadmic_year=b.Acadmic_year
and a.BatchCode=b.BatchCode and Batch_for=a.Class_Name and a.Acadmic_year={0} and a.BatchCode='{1}'
 and Class_Name=case when '{2}'='All' then Class_Name else '{2}' end
and a.Division=case when 'ALL'='{3}' then a.Division else '{3}' end
order by seqence_no,Division",
                  Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode, std, division);
            DataTable dt = opration.GetTable4Command(insertstatement);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow item in dt.Rows)
                {
                    std = item["Class_Name"].ToString();
                    division = item["Division"].ToString();
                    insertstatement = string.Format(@"Select ImagePath from tblExaminatonImage where std='{0}' and Division='{1}' and SignatureId='{2}' and Acadmicyear={4}", std, division, SingteacherId, fileName, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    strResult = opration.ExecuteScalar4Command(insertstatement);
                    if (strResult == "")
                    {
                        insertstatement = string.Format(@"insert into tblExaminatonImage(std,Division,SignatureId,ImagePath,Acadmicyear) values('{0}','{1}','{2}','../Images/Examination/{3}',{4}) ", std, division, SingteacherId, fileName, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    }
                    else
                    {
                        var filePath1 = HttpContext.Current.Server.MapPath(strResult);
                        if (File.Exists(filePath1))
                        {
                            File.Delete(filePath1);
                        }

                        insertstatement = string.Format(@"update tblExaminatonImage set ImagePath= '../Images/Examination/{3}'  where std='{0}' and Division='{1}' and SignatureId={2} and Acadmicyear={4}", std, division, SingteacherId, fileName, Convert.ToInt32(HttpContext.Current.Session["Year"]));

                    }
                    strResult = opration.ExecuteScalar4Command(insertstatement);
                }

            }

            File.WriteAllBytes(filePath, imageBytes);

            return "../Images/Examination/" + fileName;
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    [WebMethod]
    public static string UploadLayoutImage(string imageData)
    {
        try
        {
            if (string.IsNullOrEmpty(imageData)) return "error: No data";

            string base64Data = "";
            if (imageData.Contains(","))
            {
                base64Data = imageData.Split(',')[1];
            }
            else
            {
                base64Data = imageData;
            }

            byte[] imageBytes = Convert.FromBase64String(base64Data);
            string folderPath = HttpContext.Current.Server.MapPath("~/Images/");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string baseFileName = "layout_" + DateTime.Now.Ticks;
            string fileName = baseFileName + ".png";
            string filePath = Path.Combine(folderPath, fileName);

            using (MemoryStream ms = new MemoryStream(imageBytes))
            {
                // Force conversion to PNG using System.Drawing
                using (System.Drawing.Image image = System.Drawing.Image.FromStream(ms))
                {
                    image.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
                }
            }

            OperationClass opration = new OperationClass();
            string sql = string.Format(@"
                UPDATE tblborder SET isselect = 0; 
                INSERT INTO tblborder (ImageName, round, border, isselect) 
                VALUES ('{0}', 10, 10, 1);", baseFileName);
            opration.ExecuteScalar4Command(sql);

            return "../Images/" + fileName;
        }
        catch (Exception ex)
        {
            return "error: " + ex.Message;
        }
    }

    [WebMethod]
    public static List<object> GetLayoutOptions()
    {
        OperationClass opration = new OperationClass();
        List<object> list = new List<object>();
        try
        {
            string sql = "SELECT id, ImageName, round, border, isselect FROM tblborder ORDER BY id";
            DataTable dt = opration.GetTable4Command(sql);
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new
                {
                    id = dr["id"],
                    ImageName = dr["ImageName"],
                    round = dr["round"],
                    border = dr["border"],
                    isselect = dr["isselect"]
                });
            }
        }
        catch (Exception) { }
        return list;
    }

    [WebMethod]
    public static string SelectLayout(int id)
    {
        try
        {
            OperationClass opration = new OperationClass();
            string sql = string.Format("UPDATE tblborder SET isselect = 0; UPDATE tblborder SET isselect = 1 WHERE id = {0};", id);
            opration.ExecuteScalar4Command(sql);
            return "success";
        }
        catch (Exception ex)
        {
            return "error: " + ex.Message;
        }
    }

    [WebMethod]
    public static string UpdateLayout(int id, int round, int border)
    {
        try
        {
            OperationClass opration = new OperationClass();
            string sql = string.Format("UPDATE tblborder SET round = {0}, border = {1} WHERE id = {2}", round, border, id);
            opration.ExecuteScalar4Command(sql);
            return "success";
        }
        catch (Exception ex)
        {
            return "error: " + ex.Message;
        }
    }

    [WebMethod]
    public static string DeleteLayout(int id)
    {
        try
        {
            OperationClass opration = new OperationClass();
            string sql = string.Format("DELETE FROM tblborder WHERE id = {0}", id);
            opration.ExecuteScalar4Command(sql);
            return "success";
        }
        catch (Exception ex)
        {
            return "error: " + ex.Message;
        }
    }
}
    //    [WebMethod]
    //    public static List<BusinessEntities> GetExistingAttendanceDetails(string BatchCode, string Std)
    //    {
    //        List<BusinessEntities> ilist = new List<BusinessEntities>();
    //        OperationClass opration = new OperationClass();

    //        try
    //        {
    //            //string details = string.Format("select * from tblWorkingDayMaster where batch_id={0}", BatchCode);
    //            //DataTable dt = opration.GetTable4Command(details);

    //           // string abc = string.Format("select distinct a.*,batchcode from tblWorkingDayMaster a,tblbatchmaster b where convert(varchar,a.batch_code)=convert(varchar,b.batchcode)  and lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) and a.Acadmic_Year={1} and batch_for='{2}'", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]), Std);
    //            string abc = string.Format(@"
    //
    //select * from tblWorkingDayMaster a where Batch_Code='{0}' and a.Acadmic_Year={1} and Class='{2}'", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]),Std);
    //            DataTable dt = opration.GetTable4Command(abc);
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                BusinessEntities bussiness = new BusinessEntities();
    //                bussiness.BatchCode = Convert.ToString(dr["Batch_code"]);
    //                bussiness.Jun = Convert.ToInt32(dr["Jun"] == DBNull.Value ? 0 : dr["Jun"]);
    //                bussiness.July = Convert.ToInt32(dr["July"] == DBNull.Value ? 0 : dr["July"]);
    //                bussiness.Aug = Convert.ToInt32(dr["Aug"] == DBNull.Value ? 0 : dr["Aug"]);
    //                bussiness.Sep = Convert.ToInt32(dr["Sep"] == DBNull.Value ? 0 : dr["Sep"]);
    //                bussiness.Oct = Convert.ToInt32(dr["Oct"] == DBNull.Value ? 0 : dr["Oct"]);
    //                bussiness.Nov = Convert.ToInt32(dr["Nov"] == DBNull.Value ? 0 : dr["Nov"]);
    //                bussiness.Dec = Convert.ToInt32(dr["Dec"] == DBNull.Value ? 0 : dr["Dec"]);
    //                bussiness.Jan = Convert.ToInt32(dr["Jan"] == DBNull.Value ? 0 : dr["Jan"]);
    //                bussiness.Feb = Convert.ToInt32(dr["Feb"] == DBNull.Value ? 0 : dr["Feb"]);
    //                bussiness.March = Convert.ToInt32(dr["March"] == DBNull.Value ? 0 : dr["March"]);
    //                bussiness.April = Convert.ToInt32(dr["April"] == DBNull.Value ? 0 : dr["April"]);
    //                bussiness.May = Convert.ToInt32(dr["May"] == DBNull.Value ? 0 : dr["May"]);
    //                bussiness.TotalFee = Convert.ToInt32(dr["Total"]);
    //                ilist.Add(bussiness);
    //            }
    //        }
    //        catch (Exception rt)
    //        {

    //        }
    //        return ilist;
    //    }
//}