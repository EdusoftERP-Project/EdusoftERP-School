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
using System.Windows.Forms;

public partial class Entry_EntryPage : System.Web.UI.Page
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
    public static string ImagePath(string studentcode)
    {
        string strresult = "";
        OperationClass operation = new OperationClass();
        try
        {
            string previous = operation.ExecuteScalar4Command(string.Format(@"select  max(companycode) from tblcompanymaster 
		                                    where companycode <(select   max(companycode) from tblcompanymaster)"));
            strresult = operation.ExecuteScalar4Command(string.Format("Select ImagePath from tbladmissionfeemaster where applicant_type='{0}' and acadmic_year={1} ", studentcode, previous));

        }
        catch (Exception ed)
        {
            ed.Message.ToString();
        }
        return strresult;
    }





    [WebMethod]
    public static List<BusinessEntities> GetStudentArrearsdata(string student)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            decimal discountfee = 0, calculatefee = 0;
            string current = opration.ExecuteScalar4Command(string.Format(@"select top 1 companycode from tblcompanymaster order by companycode desc"));
            string previous = opration.ExecuteScalar4Command(string.Format(@"select  max(companycode) from tblcompanymaster 
		                                    where companycode <(select   max(companycode) from tblcompanymaster)"));

            string selectstatment = string.Format(@"select distinct Applicant_type,isnull(TrustDiscount,0) TrustDiscount,ISNULL(c.Total_Fee,0) addtotal,
ISNULL(Discount_Fee,0) Discount_Fee,(ISNULL(Fee_Paid,0) - ISNULL(a.uniform_fee,0)-ISNULL(a.Book_fee,0)) Paidfee,
(select ISNULL(SUM(Receipt_Amount),0) - ISNULL(SUM(b.Penalty_amount),0) from tblfeemaster 
where Acadmic_Year={1} and Applicant_No={0}) receiptamount 
from tbladmissionfeemaster a, tblfeemaster b, tblbatchmaster c
where a.Class_name=b.Class_ID and c.Batch_for=a.Class_name and a.Division=b.Division and a.Acadmic_Year=b.Acadmic_Year
and a.Acadmic_Year=c.Acadmic_Year and Fee_Type in(3,4,9,12) and ISNULL(b.IsBounced,0)=0 and 
a.Acadmic_Year={1}  and Applicant_type='{0}' 
group by Applicant_type,TrustDiscount,c.Total_Fee,Discount_Fee,Fee_Paid,a.uniform_fee,a.Book_fee", student, previous, current);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.RollNumber = Convert.ToInt32(rows["TrustDiscount"]);
                    business.TotalBatchFee = Convert.ToDecimal(Convert.ToDecimal(rows["Paidfee"]) + Convert.ToDecimal(rows["receiptamount"]));
                    calculatefee = business.TotalBatchFee;

                    if (Convert.ToInt32(rows["TrustDiscount"]) == 1 && Convert.ToDecimal(rows["Discount_Fee"]) > 0)
                        discountfee = Convert.ToDecimal(rows["Discount_Fee"]);

                    else if (Convert.ToInt32(rows["TrustDiscount"]) == 2 && Convert.ToDecimal(rows["Discount_Fee"]) > 0)
                        discountfee = (Convert.ToDecimal(rows["Discount_Fee"]) / 100) * (Convert.ToDecimal(rows["addtotal"]));

                    business.PaidFee = Convert.ToDecimal(Convert.ToDecimal(calculatefee) + discountfee);
                    business.Arrears = Convert.ToDecimal(rows["addtotal"]) - Convert.ToDecimal(business.PaidFee);

                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static string CheckDuplicateName(List<string> ilist)
    {
        string str = "", strresult = "", condition = "";
        OperationClass operation = new OperationClass();
        try
        {
            if (Convert.ToString(ilist[0]) != "")
            {
                condition = " surname like '%" + ilist[0] + "%' ";
            }
            if (Convert.ToString(ilist[1]) != "")
            {
                if (condition != "")
                {
                    condition += "and ";
                }
                condition += " name like '%" + ilist[1] + "%' ";
            }
            if (Convert.ToString(ilist[2]) != "")
            {
                if (condition != "")
                {
                    condition += "and ";
                }
                condition += " Father_Name like '%" + ilist[2] + "%' ";
            }
            str = string.Format(@"if exists(Select * from tbladmissionfeemaster where {0} and Acadmic_year={1}) select 100 else begin select 200 end", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            strresult = operation.ExecuteScalar4Command(str);
        }
        catch (Exception edf)
        {

        }
        return strresult;
    }


    [WebMethod]
    public static string InsertupdateAdmissionForm(List<string> ilist)
    {
        string strResult = "Error", admision_type = "", find_Duplicate_stdCode = "", find_Duplicate_form_number = "", check_renew = "0";
        string sqlDuplicate_chk_formno = "", sqlDuplicate_chk_stdcode = "", find_Duplicate_rcpt = "", sqlDuplicate_chk_rcpt = "", MaxStudent = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            admision_type = ilist[0].ToUpper().Trim() == "NEW" ? "NEW" : "RENEW";
            if (admision_type.ToUpper() == "NEW")
                check_renew = "0";
            if (admision_type.ToUpper() == "RENEW")
                check_renew = "1";
            ilist[0] = ilist[0].ToUpper().Replace("'", "''").Trim();
            ilist[1] = ilist[1].ToUpper().Replace("'", "''").Trim();
            ilist[2] = ilist[2].ToUpper().Replace("'", "''").Trim();
            ilist[3] = ilist[3].ToUpper().Replace("'", "''").Trim();
            ilist[4] = ilist[4].ToUpper().Replace("'", "''").Trim();
            ilist[5] = ilist[5] == "" ? "0" : ilist[5].ToLower() == "null" ? "0" : ilist[5] == null ? "0" : ilist[5];
            ilist[11] = ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11] == null ? "0" : ilist[11];
            ilist[12] = ilist[12] == "null" ? "0" : ilist[12] == "" ? "0" : ilist[12] == null ? "0" : ilist[12];
            //ilist[13] = ilist[13] == "null" ? "0" : ilist[13] == "" ? "0" : ilist[13] == null ? "0" : ilist[13];
            //ilist[14] = ilist[14] == "null" ? "0" : ilist[14] == "" ? "0" : ilist[14] == null ? "0" : ilist[14];
            ilist[15] = ilist[15].ToUpper() == "NULL" ? "" : ilist[15] == null ? "" : ilist[15];
            ilist[16] = ilist[16].ToUpper() == "NULL" ? "" : ilist[16] == null ? "" : ilist[16];
            ilist[22] = ilist[22].ToUpper() == "NULL" ? "../Images/Student/NoPhoto.jpg" : ilist[22] == "" ? "../Images/Student/NoPhoto.jpg" : ilist[22] == null ? "../Images/Student/NoPhoto.jpg" : ilist[22];
            ilist[34] = ilist[34] == "" ? "0" : ilist[34].ToUpper() == "NULL" ? "0" : ilist[34] == "0.00" ? "0" : ilist[34] == ".00" ? "0" : ilist[34];//BOOKFEE
            ilist[37] = ilist[37] == "" ? "0" : ilist[37].ToUpper() == "NULL" ? "0" : ilist[37] == "0.00" ? "0" : ilist[37] == ".00" ? "0" : ilist[37];//BOOKFEE
            ilist[40] = ilist[40] == "null" ? "0" : ilist[40] == "" ? "0" : ilist[40] == null ? "0" : ilist[40];
            if (ilist[54] != "null" && ilist[54] != "" && ilist[54] != null)
            {
                ilist[10] = Convert.ToDecimal(Convert.ToDecimal(ilist[10]) - Convert.ToDecimal(ilist[54])).ToString();
                ilist[9] = Convert.ToDecimal(Convert.ToDecimal(ilist[9]) - Convert.ToDecimal(ilist[54])).ToString();
            }
                #region
            DateTime date = new DateTime();
            if (ilist[14] != "null" && ilist[14] != "" && ilist[14] != "dd/MM/yyyy" && ilist[14] != null)
            {
                date = DateTime.ParseExact(ilist[14], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[14] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[14] = null;
            }
            if (ilist[13] != "null" && ilist[13] != "" && ilist[13] != "dd/MM/yyyy" && ilist[13] != null)
            {
                date = DateTime.ParseExact(ilist[13], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[13] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[13] = null;
            }

            if (ilist[23] != "null" && ilist[23] != "" && ilist[23] != "dd/MM/yyyy" && ilist[23] != null)
            {
                date = DateTime.ParseExact(ilist[23], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[23] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[23] = null;
            }
            if (ilist[20] != "null" && ilist[20] != "" && ilist[20] != "dd/MM/yyyy" && ilist[20] != null)
            {
                date = DateTime.ParseExact(ilist[20], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[20] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[20] = null;
            }
            #endregion

            Int32 ReceiptNo = 0;
            Int32 Ispending = Convert.ToInt32(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11] == "0.00" ? "0" : ilist[11] == ".00" ? "0" : ilist[11]) == 0 ? 0 : 1;
            string insertstatement = "";

            if (ilist[18] == "1")
            {
                MaxStudent = operationclass.ExecuteScalar4Command(string.Format(@"if((select count(*) 
from tbladmissionfeemaster where batch_code='{0}' and class_name='{2}'  and division='{3}' and Acadmic_Year={1}  and 
isnull(IsCancelled,0)=0) 
>=(select isnull(hiddenmaxstudent,0) from tblclassmaster where batchcode='{0}' and division='{3}' and class_name='{2}'  and Acadmic_Year={1})) begin 	
select 1 end else begin select 0 end", ilist[4],
Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[24], ilist[25]));
                //select isnull(Maxstudentperclas,0) from tblclassmaster where batchcode='PRE- PRIMARY' and division='A' and class_name='SR KG'  and Acadmic_Year=2 
                if (ilist[0].ToString().ToUpper().Trim() != "NEW")//student code. duplicate checks
                {
                    sqlDuplicate_chk_stdcode = string.Format(@"if exists(select * from tbladmissionfeemaster where applicant_type='{0}'
and acadmic_year={1}) begin select -2 end else begin select 0 end", ilist[0], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_stdCode = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_stdcode);
                }
                if (ilist[6].ToString().ToUpper().Trim() != "")//form no. duplicate checks
                {
                    sqlDuplicate_chk_formno = string.Format(@"if exists(select * from tbladmissionfeemaster where form_number='{0}'
and acadmic_year={1}) begin select -2 end else begin select 0 end", ilist[6], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_form_number = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_formno);
                }
                if (find_Duplicate_stdCode != "-2" && find_Duplicate_form_number != "-2")
                {
                    if (MaxStudent == "" || MaxStudent == "0" || MaxStudent.ToLower() == "null")
                    {
                        Int32 RollNumber = Convert.ToInt32(ilist[21]);
                        string[] parmaName = { "@Batch_Code", "@Class", "@Division", "@Year" };
                        object[] parmValue = { ilist[4], ilist[24], ilist[25].ToUpper().Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]) };
                        RollNumber = operationclass.ExecuteScalar("ddc_RolledBackOrders", parmaName, parmValue);
                        if (RollNumber == 0 || RollNumber == -1 || RollNumber == null)
                        {
                            RollNumber = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"if((select count(*) from 
tbladmissionfeemaster where batch_Code='{0}' and Acadmic_Year={1} and Class_Name='{2}' and lower(Division)=lower('{3}'))=0) begin 	
select isnull(Last_Roll_No,0)+1 from tblbatchmaster where batchcode='{0}' and Acadmic_Year={1} end else begin  
select max(isnull(roll_number,0)+1) from tbladmissionfeemaster where batch_Code='{0}' and Acadmic_Year={1} and Class_Name='{2}' and
lower(Division)=lower('{3}') end", ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[24], ilist[25])));
                        }

                        ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1
from tbladmissionfeemaster where acadmic_year={0}", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                        insertstatement = string.Format(@"if not exists(select * from tbladmissionfeemaster where Acadmic_Year={0}  and 
isnull(iscancelled,0)=0 and upper(surname)=upper('{2}') and upper(name)=upper('{3}') and upper(Father_Name)=upper('{4}') ) 
begin insert into tbladmissionfeemaster (Acadmic_Year,Applicant_type,Surname,Name,Father_Name,Batch_code,GR_Number,Form_Number,
Box_File_No,Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,Balance_fee,Cheque_DD_No,Cheque_date,Due_Date,Bank_Name,Branch,Created_On,
Created_By,Ispending,Roll_Number,imagepath,Admission_Date,Class_Name,Division,
Addmission_Fee,Month_Fee,Term_Fee_I,ITLabfee, Other_Fee,No_Month_Fees,receipt_no,uniform_type,uniform_fee,noofuniformset,Book_type,
Book_fee,noofbookset,Isdiscount,Discount_Month,Discount_type,
size,Tuition_Fees,materialcharge,IDCard,Term_Fee_II,admission_type,IsRenewed,Bookfee,Sportsfee,SchoolActivities,TrustDiscount,
formfee,noofcomputermonth,Schoolfund,Exam,refundextra,Noteno) 
values({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}',
0,{8},{9},{10},{11},{12},{13},'{14}','{15}','{16}','{17}',getdate(),
{18},{19},{20},'{21}','{22}','{23}','{24}','{25}',{26},{27},{28},{29},{30},{31},{32},'{33}',{34},'{35}',
'{36}',{37},
{38},{39},{40},
'{43}',{44},{45},{46},{47},'{48}','{49}',{50},{51},{52},{53},{54},{55},{56},'{57}',{58},'{59}') select {31} end else begin select -2 end",
    System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6],
    ilist[7], ilist[8], ilist[9], ilist[10], ilist[11], ilist[12], ilist[13], ilist[14], ilist[15].ToUpper(), ilist[16].ToUpper(),
    Convert.ToInt32(HttpContext.Current.Session["UserID"]), Ispending, RollNumber, ilist[22], ilist[23], ilist[24].Trim(), ilist[25], //div
    ilist[26], ilist[27], ilist[28], ilist[29], ilist[43], ilist[32], ReceiptNo, ilist[33], ilist[34], ilist[35], ilist[36],//book type 
    ilist[37], ilist[38], ilist[39], ilist[39] == "1" ? 12 : 0, ilist[39], ilist[39] == "1" ? 12 : 0, ilist[39],
    ilist[40], ilist[41], ilist[30], ilist[31], ilist[42], admision_type, check_renew, ilist[46], ilist[47], ilist[48],
    ilist[49], ilist[50], ilist[51], ilist[52], ilist[53], ilist[55], ilist[56]);

                        strResult = operationclass.ExecuteScalar4Command(insertstatement);

                        if (strResult != "-2" && Convert.ToInt32(ilist[39]) != 1)
                        {
                            operationclass.ExecuteScalar4Command(string.Format(@"insert into tblCharitableEntry(Applicanttype,Receiptno,Batchcode,Classname,Acadmicyear,Schoolfunds,Sports,
Material,Activity,Lab,Karate,Other,Book,Total,Created_on,Created_by ,division,roll_no,form_no,charges)
	select distinct '{3}',{2},Batch_Code,Class_name,{1},b.Schoolfunds,b.Sports,b.Material,b.Activity,b.Lab,b.Karate,
    b.Other,b.Book,{5},a.Created_On,a.Created_By,a.Division,{4},'{0}',b.charges
	from tbladmissionfeemaster  a,tblCharitablemaster b
	where a.batch_code =b.batchcode and a.Acadmic_Year=b.Acadmicyear and a.Class_name=b.Classname and a.Form_Number='{0}' and 
    a.acadmic_year={1} and Receipt_No={2}", ilist[6], Convert.ToInt32(HttpContext.Current.Session["year"]), ReceiptNo,
                                              ilist[3], ilist[21], ilist[54]));
                        }
                        if (Convert.ToInt32(strResult) == Convert.ToInt32(ReceiptNo))
                        {
                            insertstatement = string.Format(@"update tblUniformstock
                        set
                        stock=isnull(stock,0)-{1},borrowed=isnull(borrowed,0)+{1},remaining=isnull(stock,0)-{1},
                        Modified_on=getdate(),Modified_by={2} 
                        where uniform_type={0} and size='{5}'
                        select {4} ", ilist[33], ilist[35], Convert.ToInt32(HttpContext.Current.Session["UserID"]), System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ReceiptNo, ilist[40]);
                            strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        }
                    }
                    else
                    {
                        return "-4";
                    }
                }
                else
                {
                    return "-2";
                }
            }
            else//updation
            {
//                if (ilist[6].ToString().ToUpper().Trim() != "")//form no. duplicate checks
//                {
//                    sqlDuplicate_chk_formno = string.Format(@"if exists(select isnull(count(*),0) from tbladmissionfeemaster where form_number='{0}'
//and acadmic_year={1} having count(*)=1) begin select 0 end else begin select -2 end", ilist[6], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
//                    find_Duplicate_form_number = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_formno);
//                }
                if (ilist[0].ToString().ToUpper().Trim() != "NEW")//student code duplicate checks
                {
                    sqlDuplicate_chk_stdcode = string.Format(@"if exists(select isnull(count(*),0) from tbladmissionfeemaster where applicant_type='{0}'
and acadmic_year={1} having count(*)=1) begin select 0 end else begin select -2 end", ilist[0], System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_stdCode = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_stdcode);
                }
                if (ilist[17].ToString().ToUpper().Trim() != "")//RECEPT duplicate checks
                {
                    sqlDuplicate_chk_rcpt = string.Format(@"if exists(select isnull(count(*),0) from tbladmissionfeemaster where 
receipt_no='{0}' and acadmic_year={1} having count(*)=1) begin select 0 end else begin select -2 end", ilist[17],
System.Convert.ToInt32(HttpContext.Current.Session["Year"]));
                    find_Duplicate_rcpt = operationclass.ExecuteScalar4Command(sqlDuplicate_chk_rcpt);
                }
                if ((ilist[18] == "2" || find_Duplicate_stdCode == "0")  && find_Duplicate_rcpt == "0")//check duplicate std code and form number in updation
                {
                    insertstatement = string.Format(@"if exists(select * from tbladmissionfeemaster where 
upper(form_number)=upper('{7}') and receipt_no={30} and acadmic_year={0}) 
begin update tbladmissionfeemaster set 
Acadmic_Year={0},Applicant_type='{1}',Surname='{2}',Name='{3}',Father_Name='{4}',Batch_code='{5}',GR_Number='{6}',Form_Number='{7}',
Total_Fee={8},Discount_Fee={9},Net_Fee={10},Fee_Paid={11},Balance_fee={12},Cheque_DD_No={13},Cheque_date='{14}',Due_Date=getdate(),
Bank_Name='{15}',Branch='{16}',Modified_on=getdate(),Modified_By={17},
Ispending={18},
imagepath='{20}',Admission_Date='{21}',Class_Name='{22}',Division='{23}',Addmission_Fee={24},Month_Fee={25},
Term_Fee_I={26},ITLabfee={27}, Other_Fee={28},No_Month_Fees={29},receipt_no={30},uniform_type='{31}',uniform_fee={32},
noofuniformset={33},Book_type='{34}',Book_fee={35},noofbookset={36},Isdiscount={37},
Discount_Month={38},Discount_type={39},Noteno='{55}',
size='{40}',Tuition_Fees={41},MaterialCharge={42},IDCard={43},Term_Fee_II={44},IsCancelled={45} ,refundextra={54},
Bookfee={46},Sportsfee={47},SchoolActivities={48},TrustDiscount={49},formfee={50},noofcomputermonth={51},Schoolfund={52},Exam='{53}'
where receipt_no={30} and acadmic_year={0} 
select {30} 
end else begin select -2 end",
    System.Convert.ToInt32(HttpContext.Current.Session["Year"]),
    ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10],
    ilist[11], ilist[12], ilist[13], ilist[15].ToUpper(), ilist[16].ToUpper(),
    Convert.ToInt32(HttpContext.Current.Session["UserID"]),
    Convert.ToInt32(ilist[11] == "" ? "0" : ilist[11] == "null" ? "0" : ilist[11] == "0.00" ? "0" : ilist[11] == ".00" ? "0" : ilist[11]) == 0 ? 0 : 1,
    ilist[21], ilist[22], ilist[23], ilist[24].Trim(), ilist[25], //div
    ilist[26], ilist[27], ilist[28], ilist[29], ilist[43], ilist[32], ilist[17], ilist[33], ilist[34], ilist[35], ilist[36],//book type 
    ilist[37], ilist[38], ilist[39], ilist[39] == "1" ? 12 : 0, ilist[39],
    ilist[40], ilist[41], ilist[30], ilist[31], ilist[42], ilist[44], ilist[46], ilist[47], ilist[48], ilist[49], ilist[50],
    ilist[51], ilist[52], ilist[53], ilist[55], ilist[56]);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    if (Convert.ToInt32(strResult) == Convert.ToInt32(ilist[17]))
                    {
                        if (Convert.ToInt32(ilist[45]) < Convert.ToInt32(ilist[35]))
                        {
                            Int32 actualset = Convert.ToInt32(ilist[35]) - Convert.ToInt32(ilist[45]);
                            insertstatement = string.Format(@"update tblUniformstock
                        set
                       stock=isnull(stock,0)-{1},  borrowed=isnull(borrowed,0)+{1},remaining=isnull(remaining,0)-{1},
                        Modified_on=getdate(),Modified_by={2} 
                        where uniform_type={0} and size='{5}'
                        select {4} ", ilist[33], actualset, Convert.ToInt32(HttpContext.Current.Session["UserID"]), System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[17], ilist[40]);
                            strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        }
                        else if (Convert.ToInt32(ilist[45]) > Convert.ToInt32(ilist[35]))
                        {
                            Int32 actualset = Convert.ToInt32(ilist[45]) - Convert.ToInt32(ilist[35]);

                            insertstatement = string.Format(@"update tblUniformstock
                        set
                        stock=isnull(stock,0)+{1},  borrowed=isnull(borrowed,0)-{1},remaining=isnull(remaining,0)+{1},
                        Modified_on=getdate(),Modified_by={2} 
                        where uniform_type={0} and size='{5}'
                        select {4} ", ilist[33], actualset, Convert.ToInt32(HttpContext.Current.Session["UserID"]), System.Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[17], ilist[40]);
                            strResult = operationclass.ExecuteScalar4Command(insertstatement);
                        }

                    }

                }
                else
                {
                    return "-2";
                }
            }

            if (strResult != "null" && strResult != "-2" && strResult != "")
            {
                if (ilist[18] == "1") 
                {
                    operationclass.ExecuteScalar4Command(string.Format(@"update tblclassmaster set 
MaxStudentPerClas=(isnull(MaxStudentPerClas,0)-1) where batchcode='{0}' and class_name='{2}' and Acadmic_Year={1} and division='{3}'", ilist[4].ToUpper().Trim(),
  Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[24], ilist[25]));
                }
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
        return strResult;
    }

    private static string getdate()
    {
        throw new NotImplementedException();
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingadmissionFormDetails(Int32 ReceiptNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {
            #region
            //string sql = string.Format(@"select Receipt_No,a.Acadmic_Year,isnull(Roll_Number,0) Roll_Number,Applicant_type,
            //isnull(Surname,'')Surname,isnull(Name,'') Name,isnull(Father_Name,'') Father_Name,a.Batch_ID,isnull(GR_Number,0) GR_Number,
            //Box_File_No,a.Total_Fee,Discount_Fee,Net_Fee,Fee_Paid,isnull(Balance_fee,0) Balance_fee,isnull(Cheque_DD_No,0) Cheque_DD_No,
            //isnull(Bank_Name,'') Bank_Name,isnull(Branch,'') Branch,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,
            //isnull(a.Total_Fee,0) Total_Fee ,Form_Number,convert(varchar,Cheque_date,103) Chequedate,convert(varchar,Due_Date,103) DueDate,
            //convert(varchar,a.Admission_Date,106) CreatedOn,convert(varchar,a.Created_On,103) Created_On,
            //convert(varchar,a.Admission_Date,103) Admission_Date,imagepath,isnull(IsTransfer,0) IsTransfer,Class_ID,Division,
            //isnull(Addmission_Fee,0) Addmission_Fee,isnull(Tuition_Fees,0) Tuition_Fees,isnull(Term_Fee_I,0) Term_Fee_I,
            //isnull(Term_Fee_II,0) Term_Fee_II,isnull(Computer_Fee,0) Computer_Fee,isnull(a.Other_Fee,0) Other_Fee,
            //isnull(No_Month_Fees,0) No_Month_Fees,isnull(uniform_type,0) uniform_type,isnull(uniform_fee,0) uniform_fee,
            //isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,
            //isnull(noofbookset,0) noofbookset,isnull(isdiscount,0) isdiscount,size from tbladmissionfeemaster a,tblbatchmaster b 
            //where a.batch_id =b.Batch_ID and lower(admission_type)='new' and Receipt_No={0} and a.Acadmic_Year={1} and
            // isnull(IsCancelled,0)=0", ReceiptNumber,Convert.ToInt32(HttpContext.Current.Session["Year"]));
            #endregion
            string sql = string.Format(@"select distinct Receipt_No,a.Acadmic_Year,isnull(Roll_Number,0) Roll_Number,Applicant_type,
isnull(Surname,'')Surname,isnull(Name,'') Name,isnull(Father_Name,'') Father_Name,a.Batch_Code,isnull(GR_Number,0) GR_Number,
Box_File_No,a.Total_Fee,b.total_fee 'batchtotal',Discount_Fee,Net_Fee,Fee_Paid,isnull(Balance_fee,0) Balance_fee,isnull(Cheque_DD_No,0) Cheque_DD_No,
isnull(Bank_Name,'') Bank_Name,isnull(Branch,'') Branch,upper(BatchCode) BatchCode,upper(Batch_for) Batch_for,isnull(a.Schoolfund,0) 'Schoolfund',
isnull(a.Total_Fee,0) Total_Fee ,Form_Number,convert(varchar,Cheque_date,103) Chequedate,convert(varchar,Due_Date,103) DueDate,
convert(varchar,a.Admission_Date,106) CreatedOn,convert(varchar,a.Created_On,103) Created_On,isnull(b.noofcomputermonth,0) noofcomputermonth,
convert(varchar,a.Admission_Date,103) Admission_Date,imagepath,isnull(IsTransfer,0) IsTransfer,Class_Name,Division,
isnull(Addmission_Fee,0) Addmission_Fee,isnull(Tuition_Fees,0) Tuition_Fees,isnull(Term_Fee_I,0) Term_Fee_I,isnull(refundextra,0) refundextra,
isnull(ITLabfee1,0) ITLabfee1,isnull(Term_Fee_II,0) Term_Fee_II,isnull(a.noofcomputermonth,0) 'LabMonth',isnull(Noteno,0) Noteno,
isnull(a.Month_Fee,0) Month_Fee,isnull(a.MaterialCharge,0) MaterialCharge,isnull(a.IDCard,0) IDCard,isnull(trustdiscount,0) trustdiscount,
isnull(a.ITLabfee,0) ITLabfee,isnull(a.Other_Fee,0) Other_Fee,isnull(a.SchoolActivities,0) SchoolActivities,
isnull(a.Sportsfee,0) Sportsfee,isnull(a.Bookfee,0) Bookfee,isnull(b.Bookfee,0) Bookfees,isnull(a.formfee,0) formfee,
isnull(No_Month_Fees,0) No_Month_Fees,isnull(uniform_type,0) uniform_type,isnull(uniform_fee,0) uniform_fee,
isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,isnull(Exam,0) Exam,
isnull(noofbookset,0) noofbookset,isnull(isdiscount,0) isdiscount,size,b.Term_FeeII ,isnull(b.idcard,0) idcards
from tbladmissionfeemaster a,tblbatchmaster b where convert(varchar,a.batch_code)=convert(varchar,b.batchcode) and a.acadmic_year=b.acadmic_year  and a.class_name=b.batch_for  and 
Receipt_No={0} and a.Acadmic_Year={1} and isnull(IsCancelled,0)=0", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]);
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]);
                    bussiness.AdmissionFee = Convert.ToDecimal(row["Addmission_Fee"]);
                    bussiness.monthfee = Convert.ToDecimal(row["Month_Fee"]);
                    bussiness.TermFee = Convert.ToDecimal(row["Term_Fee_I"]);
                    bussiness.TermFee2 = Convert.ToDecimal(row["Term_Fee_II"]);
                    bussiness.calenderfee = Convert.ToDecimal(row["MaterialCharge"] == null ? 0 : row["MaterialCharge"] == "" ? 0 : row["MaterialCharge"]);
                    bussiness.IDCardFee = Convert.ToDecimal(row["IDCard"] == null ? 0 : row["IDCard"] == "" ? 0 : row["IDCard"]);
                    bussiness.ComputerFee = Convert.ToDecimal(row["ITLabfee"] == null ? 0 : row["ITLabfee"] == "" ? 0 : row["ITLabfee"]);
                    bussiness.TutionFee = Convert.ToDecimal(row["Tuition_Fees"] == null ? 0 : row["Tuition_Fees"] == "" ? 0 : row["Tuition_Fees"]);
                    bussiness.OtherFee = Convert.ToDecimal(row["Other_Fee"] == null ? 0 : row["Other_Fee"] == "" ? 0 : row["Other_Fee"]);
                    bussiness.TotalFee = Convert.ToDecimal(row["batchtotal"] == null ? 0 : Convert.ToDecimal(row["batchtotal"]));
                    bussiness.PaidFeeNEW = Convert.ToDecimal(row["formfee"] == null ? 0 : row["formfee"] == "" ? 0 : row["formfee"]);
                    bussiness.TermFee1 = Convert.ToDecimal(row["Term_FeeII"] == null ? 0 : row["Term_FeeII"] == "" ? 0 : row["Term_FeeII"]);
                    bussiness.GrandIDCard = Convert.ToDecimal(row["idcards"]);
                    string Discount = opration.ExecuteScalar4Command(string.Format(@"select Discount_Fee from tbladmissionfeemaster where receipt_no={0} and acadmic_year={1}", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"])));
                    //bussiness.DiscountFee = Convert.ToDecimal(Discount == null ? 0 : Discount == " " ? 0 : Discount);
                    bussiness.GrandComputer = Convert.ToInt32(row["LabMonth"] == null ? 0 : row["LabMonth"]);
                    if (Discount == null)
                        bussiness.DiscountFee = 0;
                    else if (Discount == "")
                        bussiness.DiscountFee = 0;
                    else
                        bussiness.DiscountFee = Convert.ToDecimal(row["Discount_Fee"] == null ? 0 : row["Discount_Fee"] == "" ? 0 : row["Discount_Fee"]);

                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    bussiness.NetFee = Convert.ToDecimal(row["Net_Fee"] == null ? 0 : Convert.ToDecimal(row["Net_Fee"]));
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"] == null ? 0 : Convert.ToDecimal(row["Fee_Paid"]));
                    bussiness.BalanceFee = Convert.ToDecimal(row["Balance_fee"] == null ? 0 : Convert.ToDecimal(row["Balance_fee"]));
                    bussiness.ChequeNo = Convert.ToInt32(row["Cheque_DD_No"] == "" ? 0 : row["Cheque_DD_No"]);
                    bussiness.BankName = Convert.ToString(row["Bank_Name"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Bank_Name"]);
                    bussiness.BranchName = Convert.ToString(row["Branch"]).ToUpper() == "NULL" ? "" : Convert.ToString(row["Branch"]);
                    bussiness.ChequeDate = Convert.ToString(row["Chequedate"]) == "01/01/1900" ? "" : Convert.ToString(row["Chequedate"]); ;
                    bussiness.DueDate = Convert.ToString(row["DueDate"]) == "01/01/1900" ? "" : Convert.ToString(row["DueDate"]);
                    bussiness.CreatedDate = Convert.ToString(row["Admission_Date"]) == "" ? Convert.ToString(row["Created_On"]) : Convert.ToString(row["Admission_Date"]) == "01/01/1900" ? Convert.ToString(row["Created_On"]) : Convert.ToString(row["Admission_Date"]);
                    bussiness.Applicant = Convert.ToString(row["applicant_type"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                    bussiness.FormNumber = Convert.ToString(row["Form_Number"]);
                    bussiness.Date = Convert.ToString(row["Created_On"]);
                    bussiness.Imagepath = Convert.ToString(row["imagepath"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"].ToString());
                    bussiness.ClassFor = Convert.ToString(row["Class_Name"]);
                    bussiness.Division = Convert.ToString(row["Division"]).ToUpper();
                    bussiness.IsTransfer = Convert.ToBoolean(row["IsTransfer"]);
                    bussiness.NO = Convert.ToInt32(row["No_Month_Fees"] == null ? 0 : Convert.ToDecimal(row["No_Month_Fees"]));
                    bussiness.UniformType = Convert.ToString(row["uniform_type"]);
                    bussiness.UniformFee = Convert.ToDecimal(row["uniform_fee"]);
                    bussiness.UniformSet = Convert.ToInt32(row["noofuniformset"] == null ? 0 : Convert.ToDecimal(row["noofuniformset"]));
                    bussiness.BookType = Convert.ToString(row["Book_type"]);
                    bussiness.size = Convert.ToString(row["size"]);
                    bussiness.BookFee = Convert.ToString(row["Book_fee"]);
                    bussiness.BookSet = Convert.ToInt32(row["noofbookset"] == null ? 0 : Convert.ToDecimal(row["noofbookset"]));
                    bussiness.Isselected = Convert.ToBoolean(row["isdiscount"]);
                    bussiness.GrandBook = Convert.ToDecimal(row["Bookfee"]);
                    bussiness.Grandbookfees = Convert.ToDecimal(row["Bookfees"]);
                    bussiness.num = Convert.ToInt32(row["noofcomputermonth"] == "" ? "0" : row["noofcomputermonth"] == DBNull.Value ? 0 : row["noofcomputermonth"]);
                    bussiness.Note = Convert.ToString(row["Noteno"] == "0" ? "" : row["Noteno"]);

                    string charity = opration.ExecuteScalar4Command(string.Format(@"select distinct isnull(Total,0) from tblCharitableEntry where
                    Receiptno='{0}' and acadmicyear={1} and classname='{2}'", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["year"]), bussiness.BatchFor));

                    bussiness.Charitablefee = Convert.ToDecimal(charity == "" ? "0" : charity == "null" ? "0" : charity);
                    bussiness.Source = Convert.ToString(row["Exam"] == "null" ? "" : row["Exam"]);
                    bussiness.GrandCalender = Convert.ToDecimal(row["SchoolActivities"] == null ? 0 : row["SchoolActivities"] == "" ? 0 : row["SchoolActivities"]);
                    bussiness.GrandOther = Convert.ToDecimal(row["Sportsfee"] == null ? 0 : row["Sportsfee"] == "" ? 0 : row["Sportsfee"]);
                    bussiness.RollNumber1 = Convert.ToInt32(row["trustdiscount"]);
                    bussiness.GrandBalance = Convert.ToDecimal(row["Schoolfund"] == null ? 0 : row["Schoolfund"] == "" ? 0 : row["Schoolfund"]);
                    bussiness.RefundFee = Convert.ToDecimal(row["refundextra"] == null ? 0 : row["refundextra"] == "" ? 0 : row["refundextra"]);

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
    public static List<BusinessEntities> GetSize(string UniformTypeID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select distinct size from tbluniformfeeMasternew where acadmic_year={0} 
and uniform_type={1}", Convert.ToInt32(HttpContext.Current.Session["Year"]), UniformTypeID);

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.size = Convert.ToString(rows["size"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo, string currentmonth, string val, string radio)
    {
        try
        {
            //OperationClass operationclass = new OperationClass();
            ////Create Text File 
            //string Month = "";
            //Int32 intMonth = Convert.ToInt32(currentmonth == "" ? "0" : currentmonth);
            //Month = operationclass.GetMonth(6);
            //for (int i = 0; i < intMonth; i++)
            //{
            //    if (i == intMonth - 1)
            //        if (intMonth <= 6)
            //            Month = Month + "-" + operationclass.GetMonth(i + 6);
            //        else
            //            Month = Month + "-" + operationclass.GetMonth(i - 6);
            //}


            OperationClass operationclass = new OperationClass();
            Int32 intCMonth = Convert.ToInt32(currentmonth == "" ? "0" : currentmonth);
            string MonthCst = operationclass.GetMonth(6);
            for (int ipr = 0; ipr < intCMonth; ipr++)
            {
                if (ipr == intCMonth - 1)
                    if (intCMonth < 6)
                    {
                        if ((ipr + 6) != 6)
                            MonthCst = MonthCst + "-" + operationclass.GetMonth(ipr + 6);
                    }
                    else
                        MonthCst = MonthCst + "-" + operationclass.GetMonth(ipr - 6);
            }







           
            // DataTable dt = operationclass.GetTable4Command(string.Format(@"select Receipt_no Receiptno,Roll_Number RollNumber,upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',convert(varchar,a.Admission_Date,103) date,Roman_Keyword 'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,a.Term_Fee_II,a.ITLabfee,a.Other_Fee,isnull(upper(Division),'') division,No_Month_Fees,a.batch_Id,isnull(uniform_type,0) uniform_type,isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c where a.batch_id=b.batch_Id and a.Class_ID=c.Class_ID and receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            DataTable dt = operationclass.GetTable4Command(string.Format(@"select distinct upper(companyname) SchoolName,Receipt_no Receiptno,Roll_Number RollNumber,
upper(SurName+' '+Name+' '+Father_Name) as 'Name',case when isnull(Gr_Number,0)=0 then 'N.A' else Gr_Number end 'GRNumber',isnull(b.Noofcomputermonth,0) Batchcomp,
Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_type) 'code', Net_Fee 'TotalFee',Fee_Paid 'PaidFee',Balance_fee 'Balance',
convert(varchar,a.Admission_Date,103) date,Roman_Keyword 'Class',a.Addmission_Fee ,a.Tuition_Fees,a.Term_Fee_I,isnull(a.ITLabfee1,0),
a.Term_Fee_II,a.ITLabfee,a.Month_Fee,a.materialcharge,a.IDCard,g.address,Discount_fee,isnull(a.SchoolActivities,0) SchoolActivities,isnull(a.Sportsfee,0) Sportsfee,isnull(a.Bookfee,0) Bookfee,
a.Other_Fee,isnull(upper(c.Division),'') division,No_Month_Fees,a.batch_code,a.size,ISNULL(Isdiscount,0) Isdiscount,NoteNo,
isnull(uniform_fee,0) uniform_fee,isnull(noofuniformset,0) noofuniformset,isnull(Book_type,0) Book_type,isnull(Book_fee,0) Book_fee,
isnull(noofbookset,0) noofbookset,case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),
Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch , (select distinct isnull(type,0) from tbluniformtypemaster f where acadmic_year=1 and f.ID=a.uniform_type) uniform_type,isnull(a.formfee,0) formfee,isnull(a.noofcomputermonth,0) noofcomputermonth,
isnull(b.total_fee,0) 'batchtotal',isnull(a.Schoolfund,0) 'Schoolfund',isnull(exam,0) Exam,
(select distinct isnull(f.Booktype,'') from tblBookTypeMaster f where acadmic_year=1 and f.ID=a.Book_type) Book 
from tbladmissionfeemaster a,tblbatchmaster b,tblclassmaster c,
tblcompanymaster g
where convert(varchar,a.batch_code)=convert(varchar,c.batchcode) and a.Class_name=b.Batch_for and 
ltrim(rtrim(a.division))=ltrim(rtrim(c.division))
and a.acadmic_year=g.companycode and a.acadmic_year=b.acadmic_year and 
ltrim(rtrim(a.Class_Name))=ltrim(rtrim(c.Class_Name))  and receipt_no={0} and a.acadmic_year={1}",
                      ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (val == "1")
            {
                HttpContext.Current.Session["FileName"] = operationclass.createTextFileNewRenew_inHtml(dt, "admissionreceipt", "Student Admission", MonthCst, 0, radio);
            }
            else if (val == "3")
            {
                HttpContext.Current.Session["FileName"] = operationclass.createTextFilecharity_inHtml(dt, "Charitablereceipt", "Charitable Fee Receipt", MonthCst, 0);
            }
            else if (val == "2")
            {
                HttpContext.Current.Session["FileName"] = operationclass.createUniformTextFile_inHtml(dt, "UniformandBookreceipt", "Uniform and Book Receipt", MonthCst, 0,radio);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    [WebMethod]
    public static string CheckDuplicateFormNumber(string FormNumber)
    {
        string strMessage = "false";
        try
        {
            OperationClass opration = new OperationClass();
            strMessage = opration.ExecuteScalar4Command(string.Format(@"select count(*) from 
tbladmissionfeemaster where ltrim(rtrim(lower(form_number)))=ltrim(rtrim(lower('{0}'))) and acadmic_year={1}
and isnull(iscancelled,0)=0", FormNumber, HttpContext.Current.Session["Year"]));
            if (strMessage != "0" && strMessage != "")
                strMessage = "true";

        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static string CheckDuplicateFormNumberOnUpdation(string FormNumber, string Applicant)
    {
        string strMessage = "false";
        try
        {
            OperationClass opration = new OperationClass();
            strMessage = opration.ExecuteScalar4Command(string.Format(@"if exists 
(select * from tbladmissionfeemaster where form_number='{0}' and acadmic_year={1})
begin
select count(*) from tbladmissionfeemaster where form_number='{0}' and acadmic_year={1}
end
else
begin
select -2
end 
", FormNumber, HttpContext.Current.Session["Year"]));
            if (Convert.ToInt32(strMessage) > 1)
                strMessage = "true";
            else
                strMessage = "false";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static string CheckDuplicateStudentCode(string StudentCode)
    {
        string strMessage = "false";
        try
        {
            if (StudentCode.ToString().ToUpper() != "NEW" && StudentCode.ToString().ToUpper() != "")
            {
                OperationClass opration = new OperationClass();
                string slqDuplicate = string.Format(@"select count(*) from 
tbladmissionfeemaster where ltrim(rtrim(lower(applicant_Type)))=ltrim(rtrim(lower('{0}'))) and 
acadmic_year={1} and isnull(iscancelled,0)=0", StudentCode, HttpContext.Current.Session["Year"]);
                strMessage = opration.ExecuteScalar4Command(slqDuplicate);
                if (strMessage != "0" && strMessage != "")
                    strMessage = "true";
            }
            else if (StudentCode.ToString().ToUpper() == "")
            {
                strMessage = "true";
            }
            else
                strMessage = "false";
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static string GetRollNumber(string BatchID, string ClassID, string Division)
    {
        string strMessage = "1";
        try
        {
            OperationClass opration = new OperationClass();

            string sql_getroll = string.Format(@"select isnull(max(roll_number),0)+1 from 
tbladmissionfeemaster where Batch_code='{0}' and class_name ='{1}' and upper(Division)='{3}' and acadmic_year={2}",
 BatchID, ClassID, HttpContext.Current.Session["Year"], Division.ToUpper());
            strMessage = opration.ExecuteScalar4Command(sql_getroll);
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static string CheckDuplicateRollNumber(string RollNumber, string batchid, string classid, string Division)
    {
        string strMessage = "false";
        try
        {
            OperationClass opration = new OperationClass();
            strMessage = opration.ExecuteScalar4Command(string.Format(@"select count(*) from tbladmissionfeemaster where 
ltrim(rtrim(lower(roll_number)))=ltrim(rtrim(lower('{0}'))) and acadmic_year={1} and isnull(iscancelled,0)=0  and batch_id={2} and class_id={3}",
 RollNumber, HttpContext.Current.Session["Year"], batchid, classid));
            if (strMessage != "0" && strMessage != "")
                strMessage = "true";

        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
        return strMessage;
    }

    [WebMethod]
    public static List<string> GetdetailsOnStudentEnter(string student)
    {
        OperationClass operation = new OperationClass();
        List<string> ilist = new List<string>();
        try
        {
            string condition = "";

            if (student.Trim() != "")
            {
                if (student.ToLower() != "new")
                {
                    condition = condition + " and student_code =" + student.ToLower().Trim();
                }
                //string sqlGEtStudentCode = string.Format(@"select student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,
                //upper(b.GR_Number) GR_Number,Class_ID,batchcode,b.acadmic_year from tblstudentmaster a,tbladmissionfeemaster b,tblbatchmaster c 
                //where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and ispassed=1 and isRenewed=0 and isnull(iscancelled,0)=1 
                //{0}", condition);
                string sqlGEtStudentCode = string.Format(@"if not exists(select * form tbladmissionfeemaster where applicant_type='{1}'
and acadmic_year={2}) begin select student_code code,upper(A.Name) Name ,upper(a.Father_Name) Father_Name, upper(a.Surname) Surname ,
upper(b.GR_Number) GR_Number,Class_ID,b.acadmic_year from tblstudentmaster a,tbladmissionfeemaster b 
where b.batch_id=c.batch_id and convert(varchar,student_code)=applicant_type and isnull(iscancelled,0)=0 {0}
end
else
select -2 end ", condition, student,
HttpContext.Current.Session["Year"]);
                DataTable dtadmission = operation.GetTable4Command(sqlGEtStudentCode);
                if (dtadmission.Rows.Count > 0)
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        ilist.Add(Convert.ToString(row["code"]).ToLower() + "|" + Convert.ToString(row["Name"]) + "|"
                        + Convert.ToString(row["Father_name"]) + "|" + Convert.ToString(row["surname"]) + "|"
                        + Convert.ToString(row["GR_Number"]));
                        BusinessEntities bussiness = new BusinessEntities();
                        //bussiness.StudentCode = Convert.ToString(row["code"]).ToLower();
                        //bussiness.Name = Convert.ToString(row["Name"]);
                        //bussiness.FatherName = Convert.ToString(row["Father_name"]);
                        //bussiness.SurName = Convert.ToString(row["surname"]);
                        //bussiness.GRNumber = Convert.ToString(row["GR_Number"]);
                        //bussiness.Class = Convert.ToInt32(row["class_ID"]);
                        //string ClassID = operation.ExecuteScalar4Command(string.Format(@"select class_id from tblclassmaster where acadmic_year={0} and class in(select distinct class from tblclassmaster where class_id={1} and acadmic_year={2})", Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToString(row["class_ID"]), Convert.ToString(row["acadmic_year"])));
                        //bussiness.strClass = ClassID;
                        //bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                        //ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static decimal GetUniformFees(string Uniformtype, string size, string admissiontype)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();
            string sql = "";
            if (admissiontype.ToUpper().Trim() == "NEW")
                sql = string.Format(@"select isnull(newamount,'0.00') from tbluniformfeemasternew where lower(uniform_type)=lower('{0}') and
lower(size)=lower('{1}') and acadmic_year={2}", Uniformtype, size, Convert.ToInt32(HttpContext.Current.Session["year"]));

            else
                sql = string.Format(@"select isnull(newamount,'0.00') from tbluniformfeemasternew where lower(uniform_type)=lower('{0}') and 
lower(size)=lower('{1}') and acadmic_year={2}", Uniformtype, size, Convert.ToInt32(HttpContext.Current.Session["year"]));
            string stramt = operationclass.ExecuteScalar4Command(sql);
            amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);
        }
        catch (Exception)
        {

            return amount;
        }
        return amount;
    }

    [WebMethod]
    public static decimal GetBookFees(string Booktype, string class_id, string admissiontype)
    {
        decimal amount = 0;
        try
        {
            OperationClass operationclass = new OperationClass();

            string sql = "";

            sql = string.Format(@"select isnull(newamount,'0.00') from tblbooktypefeemaster where BookTypeID={0} and 
                class_name=ltrim(rtrim('{1}'))  and acadmic_year={2}", Booktype, class_id, Convert.ToInt32(HttpContext.Current.Session["year"]));
            string stramt = operationclass.ExecuteScalar4Command(sql);
            amount = Convert.ToDecimal(stramt == "" ? "0.00" : stramt);
        }
        catch (Exception)
        {
            return amount;
        }
        return amount;
    }

    [WebMethod]
    public static Int32 DeleteNewAdmssion(string Applicant, string ReceiptNo, string BatchID, string Classid, string Roll_Number, string Division, string admissiontype, string form_number)
    {
        OperationClass oc = new OperationClass();
        Int32 val = 0;
        string a = "1";
        string sql_renew_Admission = "", sqlstudent_master = "", sqlfee_master = "", result = "";
        try
        {
            result = oc.SendMailAfterDeletion(Applicant, BatchID, Classid, a, ReceiptNo, Roll_Number);
            if (result == "true")
            {
                sql_renew_Admission = string.Format(@"delete from tbladmissionfeemaster where applicant_Type='{0}' and Receipt_No={1}
and acadmic_year={2} and batch_id={3} and class_id={4} and roll_number={5} and division='{6}'
and form_number='{7}'", Applicant, ReceiptNo, HttpContext.Current.Session["Year"], BatchID, Classid, Roll_Number, Division, form_number);
                val = oc.Insert4Command(sql_renew_Admission);
                if (Applicant.ToString().ToUpper() != "NEW")
                {
                    sqlstudent_master = oc.ExecuteScalar4Command(string.Format(@"delete from tblstudentmaster where student_code={0} 
                    and acadmic_year={1}", Applicant, HttpContext.Current.Session["Year"]));
                    val += Convert.ToInt32(oc.Insert4Command(sqlstudent_master));
                    sqlfee_master = oc.ExecuteScalar4Command(string.Format(@"delete from tblfeemaster where applicant_no={0} and 
                    acadmic_year={1}", Applicant, HttpContext.Current.Session["Year"]));
                    val += Convert.ToInt32(oc.Insert4Command(sqlstudent_master));
                }
            }
            else
            {
                val = 0;
            }
        }
        catch (Exception)
        {
            val = 0;
        }
        return val;
    }

    [WebMethod]
    public static List<BusinessEntities> GetBookTypeWithClass(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {

            string selectstatment = string.Format(@"select booktype,id from tblBookTypeMaster where id in (select booktypeid from 
tblbooktypefeeMaster where batchcode='{0}' and class_name=ltrim(rtrim('{1}')) and acadmic_year={2})", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BookType = Convert.ToString(rows["BookType"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetUniformTypeWithClass(string batchcode, string classid)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sqlgetbatchid = string.Format(@"select batch_id from tblbatchmaster where
            batchcode='{0}' and acadmic_year={1}", batchcode, HttpContext.Current.Session["Year"]);
            string batchcodeid = opration.ExecuteScalar4Command(sqlgetbatchid);
            string selectstatment = string.Format(@"select booktype from tblBookTypeMaster where id in (select booktypeid from 
tblbooktypefeeMaster where batchcode='{0}' and class_name={1} and acadmic_year={2})", batchcodeid, classid, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.UniformType = Convert.ToString(rows["Type"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);
                    ilist.Add(business);
                }
            }



        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetUniformType()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select type,id from tblUniformTypeMaster where id in
(select uniform_type from tblUniformFeeMasterNew where acadmic_year={0})
", Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.UniformType = Convert.ToString(rows["Type"]).ToUpper();
                    business.ID = Convert.ToInt32(rows["ID"]);

                    ilist.Add(business);
                }
            }
        }
        catch (Exception rt)
        {
            rt.Message.ToString();
        }
        return ilist;
    }

    [WebMethod]
    public static string divstudent(string Batchcode, int rollnumber)
    {
        string strresult = "0", maxstudupdate = "0";
        try
        {
            OperationClass operation = new OperationClass();
            strresult = operation.ExecuteScalar4Command(
                string.Format(@"if not exists(select b.hiddenmaxstudent,a.division from tbladmissionfeemaster a, tblclassmaster b where b.hiddenmaxstudent={0} and a.acadmic_year={1} and a.batchcode=b.batchcode and a.class_name=b.class_name)
begin insert into tblclassmaster (MaxStudentPerClas) values ('{2}') end", Convert.ToInt32(HttpContext.Current.Session["UserID"]), rollnumber));

            maxstudupdate = string.Format(@"update tblclassmaster set hiddenmaxstudent={1}-{2} where Batchcode='{0}'and classname='{3}'", Batchcode, rollnumber);
            operation.ExecuteScalar4Command(maxstudupdate);
        }
        catch (Exception ex)
        {
            return null;
        }
        return Batchcode;

    }

    [WebMethod]
    public static List<BusinessEntities> GetClassDetails(string Batchcode, string Class, string Code)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select b.batchcode,Class_Name,isnull(Roman_keyword,0) Roman_Keyword,MaxStudentPerClas,
Admission_Fee,Tution_Fee,Term_FeeI,Term_FeeII,ITLabfee,other_fee,total_fee,month_fee,Bookfee,SchoolActivities,Sportsfee,formfee,noofcomputermonth,
MaterialCharge,idcard,isnull(Schoolfund,0) 'Schoolfund'
from tblbatchmaster b,tblclassmaster c
where b.batchcode  =c.batchcode  and convert(varchar,batch_for)  
=convert(varchar,class_name)  and b.batchcode='{0}' and class_Name='{1}' and b.acadmic_year={2} and  c.acadmic_year={2}
", Batchcode, Class, Convert.ToInt32(HttpContext.Current.Session["year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.BatchCode = Convert.ToString(rows["batchcode"]);
                    business.ClassFor = Convert.ToString(rows["Class_Name"]);
                    business.Remark1 = Convert.ToString(rows["Roman_keyword"]);
                    business.MaxstudentClass = Convert.ToInt16(rows["MaxStudentPerClas"]);
                    business.PaidFeeNEW = Convert.ToDecimal(rows["formfee"]);

                    if (Code.ToUpper() == "NEW" || Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "NR" || Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "I" || Convert.ToString(rows["Roman_Keyword"]).ToUpper() == "V")
                    {
                        business.AdmissionFee = Convert.ToDecimal(rows["Admission_Fee"]);
                    }
                    else
                    {
                        decimal amount;
                        amount = 0;
                        business.AdmissionFee = amount;
                    }
                    //business.TutionFee=Convert.ToDecimal(rows["Tution_Fee"]);
                    business.TermFee = Convert.ToDecimal(rows["Term_FeeI"] == DBNull.Value ? 0 : rows["Term_FeeI"] == null ? 0 : rows["Term_FeeI"]);
                    business.TermFee2 = Convert.ToDecimal(rows["Term_FeeII"] == DBNull.Value ? 0 : rows["Term_FeeII"] == null ? 0 : rows["Term_FeeII"]);
                    business.calenderfee = Convert.ToDecimal(rows["MaterialCharge"]);
                    business.IDCardFee = Convert.ToDecimal(rows["IDCard"] == DBNull.Value ? 0 : rows["IDCard"] == null ? 0 : rows["IDCard"]);
                    business.ComputerFee = Convert.ToDecimal(rows["ITLabfee"] == DBNull.Value ? 0 : rows["ITLabfee"] == null ? 0 : rows["ITLabfee"]);
                    business.TutionFee = Convert.ToDecimal(rows["Tution_Fee"] == DBNull.Value ? 0 : rows["Tution_Fee"] == null ? 0 : rows["Tution_Fee"]);
                    business.OtherFee = Convert.ToDecimal(rows["other_Fee"] == DBNull.Value ? 0 : rows["other_Fee"] == null ? 0 : rows["other_Fee"]);
                    business.TotalFee = Convert.ToDecimal(rows["total_Fee"] == DBNull.Value ? 0 : rows["total_Fee"] == null ? 0 : rows["total_Fee"]);
                    business.monthfee = Convert.ToDecimal(rows["month_fee"]);
                    business.calenderfee = Convert.ToDecimal(rows["MaterialCharge"]);
                    business.GrandBalance = Convert.ToDecimal(rows["Schoolfund"]);
                    business.IDCardFee = Convert.ToDecimal(rows["idcard"]);
                    business.num = Convert.ToInt32(rows["noofcomputermonth"] == DBNull.Value ? 0 : rows["noofcomputermonth"] == null ? 0 : rows["noofcomputermonth"] == "" ? 0 : rows["noofcomputermonth"]);
                    business.GrandBook = Convert.ToDecimal(rows["Bookfee"] == DBNull.Value ? 0 : rows["Bookfee"] == null ? 0 : rows["Bookfee"] == "" ? 0 : rows["Bookfee"]);
                    business.GrandCalender = Convert.ToDecimal(rows["SchoolActivities"] == DBNull.Value ? 0 : rows["SchoolActivities"] == null ? 0 : rows["SchoolActivities"] == "" ? 0 : rows["SchoolActivities"]);
                    business.GrandOther = Convert.ToDecimal(rows["Sportsfee"] == DBNull.Value ? 0 : rows["Sportsfee"] == null ? 0 : rows["Sportsfee"] == "" ? 0 : rows["Sportsfee"]);

                    string charity = opration.ExecuteScalar4Command(string.Format(@"select distinct isnull(total,0) from tblCharitablemaster where
                    classname='{0}' and acadmicyear=1", Class, Convert.ToInt32(HttpContext.Current.Session["year"])));
                    business.Charitablefee = Convert.ToDecimal(charity == "" ? "0" : charity == "null" ? "0" : charity);
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetDivision(string batchcode, string classname)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select batchcode,Class_Name,division,class_id from tblclassmaster where batchcode='{0}' and Class_Name='{1}' and acadmic_year={2}", batchcode, classname, Convert.ToInt32(HttpContext.Current.Session["Year"]));

            DataTable dt = opration.GetTable4Command(selectstatment);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();

                    business.strClass = Convert.ToString(rows["Class_Name"]).ToUpper();
                    business.Class = Convert.ToInt32(rows["class_id"]);
                    business.Division = Convert.ToString(rows["division"]).ToUpper();
                    business.BatchCode = Convert.ToString(rows["batchcode"]).ToUpper();
                    ilist.Add(business);
                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetUniformAlert(Int32 uniform, string size)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {


            string uniformalert = string.Format(@"select isnull(a.stock,0) stock,b.Type,a.size,b.Id from tblUniformstock a,tblUniformTypeMaster b where a.uniform_type=b.id and uniform_type={0} and size='{1}'", uniform, size);

            DataTable dt = opration.GetTable4Command(uniformalert);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {
                    BusinessEntities business = new BusinessEntities();
                    business.num = Convert.ToInt32(rows["stock"]);
                    business.UniformType = Convert.ToString(rows["Type"]).ToUpper();
                    business.Source = Convert.ToString(rows["Size"]).ToUpper();
                    business.ID = Convert.ToInt32("ID");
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
    public static string GetFormNo(string student)
    {
        OperationClass operation = new OperationClass();
        string Result="";
        try
        {
            if (student.ToUpper() == "NEW")
                Result = operation.ExecuteScalar4Command(string.Format(@"select MAX(convert(int,form_number)) + 1 from tbladmissionfeemaster where Acadmic_Year={0}", Convert.ToInt32(HttpContext.Current.Session["year"])));
            else
                Result = operation.ExecuteScalar4Command(string.Format(@"select distinct ISNULL(Form_Number,0) from tbladmissionfeemaster 
where Acadmic_Year={0} and Applicant_type='{1}'", Convert.ToInt32(HttpContext.Current.Session["year"]), student));
            if (student.ToUpper() == "NEW" && Result == "")
                Result = "1";
        }
        catch (Exception ex)
        {

        }
        return Result;
    }
}
