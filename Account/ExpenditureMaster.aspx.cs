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

public partial class Account_ExpenditureMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }
    }
    //insert company details
    [WebMethod]
    public static string InsertupdateExpenditureDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            if (ilist[3] == "")
            {
                ilist[3] = "0.00";
            }

            if (ilist[7] == "")
            {
                ilist[7] = "0.00";
            }

            if (ilist[9] == "")
            {
                ilist[9] = "0.00";
            }
            string insertstatement = "";
            if (ilist[4] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblExpenditureMaster where lower(rtrim(ltrim(Expenditure_Name)))=lower(rtrim(ltrim('{0}')))   and lower(rtrim(ltrim(AccountHolder)))=lower(rtrim(ltrim('{10}')))) begin insert into tblExpenditureMaster 
                        (Expenditure_Name,Is_Cancel_Expenditure,Acadamic_Year,Created_On,Created_By,Listofexpense,Amount,Ischecked,GST,IsTDSChecked,TDS_Rate,AccountHolder,OpeningDate,AccountHolderName)
                    values( 
                    '{0}',{1},{2},GETDATE(),
                    '{3}','{4}','{5}',{6},{7},{8},{9},'{10}','{11}','{12}'   
                        ) select 100 end else begin select 150 end ", ilist[0].ToUpper(), ilist[1], Convert.ToInt32(HttpContext.Current.Session["Year"]), HttpContext.Current.Session["UserID"], ilist[2], ilist[3], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblExpenditureMaster where Expenditure_Code={2}) 
    begin update tblExpenditureMaster  
    set Expenditure_Name = '{0}' , Is_Cancel_Expenditure={1},Modified_On= GETDATE(),
                                    Modified_By= {6},Listofexpense='{4}',Amount='{5}',Ischecked={7},GST={8},IsTDSChecked={9},TDS_Rate={10},AccountHolder='{11}',OpeningDate='{12}'
                                    where Expenditure_Code={2} select 50 end else begin select 150 end ", ilist[0], ilist[1], ilist[5], ilist[4], ilist[2], ilist[3], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],ilist[11]);

            }
            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }
    [WebMethod]
    public static List<BusinessEntities> GetExistingAccountHolder( string AccountHolderName)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select Expenditure_Code, Expenditure_Name,Is_Cancel_Expenditure,Listofexpense,Amount ,Ischecked,isnull(GST,00.00) as GST
