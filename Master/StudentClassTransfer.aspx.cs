using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;

public partial class Master_StudentClassTransfer : System.Web.UI.Page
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
    public static List<BusinessEntities> GetStudentDetails(string BatchCode, string ClassID, int IsUpdate, string Division)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataView dvstudentwise = new DataView();
        DataTable dtadmin = new DataTable();
        string sql = "";
        try
        {
            string NextAcadmic = opration.ExecuteScalar4Command(string.Format(@"select top 1 * from tblcompanymaster 
where CompanyCode > {0}", Convert.ToInt32(HttpContext.Current.Session["year"])));

            if (Convert.ToInt32(IsUpdate) == 1)
               
                sql = string.Format(@"select distinct Applicant_type ,UPPER(Surname+' '+name+' '+Father_Name) Name,a.roll_number,

a.Class_name,a.division 'Std',GR_Number,a.Batch_Code,Form_Number--,studentFeeGroup
from tbladmissionfeemaster a,tblclassmaster c
where a.Acadmic_Year={1} and  a.Acadmic_Year=c.Acadmic_year and 
a.Class_name=c.Class_Name and a.Class_name='{0}' and Applicant_type!='NEW'  and Applicant_type not in(
select distinct Applicant_type from tbladmissionfeemaster where Acadmic_year={3}) and ISNULL(IsCancelled,0)=0 and a.Batch_Code='{2}'--and a.Division='{4}'
order by a.roll_number",

                                                       ClassID, Convert.ToInt32(HttpContext.Current.Session["Year"]), BatchCode, NextAcadmic,Division);


            //Please don't change order by class

            DataTable dt = opration.GetTable4Command(sql);

            DataTable dtSuject = opration.GetTable4Command(string.Format(@"select distinct a.subjectCode 
from tblcoursemaster a,tblstudentMarksDetails b
where a.acadmic_year={1} and a.acadmic_year=b.Acadmic_year and class_name='{0}' and a.Semester in(2,4) and a.Semester=b.Semester
and a.class_name=b.Class_Id", ClassID, Convert.ToInt32(HttpContext.Current.Session["Year"])));

            if (dt.Rows.Count > 0)
            {
                dtadmin.Columns.AddRange(new DataColumn[]{
                 new DataColumn("Sr No"),       new DataColumn("Student Code"),     new DataColumn("Name"),
                 new DataColumn("Roll No"),     new DataColumn("Class"), 
                 new DataColumn("Gr No"),       new DataColumn("Form No")
        });

                DataView dtfilter = new DataView(dt);
                int counts = 0;               
                DataTable dtf = dtfilter.ToTable(true, "Applicant_type", "Name", "Form_Number");
                Int32 Pass = 0, Fail = 0; double Marks = 0;
                foreach (DataRow rows in dt.Rows)
                {
                    dvstudentwise = new DataView(dt, " Applicant_type='" + Convert.ToString(rows["Applicant_type"]) + "' and Batch_Code='" + BatchCode + "' and Class_name='" + ClassID + "' ", "roll_number", DataViewRowState.OriginalRows);
                    DataRow row = dtadmin.NewRow();
                    foreach (DataRow rr in dvstudentwise.ToTable().Rows)
                    {
                        row[0] = ++counts; row[1] = rr["Applicant_type"]; row[2] = rr["Name"];
                        row[3] = rr["roll_number"]; row[4] = rr["Std"]; row[5] = rr["GR_Number"];
                        row[6] = rr["Form_Number"];
                        dtadmin.Rows.Add(row);
                    }
                }


                if (dtadmin.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmin.Rows)
                    {
                        BusinessEntities moti = new BusinessEntities();

                        moti.StudentCode = Convert.ToString(row["Student Code"]);
                        moti.Name = Convert.ToString(row["Name"]);
                        moti.RollNumber = Convert.ToInt32(row["Roll No"]);
                        moti.strClass = Convert.ToString(row["Class"]);
                        moti.GRNumber = Convert.ToString(row["Gr No"]);
                        moti.FormNumber = Convert.ToString(row["Form No"]);                        
                        ilist.Add(moti);
                    }
                }
            }
        }


        catch (Exception)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static List<BusinessEntities> GetToSection(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string returnStr = "a", FormNo = "0", ReceiptNo = "0", RollNo = "0", newBatch = "", Batch = "", standard = "", SqlStatmnt = "", Std = "", Division = "", MaxStudent = "", HiddenMaxStudent = "0";
        OperationClass opration = new OperationClass();
        try
        {

            string NextAcadmic = opration.ExecuteScalar4Command(string.Format(@"select top 1 * from tblcompanymaster 
where CompanyCode > {0}", Convert.ToInt32(HttpContext.Current.Session["year"])));

            string[] Class = { "PLAY GROUP", "NURSERY", "JUNIOR KG", "SENIOR KG", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };

           
            standard = opration.ExecuteScalar4Command(string.Format(@"Select distinct roman_keyword from tblclassmaster where acadmic_year={0} and class_name='{1}'",
              NextAcadmic, classname));

            /* Find index in CLASS */
            var result = Array.IndexOf(Class, standard);

            /* Get Batch of next acadmic year to transfer student */
            if (result <= 3)
                Batch = opration.ExecuteScalar4Command(string.Format(@"select distinct BatchCode from tblclassmaster where BatchCode like 'pre%' and BatchCode not like 'pri' and Acadmic_year={0}", NextAcadmic));
            else if (result >= 4 && result <= 7)
                Batch = opration.ExecuteScalar4Command(string.Format(@"select distinct BatchCode from tblclassmaster where BatchCode like 'pri%' and BatchCode not like 'pre' and Acadmic_year={0}", NextAcadmic));
            else if (result >= 8)
                Batch = opration.ExecuteScalar4Command(string.Format(@"select distinct BatchCode from tblclassmaster where BatchCode like 'sec%' and Acadmic_year={0}", NextAcadmic));
            /* End of Batch */
            /*Batch*/

            newBatch = opration.ExecuteScalar4Command(string.Format(@"Select distinct BatchCode from tblclassmaster where acadmic_year={0} and Roman_Keyword='{1}'",
             NextAcadmic, (Class[result + 1])));

            /* */

            /* Get Standard of next acadmic year to transfer student */
            Std = opration.ExecuteScalar4Command(string.Format(@"Select distinct class_name from tblclassmaster where acadmic_year={0} and Roman_Keyword='{1}'",
              NextAcadmic, (Class[result + 1])));

                    BusinessEntities business = new BusinessEntities();
                    business.GRNEW = newBatch;
                    business.state = Std;
                    ilist.Add(business);

        }
        catch (Exception)
        {
        }
        return ilist;
    }


    [WebMethod]
    public static string InsertStudentTransferDetails(string Code, string Form, string ClassID, string Divisions, string Div, string Std,  string Nextsection, string NextClass)
    {
        string returnStr = "a", FormNo = "0", ReceiptNo = "0", RollNo = "0", newBatch="", Batch = "", standard = "", SqlStatmnt = "", Std12 = "", Division = "", MaxStudent = "", HiddenMaxStudent = "0";
        OperationClass opera = new OperationClass();
        try
        {
            /* Next Acadmic year in which student will be transfer */
            string NextAcadmic = opera.ExecuteScalar4Command(string.Format(@"select top 1 * from tblcompanymaster 
where CompanyCode > {0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            string data1 = Code.Replace(" ", ",");
            string[] splits = data1.Split(',');
            string sreturn = "";
            if (sreturn != "0")
            {
                DataTable dtDivision = opera.GetTable4Command(string.Format(@"select distinct division from tblclassmaster where Class_Name='{1}' and Acadmic_year={0} and division='{2}'", NextAcadmic, Std, Div));
                if (dtDivision.Rows.Count > 0)
                {
                    foreach (string dw in splits)
                    {
                        for (int u = 0; u < dtDivision.Rows.Count; u++)
                        //for (int u = 0; u < dtDivision.Rows.Count; u++)
                        {
                            /* Check maximum number of student in particular standard and division */

                            string P = string.Format(@"if((select count(*) 
from tbladmissionfeemaster where batch_code='{0}' and class_name='{2}'  and division='{3}' and Acadmic_Year={1}  and 
isnull(IsCancelled,0)=0) 
>=(select distinct isnull(hiddenmaxstudent,0) from tblclassmaster where batchcode='{0}' and division='{3}' and class_name='{2}'  and Acadmic_Year={1} )) begin 	
select 1 end else begin select 0 end", Nextsection,
            NextAcadmic, Std, dtDivision.Rows[u]["division"]);
                            MaxStudent = opera.ExecuteScalar4Command(P);

                            /* If maxstudent value is 0 or "" then it will break otherwise it increment the value of s by 1 and check in next division */
                            if (MaxStudent == "0" || MaxStudent == "")
                            {
                                Division = Convert.ToString(dtDivision.Rows[u]["division"]);
                                HiddenMaxStudent = opera.ExecuteScalar4Command(string.Format(@"select ISNULL(MaxStudentPerClas,0) from tblclassmaster where Acadmic_year={0} and Class_Name='{1}' and division='{2}'",
                                    NextAcadmic, Std, Division));
                                break;
                            }
                        }
                        Decimal totalfee = 0, feepaid = 0, Installment = 0;
                        string groupid = "", groupname = "", batchcode = "";
                      
                        //ReceiptNo = opera.ExecuteScalar4Command(string.Format(@"select distinct isnull(max(Receipt_No),0)+1  from tbladmissionfeemaster where Acadmic_Year={0}  ", NextAcadmic));
                        //Moti
                        ReceiptNo = opera.ExecuteScalar4Command(string.Format(@"select distinct 0 from tbladmissionfeemaster "));
                        //Moti
                        RollNo = opera.ExecuteScalar4Command(string.Format(@"select distinct isnull(max(Roll_Number),0)+1  from tbladmissionfeemaster where Acadmic_Year={0} and batch_code='{1}'and Division='{2}' and class_name='{3}'", NextAcadmic, Nextsection, Div, Std));
                        FormNo = opera.ExecuteScalar4Command(string.Format(@"select distinct isnull(max(1),0)+1 from tbladmissionfeemaster where Acadmic_Year={0}", NextAcadmic));
                        #region
                        //Installment = Convert.ToDecimal(opera.ExecuteScalar4Command(string.Format(@"select Total_Fee from tblbatchmaster where batch_for='{0}' and  acadmic_year={1}", Std, NextAcadmic)));
                     
//                        string nextyearamount = string.Format(@"select Admission_Fee,Tution_Fee,Term_FeeI,Term_FeeII,ITLabfee,other_fee,Total_fee,month_fee,
// IDCARD,FormFee,MaterialCharge,Schoolfund,SchoolActivities,Sportsfee,Bookfee,SecurityDeposit from tblbatchmaster 
//  where batchcode='{1}' and Batch_for='{3}' and Acadmic_Year={1} ", ReceiptNo, NextAcadmic, RollNo, dw, Nextsection, Std, Div, FormNo, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]));
//                        string ContactNo = opera.ExecuteScalar4Command(string.Format(@"select case when Self_Moblie_Number='' then Father_Mobile_number when Self_Moblie_Number=0 then Father_Mobile_number else  Self_Moblie_Number end contact_no
//from tblstudentmaster where student_code='{0}'", dw));
//                        SqlStatmnt = string.Format(@"if not exists(select * from tbladmissionfeemaster where Acadmic_Year={1}  and 
//isnull(iscancelled,0)=0 and applicant_type='{3}') 
//begin
//INSERT INTO tbladmissionfeemaster
//(Receipt_No,Acadmic_Year,Roll_Number ,Applicant_type ,Surname ,Name,Father_Name,Batch_Code ,
//Class_name,Division,GR_Number,Form_Number,Box_File_No,Total_Fee,Discount_Fee,Net_Fee ,
//Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,Due_Date ,Bank_Name,Branch,Created_On ,
//Created_By,Modified_On,Modified_By,Ispending,imagepath,image,IsIssueCard,IsTransfer,
//IsCancelled,refund_voucher_No,Refund_amount,Admission_Date,Addmission_Fee,formfee,Tuition_Fees,Term_Fee_I ,
//Term_Fee_II,SchoolActivities,Sportsfee,Bookfee,ITLabfee,Other_Fee,No_Month_Fees,Schoolfund ,
//Book_fee,Book_type,noofbookset,uniform_fee ,noofuniformset,uniform_type,Admission_type,Ispassed,
//IsRenewed,IsUpdated,Isdiscount,Discount_Month,Discount_type,size,ITLabfee1,month_fee ,
//MaterialCharge,IDCard,TrustDiscount,penalty_amount,noofcomputermonth,Isbounced,Exam,Contact_no/*,studentFeeGroup*/)
//VALUES
//({0},{1},{2},'{3}','','','','{4}','{5}','{6}','','{7}',0,0,0,0,
//0,0,'','','','','',GetDate(),{8},null,null,1,'','',0,0,
//0,'0',0,GetDate(),0,0,0,0,0,0,0,0,0,0,0,0,0,'0',1,0,'0','0','RENEW',1,
//1,0,0,0,0,'0',0,0,0,0,0,0,0,0,0,'{10}')
//select 100 end else begin select -2 end", ReceiptNo, NextAcadmic, RollNo, dw, Nextsection, Std, Div, FormNo,
                        //    Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]), ContactNo);
                        #endregion
                        //start moti
                        string nextyearamount = string.Format(@"select Admission_Fee,Tution_Fee,Term_FeeI,Term_FeeII,ITLabfee,other_fee,Total_fee,month_fee,
 IDCARD,FormFee,MaterialCharge,Schoolfund,SchoolActivities,Sportsfee,Bookfee,SecurityDeposit from tblbatchmaster 
  where batchcode='{1}' and Batch_for='{3}' and Acadmic_Year={1}", ReceiptNo, NextAcadmic, RollNo, dw, Nextsection, Std, Division, FormNo, Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]));

                        string ContactNo = opera.ExecuteScalar4Command(string.Format(@"select case when Self_Moblie_Number='' then Father_Mobile_number when Self_Moblie_Number=0 then Father_Mobile_number else  Self_Moblie_Number end contact_no
from tblstudentmaster where student_code='{0}'", dw));
                        SqlStatmnt = string.Format(@"if not exists(select * from tbladmissionfeemaster where Acadmic_Year={1}  and 
isnull(iscancelled,0)=0 and applicant_type='{3}') 
begin
INSERT INTO tbladmissionfeemaster
(Receipt_No,Acadmic_Year,Roll_Number ,Applicant_type ,Surname ,Name,Father_Name,Batch_Code ,
Class_name,Division,GR_Number,Form_Number,Box_File_No,Total_Fee,Discount_Fee,Net_Fee ,
Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,Due_Date ,Bank_Name,Branch,Created_On ,
Created_By,Modified_On,Modified_By,Ispending,imagepath,image,IsIssueCard,IsTransfer,
IsCancelled,refund_voucher_No,Refund_amount,Admission_Date,Addmission_Fee,formfee,Tuition_Fees,Term_Fee_I ,
Term_Fee_II,SchoolActivities,Sportsfee,Bookfee,ITLabfee,Other_Fee,No_Month_Fees,Schoolfund ,
Book_fee,Book_type,noofbookset,uniform_fee ,noofuniformset,uniform_type,Admission_type,Ispassed,
IsRenewed,IsUpdated,Isdiscount,Discount_Month,Discount_type,size,ITLabfee1,month_fee ,
MaterialCharge,IDCard,TrustDiscount,penalty_amount,noofcomputermonth,Isbounced,Exam,Contact_no)
VALUES
({0},{1},{2},'{3}','','','','{4}','{5}','{6}','','{7}',0,0,0,0,
0,0,'','','','','',GetDate(),{8},null,null,1,'','',0,0,
0,'0',0,GetDate(),0,0,0,0,0,0,0,0,0,0,0,0,0,'0',1,0,'0','0','RENEW',1,
1,0,0,0,0,'0',0,0,0,0,0,0,0,0,0,'{10}')
select 100 end else begin select -2 end", ReceiptNo, NextAcadmic, RollNo, dw, Nextsection, Std, Division, FormNo,
Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["year"]), ContactNo);
                        //end

                        

                        



                        returnStr = opera.ExecuteScalar4Command(SqlStatmnt);

                        if (returnStr == "100")
                        {
                            #region
                            //                            opera.ExecuteScalar4Command(string.Format(@"update tblclassmaster set MaxStudentPerClas=ISNULL(MaxStudentPerClas,0)-1 where Acadmic_year={0} and Class_Name='{1}' and division='{2}'",
//                           NextAcadmic, Std, Division));


//                            opera.ExecuteScalar4Command(string.Format(@"UPDATE t1
//        SET t1.Name = t2.Name, t1.Surname = t2.Surname, t1.Father_Name = t2.Father_Name,
//t1.GR_Number = t2.GR_Number,t1.imagepath =convert(VARBINARY(MAX),t2.imagepath),t1.admissiondate=t2.admissiondate,
//t1.Form_Number=t2.Form_Number,t1.SchoolActivities=t3.SchoolActivities,t1.Sportsfee=t3.Sportsfee,   
//t1.MaterialCharge=t3.MaterialCharge,t1.IDCard=t3.IDCard,t1.Email_id=t2.Email_id,
//Total_Fee=(t3.Total_Fee),
//Net_Fee={3},
//t1.Addmission_Fee=t3.Admission_Fee,
//t1.Tuition_Fees=t3.Tution_Fee,
//t1.Term_Fee_I=t3.Term_FeeI,
//t1.Term_Fee_II=t3.Term_FeeII,
//t1.ITLabfee=t3.ITLabfee,
//t1.Other_Fee=t3.Other_Fee,
//t1.No_Month_Fees=12,
//t1.month_fee=t3.month_fee,
//t1.Noofcomputermonth=t3.Noofcomputermonth,
//t1.Balance_fee=(t3.Total_Fee)
//                    FROM tbladmissionfeemaster t1
//                    INNER JOIN
//                    tbladmissionfeemaster t2
//                    ON t1.Applicant_type = t2.Applicant_type 
//                    INNER JOIN
//                    tblbatchmaster t3
//                    ON t3.Acadmic_Year=t1.Acadmic_Year and t1.Class_name=t3.Batch_for
//                    where  t1.Class_name=t3.Batch_for and  t1.Acadmic_Year=t3.Acadmic_Year and t1.Acadmic_Year={0} and t2.Applicant_type='{1}' and t2.acadmic_year={2} ", NextAcadmic, dw, Convert.ToInt32(HttpContext.Current.Session["Year"]), Installment));




//                            DataTable dtDetails = opera.GetTable4Command(string.Format(@"select distinct Applicant_type,Receipt_No,Roll_Number,a.Division,Roman_Keyword+'/'+a.Division 'Std',upper(LTRIM(RTRIM(Surname))) 
//+' '+upper(LTRIM(RTRIM(Name)))+' '+upper(LTRIM(RTRIM(Father_Name))) 'Name',Total_Fee ,Net_Fee,Fee_Paid  from tbladmissionfeemaster a, tblclassmaster b 
//where a.Acadmic_Year={0} and a.Class_name='{1}' and a.Acadmic_Year=b.Acadmic_year and a.Class_name=b.Class_Name
                            //order by Roll_Number,a.Division", NextAcadmic, Std));

                            #endregion
                            //moti start
                            opera.ExecuteScalar4Command(string.Format(@"update tblclassmaster set MaxStudentPerClas=ISNULL(MaxStudentPerClas,0)-1 where Acadmic_year={0} and Class_Name='{1}' and division='{2}'",
                       NextAcadmic, Std, Division));
                            opera.ExecuteScalar4Command(string.Format(@"UPDATE t1
        SET t1.Name = t2.Name, t1.Surname = t2.Surname, t1.Father_Name = t2.Father_Name,t1.GR_Number 
        = t2.GR_Number,t1.Mother_Name=t2.Mother_Name,t1.imagepath = t2.imagepath,t1.Admission_Date=t2.Admission_Date,
t1.Form_Number=t2.Form_Number,t1.SchoolActivities=t3.SchoolActivities,t1.Sportsfee=t3.Sportsfee,
            t1.MaterialCharge=t3.MaterialCharge,t1.IDCard=t3.IDCard,
           Total_Fee=(t3.Total_Fee + isnull(t3.RenewAdmission_Fee,0))-(isnull(t3.Admission_Fee,0)+isnull(t3.formfee,0)+	isnull(t3.Schoolfund,0)),
 Net_Fee=(isnull(t3.SchoolActivities,0)+isnull(t3.Sportsfee,0)+isnull(t3.Other_Fee,0)  +
isnull(t3.MaterialCharge,0) +isnull(t3.IDCard,0) + isnull(t3.RenewAdmission_Fee,0)),
Balance_fee=(isnull(t3.SchoolActivities,0)+isnull(t3.Sportsfee,0)+isnull(t3.Other_Fee,0)  +
isnull(t3.MaterialCharge,0) +isnull(t3.IDCard,0) + isnull(t3.RenewAdmission_Fee,0))


                    FROM tbladmissionfeemaster t1
                    INNER JOIN
                    tbladmissionfeemaster t2
                    ON t1.Applicant_type = t2.Applicant_type 
                    INNER JOIN
                    tblbatchmaster t3
                    ON t3.Acadmic_Year=t1.Acadmic_Year and t1.Class_name=t3.Batch_for
                    where  t1.Class_name=t3.Batch_for and  t1.Acadmic_Year=t3.Acadmic_Year and t1.Acadmic_Year={0} and t2.Applicant_type='{1}' and t2.acadmic_year={2}", NextAcadmic, dw, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                            DataTable dtDetails = opera.GetTable4Command(string.Format(@"select distinct Applicant_type,Receipt_No,Roll_Number,a.Division,Roman_Keyword+'/'+a.Division 'Std',upper(LTRIM(RTRIM(Surname))) 
+' '+upper(LTRIM(RTRIM(Name)))+' '+upper(LTRIM(RTRIM(Father_Name))) 'Name',Total_Fee ,Net_Fee,Fee_Paid  from tbladmissionfeemaster a, tblclassmaster b 
where a.Acadmic_Year={0} and a.Class_name='{1}' and a.Acadmic_Year=b.Acadmic_year and a.Class_name=b.Class_Name
order by Roll_Number,a.Division", NextAcadmic, Std));
                            HttpContext.Current.Session["dt"] = dtDetails;


                        }
                    }
                }
            }
            else
            {
                returnStr = "-10";
            }

        }
        catch (Exception ex)
        { }
        return returnStr;
    }


    [WebMethod]
    public static string CreateStudentTransferListinHtml()
    {
        string strmsg = "Error";
        try
        {
            OperationClass operation = new OperationClass();
            DataTable dta = (DataTable)HttpContext.Current.Session["dt"];
         operation.CreateHTMLFileStudentTransfer(dta, "StudentClassTransfer");
        }
        catch (Exception es)
        {

        }
        return strmsg;
    }

    [WebMethod]
    public static string GetCategory(string batchcode, string classname, string Div,string id)
    {
        string strResult = "";
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string NextAcadmic = operation.ExecuteScalar4Command(string.Format(@"select top 1 * from tblcompanymaster 
where CompanyCode > {0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
       
        DataTable dtDivision = operation.GetTable4Command(string.Format(@"select distinct division from tblclassmaster where Class_Name='{1}' and Acadmic_year={0} and division !='{2}'", NextAcadmic, classname, Div));
        strResult = operation.ConvertDataTableTojSonString(dtDivision);

        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetCategory12(string batchcode, string classname, string Div, string id)
    {
        string strResult = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string NextAcadmic = operation.ExecuteScalar4Command(string.Format(@"select top 1 * from tblcompanymaster 
where CompanyCode > {0}", Convert.ToInt32(HttpContext.Current.Session["year"])));

        DataTable dtDivision = operation.GetTable4Command(string.Format(@"select distinct groupname  from tblFeeGroupMaster where -- groupname !='{2}' and 
groupname in (select feegroup from tblbatchmaster where Batch_for='{1}' and acadmic_year='{0}')",
                    NextAcadmic, classname, Div));
        if (dtDivision.Rows.Count > 0)
        {
            foreach (DataRow row in dtDivision.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.GRNEW = Convert.ToString(row["groupname"]); ;
                ilist.Add(business);
            }
        }

        return ilist;
    }



    [WebMethod]
    public static List<BusinessEntities> GetCategory1(string batchcode, string classname, string Div, string id)
    {
        string strResult = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string NextAcadmic = operation.ExecuteScalar4Command(string.Format(@"select top 1 * from tblcompanymaster 
where CompanyCode > {0}", Convert.ToInt32(HttpContext.Current.Session["year"])));

        DataTable dtDivision = operation.GetTable4Command(string.Format(@"select distinct groupname  from tblFeeGroupMaster where -- groupname !='{2}' and 
groupname in (select feegroup from tblbatchmaster where Batch_for='{1}' and acadmic_year='{0}')",
                    NextAcadmic, classname, Div));
        if (dtDivision.Rows.Count > 0)
        {
            foreach (DataRow row in dtDivision.Rows)
            {
                BusinessEntities business = new BusinessEntities();
                business.GRNEW = Convert.ToString(row["groupname"]); ;
                ilist.Add(business);
            }
        }
        return ilist;
    }
}