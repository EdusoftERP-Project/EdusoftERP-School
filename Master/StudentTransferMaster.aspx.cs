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
using System.Web.Services;
using System.Collections.Generic;
using System.Globalization;

public partial class Master_StudentTransferMaster : System.Web.UI.Page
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
        //if (Session["Sname"] == null)
        //{
        //    Response.Redirect("~/Master/OrganisationMaster.aspx", false);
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
    public static List<string> GetBatchCodeOnKeyEnter(string BatchCode)
    {
        List<string> ilist = new List<string>();
        OperationClass operation = new OperationClass();
        try
        {
            string current = operation.ExecuteScalar4Command(@"select top 1 companycode from tblcompanymaster order by companycode desc");

            string previous = operation.ExecuteScalar4Command(@"select  max(companycode) from tblcompanymaster 
		                                    where companycode <(select   max(companycode) from tblcompanymaster)");

            string selectstatment = string.Format(@"select BatchId,batchCode from tblbatchcodemaster where ltrim(rtrim(batchcode)) like '{1}%' and acadmic_year={0}", Convert.ToInt32(current), BatchCode.Trim());
            DataTable dt = operation.GetTable4Command(selectstatment);
           
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["BatchId"]) + "|" + Convert.ToString(rows["batchCode"]));

            }

        }
        catch (Exception ec)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingStudentDetails(string BatchCode, Int32 ratio)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable();
        DataTable dtm = new DataTable();
        try
        {
            string studentdetail = "";

            string current = operation.ExecuteScalar4Command(@"select top 1 companycode from tblcompanymaster order by companycode desc");


            string previous = operation.ExecuteScalar4Command(@"select max(companycode) from tblcompanymaster 
		                                    where companycode <(select max(companycode) from tblcompanymaster)");
            if (Convert.ToInt32(ratio) == 1)
            {
                 studentdetail = string.Format(@"select distinct a.studentcode,upper(b.surname) +' '+upper(b.name)+' '+upper(b.father_name) as 'name',
a.batch_code,a.class_id,c.gr_number,a.roll_number,roman_keyword  as STD
from  tblstudentMarksDetails a,tblstudentmaster b,tbladmissionfeemaster c,tblclassmaster d
where a.studentcode=b.student_code and convert(varchar,b.student_code)=convert(varchar,c.applicant_type) and semester=2
and a.class_id=c.class_name and isnull(iscancelled,0)=0 and isnull(istransfer,0)=0 and a.class_id=d.class_name 
and a.acadmic_year={0} and a.batch_code='{2}' and a.studentcode not in(select distinct applicant_type from tbladmissionfeemaster where acadmic_year={1})
order by a.class_id", Convert.ToInt32(previous), Convert.ToInt32(current), BatchCode);
            }
            else if (Convert.ToInt32(ratio) == 2)
            {
                studentdetail = string.Format(@"select distinct a.applicant_type studentcode,upper(b.surname)+' '+upper(b.name)+' '+upper(b.father_name) as 'name',
a.batch_code,a.class_name,a.gr_number,a.roll_number,roman_keyword+'/'+a.division as STD 
from tbladmissionfeemaster a,tblstudentmaster b,tblclassmaster c where convert(varchar,b.student_code)=convert(varchar,a.applicant_type)
and a.class_name=c.class_name and isnull(iscancelled,0)=0 and isnull(istransfer,0)=0 and a.acadmic_year={0} and a.batch_code='{1}'",
                                Convert.ToInt32(current), BatchCode);
            }
            
            dtmain = operation.GetTable4Command(studentdetail);

            if (dtmain.Rows.Count > 0)
            {
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["studentcode"]);
                    business.Name = Convert.ToString(row["name"]);
                    business.BatchCode = Convert.ToString(row["batch_code"]);
                    business.strClass = Convert.ToString(row["STD"]);
                    business.GRNumber = Convert.ToString(row["gr_number"]);
                    business.RollNumber = Convert.ToInt32(row["roll_number"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateDetails(List<string> ilist)
    {
        string strResult = "", insertstatement = "", batch = "", batchcode = "";
        Int32 ReceiptNo = 0, RollNo = 0;
        DataTable dtmain1 = new DataTable();
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            DateTime date = new DateTime();
            if (ilist[6] != "null" && ilist[6] != "" && ilist[6] != "dd/MM/yyyy" && ilist[6] != null)
            {
                date = DateTime.ParseExact(ilist[6], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[6] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[6] = null;
            }
            //string code = Convert.ToString(ilist[7]);
            //string[] words = code.Split(',');
            
            string current = operationclass.ExecuteScalar4Command(@"select top 1 companycode from tblcompanymaster order by companycode desc");

            //for (var i = 0; i < words.Length; i++)
            //{
            //    if (ilist[0] == words[i])
            //    {
                    dtmain1 = operationclass.GetTable4Command(string.Format(@"select distinct b.class_name,c.batchcode,
ROll=(select isnull(max(roll_number),0)+1 'RN' from tbladmissionfeemaster where acadmic_year={0}),
RCPT=(select isnull(max(receipt_no),0)+1 'RCPT'  from tbladmissionfeemaster where acadmic_year={0}),
mincode=(select max(companycode)  from tblcompanymaster where companycode <(select max(companycode) from tblcompanymaster)),
maxcode=(select top 1 companycode from tblcompanymaster order by companycode desc)
from tblclassmaster b,tblbatchcodeMaster c ,tblcompanymaster d
where roman_keyword='{1}'  and b.batchcode=c.batchcode 
and b.acadmic_year={0}
group by b.class_name,c.batchcode", Convert.ToUInt32(current), ilist[3]));

                    #region comment
                    //            string previous = operationclass.ExecuteScalar4Command(@"select max(companycode) from tblcompanymaster 
                    //		                                    where companycode <(select max(companycode) from tblcompanymaster)");

                    //            batch = operationclass.ExecuteScalar4Command(string.Format(@"select distinct class_name from tblclassmaster where acadmic_year={0} and roman_keyword='{1}'", Convert.ToInt32(current), ilist[3]));

                    //            ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1
                    //                                        from tbladmissionfeemaster where acadmic_year={0}", System.Convert.ToInt32(current))));

                    //            RollNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(roll_number),0)+1
                    //                                        from tbladmissionfeemaster where acadmic_year={0}", System.Convert.ToInt32(current))));

                    //            if (Convert.ToString(ilist[3]) == "NR" || Convert.ToString(ilist[3]) == "I" || Convert.ToString(ilist[3]) == "V")
                    //            {
                    //                batchcode = operationclass.ExecuteScalar4Command(string.Format(@"select distinct a.batchcode from tblbatchcodeMaster a, tblclassmaster b 
                    //	                where a.batchcode=b.batchcode and roman_keyword='{1}' and a.acadmic_year={0}", Convert.ToInt32(current), ilist[3]));
                    //            }
                    //            else
                    //            {
                    //                batchcode = operationclass.ExecuteScalar4Command(string.Format(@"select distinct a.batchcode from tblbatchcodeMaster a, tblclassmaster b 
                    //	                where a.batchcode=b.batchcode and roman_keyword='{1}' and a.acadmic_year={0}", Convert.ToInt32(current), ilist[3]));
                    //            }
                    #endregion
                    if (dtmain1.Rows.Count > 0)
                    {
                        insertstatement = string.Format(@"if not exists(select * from tbladmissionfeemaster  where acadmic_year={0} and applicant_type='{4}')
begin 
    insert into tbladmissionfeemaster
                select distinct 1,27,1,1,upper(b.surname),upper(b.name),upper(b.father_name),'PRIMARY','SECOND',a.division,a.gr_number,a.form_number,0,
                d.Total_Fee,0,d.Total_Fee,0,d.Total_Fee,0,'','','','',getdate(),1,null,null,0,a.imagepath,null,0,0,0,null,null,'10/31/2015',
                isnull(d.Admission_Fee,0) 'ADF',isnull(d.formfee,0) 'FRM',isnull(d.Tution_Fee,0) 'TNF',isnull(d.Term_FeeI,0),isnull(d.Term_FeeII,0),isnull(d.SchoolActivities,0) 'SAF',
                isnull(d.Sportsfee,0) 'STF',isnull(d.Bookfee,0) 'BKF',isnull(d.ITLabfee,0) 'LBF',isnull(d.other_fee,0) 'ORF',1,isnull(d.schoolfund,0) 'SCF',0,0,0,0,0,0,'RENEW',0,1,0,0,0,0,
                null,null,isnull(d.month_fee,0) 'MNF',isnull(d.MaterialCharge,0) 'MCF',isnull(d.IDCard,0) 'ICF',null,0,null,1,0,0
                from tbladmissionfeemaster a, tblstudentmaster b,tblclassmaster c,tblbatchmaster d where a.acadmic_year={1} and 
                convert(varchar,applicant_type)=convert(varchar,student_code) and a.class_name=c.class_name and a.class_name=d.batch_for and 
                a.acadmic_year=b.acadmic_year and a.acadmic_year=d.acadmic_year and a.applicant_type='{4}'
                group by b.surname,b.name,b.father_name,d.BatchCode,a.division,a.gr_number,a.form_number,d.Total_Fee,d.Total_Fee,d.Total_Fee,a.imagepath,
                d.Admission_Fee,d.formfee,d.Tution_Fee,d.Term_FeeI, d.Term_FeeII, d.SchoolActivities, d.Sportsfee, d.Bookfee, d.ITLabfee, d.other_fee,d.schoolfund,d.month_fee,
                d.MaterialCharge,d.IDCard
                if exists(select * from tblbatchmaster where acadmic_year={0} and batch_for='{7}')
			begin
				update tbladmissionfeemaster  
						set Total_Fee=d.Total_Fee,Net_Fee=d.Total_Fee,Balance_fee=d.Total_Fee,Addmission_Fee= d.Admission_Fee,formfee= d.formfee,Tuition_Fees=d.Tution_Fee ,
							  Term_Fee_I=d.Term_FeeI ,Term_Fee_II=d.Term_FeeII ,SchoolActivities=d.SchoolActivities ,Sportsfee=d.Sportsfee, Bookfee=d.Bookfee,
							  ITLabfee=d.ITLabfee,Other_Fee=d.other_fee,schoolfund=d.schoolfund ,month_fee= d.month_fee,MaterialCharge=d.MaterialCharge ,IDCard= d.IDCard
							  from tbladmissionfeemaster  as a join tblbatchmaster as d
							  on a.class_name=d.batch_for
							  where a.acadmic_year=d.acadmic_year and batch_for='{7}' and d.acadmic_year={0}
					select 100
			 end
		else
				begin update tbladmissionfeemaster set created_on='{5}',created_by={6} 
				where acadmic_year={1} select 50
		end
select 100
end", Convert.ToInt32(current), Convert.ToInt32(dtmain1.Rows[0]["mincode"]), Convert.ToInt32(dtmain1.Rows[0]["Rcpt"]), Convert.ToInt32(dtmain1.Rows[0]["Roll"]), ilist[0], ilist[6],
                Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToString(dtmain1.Rows[0]["class_name"]), Convert.ToString(dtmain1.Rows[0]["batchcode"]));

                    }
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
                //}
                //else
                //{
                //    return "100";
                //}
            //}
            
        }
        catch (Exception ex)
        {

        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetMenu(string ParentId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string previous = operation.ExecuteScalar4Command(@"select max(companycode) from tblcompanymaster 
		                                    where companycode <(select max(companycode) from tblcompanymaster)");

            DataTable dtmenudetails = operation.GetTable4Command(string.Format(@"select distinct a.studentcode,upper(b.surname) +' '+upper(b.name)+' '+upper(b.father_name) as 'name',
a.batch_code,a.class_id,c.gr_number,a.roll_number,roman_keyword  as STD
from  tblstudentMarksDetails a,tblstudentmaster b,tbladmissionfeemaster c,tblclassmaster d
where a.studentcode=b.student_code and convert(varchar,b.student_code)=convert(varchar,c.applicant_type) and semester=2
and a.class_id=c.class_name and isnull(iscancelled,0)=0 and isnull(istransfer,0)=0 and a.class_id=d.class_name 
and a.acadmic_year={0} and a.studentcode='{1}' and a.studentcode not in(select distinct applicant_type from tbladmissionfeemaster where acadmic_year={1})
order by a.class_id",Convert.ToInt32(previous), ParentId));
            if (dtmenudetails.Rows.Count > 0)
            {
                foreach (DataRow rows in dtmenudetails.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.StudentCode = Convert.ToString(rows["studentcode"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingStudentDetails(string BatchCode, Int32 ratio,string Class)
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dtmain = new DataTable();
        DataTable dtm = new DataTable();
        try
        {
            string studentdetail = "";

            string current = operation.ExecuteScalar4Command(@"select top 1 companycode from tblcompanymaster order by companycode desc");


            string previous = operation.ExecuteScalar4Command(@"select max(companycode) from tblcompanymaster 
		                                    where companycode <(select max(companycode) from tblcompanymaster)");
            if (Convert.ToInt32(ratio) == 1)
            {
                studentdetail = string.Format(@"
select distinct StudentCode ,UPPER(Surname+' '+name+' '+Father_Name) Name,
a.Class_name,Roman_Keyword,GR_Number,a.Batch_Code
from tbladmissionfeemaster a,tblstudentMarksDetails b,tblclassmaster c
where a.Acadmic_Year=1 and a.Applicant_type=convert(varchar,b.StudentCode) and b.class_id=a.Class_name and a.Acadmic_Year=b.Acadmic_year
and a.Acadmic_Year=c.Acadmic_year and a.Class_name=c.Class_Name and c.Class_Name=b.Class_Id and a.Class_name='{0}' and a.Acadmic_Year={1}
order by StudentCode", Convert.ToInt32(previous), Convert.ToInt32(current), BatchCode);
            }
           
            dtmain = operation.GetTable4Command(studentdetail);

            if (dtmain.Rows.Count > 0)
            {
                foreach (DataRow row in dtmain.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.StudentCode = Convert.ToString(row["studentcode"]);
                    business.Name = Convert.ToString(row["name"]);
                    business.BatchCode = Convert.ToString(row["batch_code"]);
                    business.strClass = Convert.ToString(row["STD"]);
                    business.GRNumber = Convert.ToString(row["gr_number"]);
                    business.RollNumber = Convert.ToInt32(row["roll_number"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception ex)
        {

        }
        return ilist;
    }


}