,IsTDSChecked,isnull(TDS_Rate,00.00) as TDS_Rate from tblExpenditureMaster where AccountHolder='{0}' and Acadamic_Year={1} order by Expenditure_Code", AccountHolderName, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Expenditure_Code"]);
                    bussiness.Name = Convert.ToString(row["Expenditure_Name"]).ToUpper();
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Expenditure"]);
                    bussiness.Name1 = Convert.ToString(row["Listofexpense"]).ToUpper();
                    bussiness.Address = Convert.ToString(row["Amount"]);

                    bussiness.FatherMail = Convert.ToString(row["Ischecked"]);
                    bussiness.totalcardAmount = Convert.ToDecimal(row["GST"]);

                    bussiness.Thursday = Convert.ToString(row["IsTDSChecked"]);
                    bussiness.totalbounce = Convert.ToDecimal(row["TDS_Rate"]);


                    // bussiness.CollgCode = Convert.ToString(row["colgcode"]);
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
    public static List<BusinessEntities> GetExistingExpenditureDetails(int Expenditure_Code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"
select * from tblExpenditureMaster a, tbl_PettyCashEntry b where Expenditure_Code={0}
and a.Acadamic_Year={1} and a.Acadamic_Year=b.Acadamic_Year and b.PettyCashType=a.AccountHolderName", Expenditure_Code, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["Expenditure_Code"]);
                    bussiness.Name = Convert.ToString(row["Expenditure_Name"]).ToUpper();
                    bussiness.ISBN = Convert.ToString(row["Is_Cancel_Expenditure"]);

                    bussiness.NoteBookName = Convert.ToString(row["AccountHolder"]);

                    bussiness.Name1 = Convert.ToString(row["Listofexpense"]).ToUpper();
                    bussiness.Amount= Convert.ToDecimal(row["Amount"]);
                    bussiness.FatherMail = Convert.ToString(row["Ischecked"]);
                    bussiness.totalcardAmount = Convert.ToDecimal(row["GST"]);

                    bussiness.Thursday = Convert.ToString(row["IsTDSChecked"]);
                    bussiness.totalbounce = Convert.ToDecimal(row["TDS_Rate"]);
                    bussiness.AccountType = Convert.ToString(row["PettyCashType"]);
                    bussiness.AccountNo = Convert.ToString(row["OpeningDate"]);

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
    public static List<BusinessEntities> GetExistingBatchDetailsDelete(string BatchCode, Int32 Class)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

            string sql = string.Format(@" select Batch_ID,BatchCode,Batch_for,Stream,Class,Divison,Class_Group,Last_Roll_No,Max_student_Class,Subjects,
 Admission_Fee,Tution_Fee,Term_Fee,Examination_Fee,Gymkhana_Fee,
 ID_Card_Fee,Library_Fee,Computer_Science_Fee,Total_Fee,Acadmic_Year,
 Created_On,Created_By,isnull(Stationary_Charges,0) Stationary_Charges,isnull(Student_Aid_Fund,0) Student_Aid_Fund,
 isnull(Other_Fee,0) Other_Fee, isnull(Laboratory_Deposit,0) Laboratory_Deposit,
 isnull(Laboratory_Fees,0) Laboratory_Fees,isnull(Periodical_Test_Fees,0) Periodical_Test_Fees,
 isnull(Students_Insurance,0) Students_Insurance,isnull(Magazine,0) Magazine,
 isnull(Group_Insurance,0) Group_Insurance,Current_Strength
 from tblbatchmaster where lower(ltrim(rtrim(BatchCode)))=lower(ltrim(rtrim('{0}'))) and Acadmic_Year={1}", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.Stream = Convert.ToString(row["Stream"]);
                    bussiness.Class = Convert.ToInt32(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Divison"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Divison"]).ToUpper();
                    bussiness.ClassGroup = Convert.ToString(row["Class_Group"]);
                    bussiness.LastRollNumber = Convert.ToInt32(row["Last_Roll_No"]);
                    bussiness.MaxstudentClass = Convert.ToInt32(row["Max_student_Class"]);
                    bussiness.Subject = Convert.ToString(row["Subjects"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Subjects"]);

                    if (Class < 13)
                    {
                        bussiness.AdmissionFee = Convert.ToDecimal(row["Admission_Fee"]);
                        bussiness.TutionFee = Convert.ToDecimal(row["Tution_Fee"]);
                        bussiness.TermFee = Convert.ToDecimal(row["Term_Fee"]);
                        bussiness.ExaminationFee = Convert.ToDecimal(row["Examination_Fee"]);
                        bussiness.GymkhanaFee = Convert.ToDecimal(row["Gymkhana_Fee"]);
                        bussiness.IDCardFee = Convert.ToDecimal(row["ID_Card_Fee"]);

                        bussiness.ITFee = Convert.ToDecimal(row["Stationary_Charges"]);
                        bussiness.LibraryFee = Convert.ToDecimal(row["Library_Fee"]);
                        bussiness.SceinceFee = Convert.ToDecimal(row["Student_Aid_Fund"]);
                        bussiness.ComputerFee = Convert.ToDecimal(row["Computer_Science_Fee"]);
                        bussiness.ElectronicFee = Convert.ToDecimal(row["Other_Fee"]);

                        bussiness.NetFee = Convert.ToDecimal(row["Laboratory_Deposit"]);
                        bussiness.PaidFee = Convert.ToDecimal(row["Laboratory_Fees"]);
                        bussiness.BalanceFee = Convert.ToDecimal(row["Periodical_Test_Fees"]);
                        bussiness.TotalFeeNEW = Convert.ToDecimal(row["Students_Insurance"]);
                        bussiness.PaidFeeNEW = Convert.ToDecimal(row["Magazine"]);
                        bussiness.BalanceFeeNEW = Convert.ToDecimal(row["Group_Insurance"]);


                        bussiness.CurrentStrength = Convert.ToInt32(Convert.ToString(row["Current_Strength"]) == "" ? "0" : Convert.ToString(row["Current_Strength"]));
                        bussiness.TotalFee = Convert.ToDecimal(row["Total_Fee"]);
                        bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);

                    }
                    Int32 RollNumber = 0;

                    string[] parmaName = { "@Batch_Id", "@Year" };
                    object[] parmValue = { bussiness.ID, bussiness.Year };
                    RollNumber = opration.ExecuteScalar("ddc_RolledBackOrders", parmaName, parmValue);


                    if (RollNumber == 0)
                        RollNumber = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"if((select count(*) from tbladmissionfeemaster where batch_id={0}  and Acadmic_Year={1})=0) begin 	select isnull(Last_Roll_No,0)+1 from tblbatchmaster where batch_id={0} and Acadmic_Year={1} end else begin  select max(isnull(roll_number,0)+1) from tbladmissionfeemaster where batch_id={0} and Acadmic_Year={1} end", bussiness.ID, Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    bussiness.RollNumber = RollNumber;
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
    public static List<BusinessEntities> GetExistingBatchDetailsOnEnter(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select * from tblbatchmaster where lower(ltrim(rtrim(BatchCode))) like lower(ltrim(rtrim('{0}%'))) and Acadmic_Year={1}", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.Stream = Convert.ToString(row["Stream"]);
                    bussiness.Class = Convert.ToInt32(row["Class"]);
                    bussiness.Division = Convert.ToString(row["Divison"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Divison"]).ToUpper();
                    bussiness.ClassGroup = Convert.ToString(row["Class_Group"]);
                    bussiness.LastRollNumber = Convert.ToInt32(row["Last_Roll_No"]);
                    bussiness.MaxstudentClass = Convert.ToInt32(row["Max_student_Class"]);
                    bussiness.Subject = Convert.ToString(row["Subjects"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Subjects"]);
                    bussiness.AdmissionFee = Convert.ToDecimal(row["Admission_Fee"]);
                    bussiness.TutionFee = Convert.ToDecimal(row["Tution_Fee"]);
                    bussiness.TermFee = Convert.ToDecimal(row["Term_Fee"]);
                    bussiness.ExaminationFee = Convert.ToDecimal(row["Examination_Fee"]);
                    bussiness.GymkhanaFee = Convert.ToDecimal(row["Gymkhana_Fee"]);
                    bussiness.IDCardFee = Convert.ToDecimal(row["ID_Card_Fee"]);
                    bussiness.ITFee = Convert.ToDecimal(row["IT_Fee"]);
                    bussiness.LibraryFee = Convert.ToDecimal(row["Library_Fee"]);
                    bussiness.SceinceFee = Convert.ToDecimal(row["Science_Lab_Fee"]);
                    bussiness.ComputerFee = Convert.ToDecimal(row["Computer_Science_Fee"]);
                    bussiness.ElectronicFee = Convert.ToDecimal(row["Electronic_Fee"]);
                    bussiness.CurrentStrength = Convert.ToInt32(Convert.ToString(row["Current_Strength"]) == "" ? "0" : Convert.ToString(row["Current_Strength"]));

                    bussiness.TotalFee = Convert.ToDecimal(row["Total_Fee"]);
                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);
                    bussiness.ChequeDate = Convert.ToString(row["StartDate"]) == "NULL" ? "" : Convert.ToString(row["StartDate"]);
                    bussiness.FilledDate = Convert.ToString(row["EndDate"]) == "NULL" ? "" : Convert.ToString(row["EndDate"]);

                    //commented on 21/05/2013
                    //get rollnumber
                    //Int32 RollNumber = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"if((select count(*) from tbladmissionfeemaster where batch_id={0}  and Acadmic_Year={1})=0) begin 	select isnull(Last_Roll_No,0)+1 from tblbatchmaster where batch_id={0} and Acadmic_Year={1} end else begin  select max(isnull(roll_number,0)+1) from tbladmissionfeemaster where batch_id={0} and Acadmic_Year={1} end", bussiness.ID, Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    Int32 RollNumber = 0;
                    //if roll number missing then take that missing roll number
                    //                    RollNumber = Convert.ToInt32(opration.ExecuteScalar4Command(
                    //                    string.Format(@"select l.Roll_Number + 1 as start
                    //from tbladmissionfeemaster as l
                    //  left outer join tbladmissionfeemaster as r on l.Roll_Number + 1 = r.Roll_Number
                    //where r.Roll_Number is null and r.batch_id={0} and r.Acadmic_Year={1}", bussiness.ID, bussiness.Year)) == "" ? "0" : opration.ExecuteScalar4Command(
                    //                    string.Format(@"select l.Roll_Number + 1 as start
                    //from tbladmissionfeemaster as l
                    //  left outer join tbladmissionfeemaster as r on l.Roll_Number + 1 = r.Roll_Number
                    //where r.Roll_Number is null and r.batch_id={0} and r.Acadmic_Year={1} and r.IsCancelled=0", bussiness.ID, bussiness.Year)));

                    DataTable dtRollNumber = opration.GetTable4Command(
                                       string.Format(@"WITH tempory(roll_number)
                            as(
                            SELECT  *
                            FROM    (select Roll_Number as N from tbladmissionfeemaster where batch_id={0} and acadmic_year={1}) t
                            where   N not in (
                            SELECT  Roll_Number  from tbladmissionfeemaster where batch_id={0} and isnull(IsCancelled,0)=0 and acadmic_year={1}
    	                            )

                            union all

                            select l.Roll_Number + 1 as start
                            from tbladmissionfeemaster as l
                              left outer join tbladmissionfeemaster as r on l.Roll_Number + 1 = r.Roll_Number
                            where r.Roll_Number is null and r.batch_id={0} and r.Acadmic_Year={1}
                            )

                            select * from tempory order by roll_number asc", bussiness.ID, bussiness.Year));

                    if (dtRollNumber != null)
                        if (dtRollNumber.Rows.Count > 0)
                            RollNumber = Convert.ToInt32(Convert.ToString(dtRollNumber.Rows[0][0]) == "" ? "0" : dtRollNumber.Rows[0][0]);
                    //if no missing roll number found then take max roll number
                    if (RollNumber == 0)
                        RollNumber = Convert.ToInt32(opration.ExecuteScalar4Command(string.Format(@"if((select count(*) from tbladmissionfeemaster where batch_id={0}  and Acadmic_Year={1})=0) begin 	select isnull(Last_Roll_No,0)+1 from tblbatchmaster where batch_id={0} and Acadmic_Year={1} end else begin  select max(isnull(roll_number,0)+1) from tbladmissionfeemaster where batch_id={0} and Acadmic_Year={1} end", bussiness.ID, Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    bussiness.RollNumber = RollNumber;//Convert.ToInt32(opration.ExecuteScalar4Command(string.Format("select isnull(count(Roll_Number),0)+1 from tbladmissionfeemaster where Batch_ID={0}", bussiness.ID)));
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
    public static string Getsection()
    {
        string strResult = string.Empty;
        OperationClass operation = new OperationClass();
        System.Data.DataTable dt = new System.Data.DataTable();
        string qry = string.Format(@"select  AccountHolderName,PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0}  order by id ASC;", Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = operation.GetTable4Command(qry);
        strResult = operation.ConvertDataTableTojSonString(dt);

        return strResult;




    }



}
