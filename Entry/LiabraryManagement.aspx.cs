using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
public partial class Entry_LiabraryManagement : System.Web.UI.Page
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
    public static List<BusinessEntities> GetBookswithcategory(string BookName, string category)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        //List<string> ilist = new List<string>();
        OperationClass op=new OperationClass();
        string retrive;
        //retrive = string.Format(@"select BookTitle from tblbookmaster where Category_ID={0}", BookName);
        try
        {
            retrive = string.Format(@"select BookCode,BookTitle,ISBN,Publish_Year,ID,Author from tblbookmaster where  category_id={1} and (issued_quantity)!=Quanity order by BookTitle", BookName, category);
            DataTable dt = op.GetTable4Command(retrive);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                {

                    BusinessEntities business = new BusinessEntities();
                    business.BookType = Convert.ToString(rows["BookCode"]);
                    business.BookName = Convert.ToString(rows["BookTitle"]);
                    business.ISBN = Convert.ToString(rows["ISBN"]);
                    business.PublishYear = Convert.ToString(rows["Publish_Year"]);
                    business.Author = Convert.ToString(rows["author"]);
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
    public static string InsertupdateBook(List<string> ilist)
    {
        string strResult = "Error" ;
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
          
            DateTime datecheque = new DateTime();

            if (ilist[10] != "null" && ilist[10] != "" && ilist[10] != "dd/mm/yyyy")
            {
                datecheque = DateTime.ParseExact(ilist[10], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[10] = datecheque.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[11] = null;
            }
            if (ilist[11] != "null" && ilist[11] != "" && ilist[11] != "dd/mm/yyyy")
            {
                datecheque = DateTime.ParseExact(ilist[11], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[11] = datecheque.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[11] = null;
            }
            string insertstatement = "";
            if (ilist[14] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from  tblliabrarydetails where Isreturned=0 and Student_Code={1}
and lower(rtrim(ltrim(BookCode)))=ltrim(rtrim(lower('{12}'))))
begin
insert into tblliabrarydetails(Acadmic_year,Student_Code,GR_Number,Batch_Code,Roll_Number,BookCode,Category_ID,RackNumber,
Return_date,Fine_Amount,Returned_on,Created_on,Created_By,Modified_on,Modified_By,Isreturned,class_name,division)
values({0},{1},'{2}','{3}',{4},'{5}',{6},{7},'{8}',0,null,getdate(),'{9}',null,null,0,'{10}','{11}')

select @@identity
update tblbookmaster set Issued_Quantity=isnull(Issued_Quantity,0)+1 where ltrim(rtrim(lower(BookCode)))=lower(ltrim(rtrim('{12}')))
end else begin select -2 end",
    Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[0], ilist[1], ilist[2], ilist[3], ilist[7], ilist[8],
    ilist[9], ilist[10], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[15], ilist[16],ilist[17]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);
            }
            else
            {
                if (ilist[13] != "")
                {
                    datecheque = DateTime.ParseExact(ilist[11], "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    System.TimeSpan diffResult = DateTime.Now - datecheque;

                    insertstatement = string.Format(@"update tblliabrarydetails set Isreturned=1 ,Returned_on='{0}',Fine_Amount={2} where entryno={1} and Isreturned=0 update tblbookmaster set Issued_Quantity=isnull(Issued_Quantity,1)-1 where bookcode=(select bookcode from tblliabrarydetails where entryno={1}) select {1}", ilist[11], ilist[13], ilist[4]);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where 
                    acadmic_year={0} and fee_type=16", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    insertstatement = string.Format(@"INSERT INTO tblfeemaster
                      (Receipt_No, Applicant_No, GR_Number, Batch_Code, Class_ID, Division, Roll_Number, Receipt_Amount,
                        Particulars, Fee_Type,Created_On, Created_By, Acadmic_Year) VALUES 
                        ({0},'{1}',{2},'{3}','{4}','{5}',{6},{7},'{8}',16,getdate(),{9},{10}) select @@identity",
                            ReceiptNo, ilist[0], ilist[1], ilist[2], ilist[15], ilist[16], ilist[3], ilist[4], ilist[5],
                            Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));
                }
                else{

                    datecheque = DateTime.ParseExact(ilist[11], "MM/dd/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    System.TimeSpan diffResult = DateTime.Now - datecheque;

                    insertstatement = string.Format(@"update tblliabrarydetails set Isreturned=1 ,Returned_on='{0}',Fine_Amount={2} where entryno={1} and Isreturned=0 update tblbookmaster set Issued_Quantity=isnull(Issued_Quantity,1)-1 where bookcode=(select bookcode from tblliabrarydetails where entryno={1}) select {1}", ilist[11], ilist[13], ilist[4]);
                    strResult = operationclass.ExecuteScalar4Command(insertstatement);

                    Int32 ReceiptNo = Convert.ToInt32(operationclass.ExecuteScalar4Command(string.Format(@"select isnull(max(receipt_no),0)+1 from tblfeemaster where 
                    acadmic_year={0} and fee_type=16", System.Convert.ToInt32(HttpContext.Current.Session["Year"]))));

                    insertstatement = string.Format(@"INSERT INTO tblfeemaster
                      (Receipt_No, Applicant_No, GR_Number, Batch_Code, Class_ID, Division, Roll_Number, Receipt_Amount,
                        Particulars, Fee_Type,Created_On, Created_By, Acadmic_Year) VALUES 
                        ({0},'{1}',{2},'{3}','{4}','{5}',{6},{7},'{8}',16,getdate(),{9},{10}) select @@identity",
                            ReceiptNo, ilist[0], ilist[1], ilist[2], ilist[15], ilist[16], ilist[3], ilist[4], ilist[5],
                            Convert.ToInt32(HttpContext.Current.Session["UserID"]), Convert.ToInt32(HttpContext.Current.Session["Year"]));

                }
                    operationclass.ExecuteScalar4Command(insertstatement);

                    //                    insertstatement = string.Format(@"update tblliabrarydetails set isreturned=1 ,Returned_on='{0}' where entryno={1}  and Isreturned=0 
                    //                    update tblbookmaster set Issued_Quantity=isnull(Issued_Quantity,1)-1 where bookcode=(select bookcode from 
                    //                    tblliabrarydetails where entryno={1}) select {1} ", ilist[11], ilist[13]);
                    //                    strResult = operationclass.ExecuteScalar4Command(insertstatement);
               
           
           
            }
        }
        catch (Exception)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingFeeEntryDetails(Int32 ReceiptNumber)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();

        try
        {
            string sql = string.Format(@"select distinct a.EntryNo,
a.Acadmic_Year,
isnull(a.Roll_Number,0) Roll_Number,
student_code,
isnull(Surname,'')Surname,
isnull(Name,'') Name,
isnull(Father_Name,'') Father_Name,
isnull(a.GR_Number,0) GR_Number,a.division,
Fine_Amount Fee_Paid
,BatchCode,Batch_for,a.BookCode,a.Category_ID,a.RackNumber
,convert(varchar,a.Return_date,103) DueDate,convert(varchar,a.Created_On,106) CreatedOn,convert(varchar,a.Created_On,101) Created_On 
from tblliabrarydetails a,tblbatchmaster b,tbladmissionfeemaster c where 
convert(varchar,a.batch_code)=convert(varchar,b.batchcode) and a.division=c.division and a.class_name=c.class_name
and c.Applicant_type in (select convert(varchar,student_code) 
from tblliabrarydetails where EntryNo={0} and Isreturned=0  and Acadmic_Year={1})
 and  a.EntryNo={0} and a.Acadmic_Year={1} and c.acadmic_year=a.acadmic_year and Isreturned=0 and b.batch_for=c.class_Name", ReceiptNumber, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                    bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();

                    bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                    bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                    bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);
                    bussiness.Division = Convert.ToString(row["division"]);
                    bussiness.DueDate = Convert.ToString(row["DueDate"]) == "01/01/1900" ? "" : Convert.ToString(row["DueDate"]); ;
                    bussiness.CreatedDate = Convert.ToString(row["CreatedOn"]);
                    bussiness.Applicant = Convert.ToString(row["student_code"]);
                    bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                    bussiness.Date = Convert.ToString(row["Created_On"]);
                    bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"].ToString());
                    bussiness.BookName = Convert.ToString(row["BookCode"]) == "NULL" ? "" : Convert.ToString(row["BookCode"]).ToUpper();
                    bussiness.Remark3 = Convert.ToString(row["RackNumber"]).ToUpper();

                    bussiness.Category = Convert.ToString(row["Category_Id"]);
                    string selectstatment = string.Format(@"select a.BookCode,Issued_Quantity,Stock,a.RackNumber,BookTitle,Author,Publish_Year from tblbookmaster a,tblstockmaster b where a.BookCode=b.BookCode and ltrim(lower(b.Bookcode)) = ltrim(lower('{0}')) and category_id={1} order by a.Bookcode", bussiness.BookName, bussiness.Category);

                    DataTable dtdetails = opration.GetTable4Command(selectstatment);

                    if (dtdetails != null)
                        if (dtdetails.Rows.Count > 0)
                            foreach (DataRow rr in dtdetails.Rows)
                            {
                                bussiness.Title = Convert.ToString(rr["BookTitle"]).ToUpper();
                                bussiness.Author = Convert.ToString(rr["Author"]).ToUpper();
                                bussiness.PublishYear = Convert.ToString(rr["Publish_Year"]).ToUpper();
                                bussiness.Remark1 = Convert.ToString(rr["Stock"]);
                                bussiness.Remark2 = Convert.ToString(rr["Issued_Quantity"]);

                            }
                    DateTime datecheque = DateTime.ParseExact(bussiness.DueDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                    //DateTime.Now-datecheque
                    System.TimeSpan diffResult = DateTime.Now - datecheque;
                    bussiness.NO = diffResult.Days == -1 ? 0 : diffResult.Days;
                    ilist.Add(bussiness);


                }
            }
        }
        catch (Exception)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static void ViewFile(string ReceiptNo)
    {
        try
        {
            OperationClass operationclass = new OperationClass();
            //Create Text File 
            //get data from tbladdminsion
            //get data from tbladdminsion
            DataTable dt = operationclass.GetTable4Command(string.Format("select Receipt_no Receiptno,isnull(c.Roll_Number,0) Rollnumber,upper(SurName+' '+Father_Name+' '+Name) as 'Name',case when isnull(c.Gr_Number,0)=0 then 'N.A' else c.Gr_Number end 'GRNumber',Rtrim(ltrim(upper(Form_Number))) 'FormNumber',upper(Applicant_no) 'code', balance_amount 'TotalFee',receipt_amount 'PaidFee',(balance_amount - receipt_amount ) 'Balance',convert(varchar,a.created_on,103) date,Batch_for 'Class',b.Stream,Class_Group, case when isnull(upper(Subjects),'')= 'null' then '' end subjects,particulars,isnull(upper(Division),'') division,case when ltrim(rtrim(Cheque_DD_No))='null' then 0 else isnull(Cheque_DD_No,0) end cno,convert(varchar(12),Cheque_date,103) cdate,isnull(Bank_Name,'') bank,isnull(Branch,'') Branch from tblbatchmaster b,tblfeemaster a,tblstudentmaster c where a.batch_id=b.batch_Id and a.applicant_no =c.Student_Code and fee_type= 4 and a.receipt_no={0} and a.acadmic_year={1}", ReceiptNo, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            HttpContext.Current.Session["FileName"] = HttpContext.Current.Session["FileName"] = operationclass.createExamReceiptTextFile(dt, "misfeereceipt.txt", "MIS fee");

        }
        catch (Exception)
        {

            throw;
        }

    }

    [WebMethod]
    public static List<BusinessEntities> GetavailableBooks(string Bookcode, string category)
    
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
            string selectstatment = string.Format(@"select a.BookCode,Issued_Quantity,Quanity,a.RackNumber,a.booktitle
from tblbookmaster a left join tblstockmaster b 
on a.BookCode=b.BookCode where ltrim(upper(a.BookTitle)) like ltrim(upper('{0}%')) and category_id={1} order by a.Bookcode", Bookcode, category);

            DataTable dtdetails = operation.GetTable4Command(selectstatment);

            if (dtdetails != null)
                if (dtdetails.Rows.Count > 0)
                    foreach (DataRow row in dtdetails.Rows)
                    {
                        BusinessEntities business = new BusinessEntities();
                        business.Access = Convert.ToString(row["booktitle"]);
                        business.Remark1 = Convert.ToString(row["Quanity"]);
                        business.Remark2 = Convert.ToString(row["Issued_Quantity"]);
                        business.Remark3 = Convert.ToString(row["RackNumber"]).ToUpper();
                        ilist.Add(business);
                    }
        }
        catch (Exception)
        {
            return null;
        }
        return ilist;
    }
    [WebMethod]
    public static List<BusinessEntities> GetDetailsOnStudentCode(string Code, string studentcode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            opration.AcadmicYear();
        try
        {

            if (studentcode == "1")
            {
                string selectstatment = string.Format(@"select distinct Applicant_Type Student_Code, a.SurName,a.Name,a.Father_Name,batchCode,a.Gr_Number,Batch_for,a.roll_number,a.class_name,a.division 
from tbladmissionfeemaster a,tblbatchmaster c where convert(varchar,a.batch_code)=convert(varchar,c.batchcode)  and 
a.acadmic_year={0} and a.acadmic_year=c.acadmic_year and lower(applicant_type)!='new' and applicant_type='{1}' and isnull(iscancelled,0)=0 and 
lower(rtrim(ltrim(batch_for)))=lower(rtrim(ltrim(class_name)))", Convert.ToInt32(HttpContext.Current.Session["Year"]), Code);


                DataTable dt = opration.GetTable4Command(selectstatment);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                        bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                        bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                        bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                        bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                        bussiness.StudentCode = Convert.ToString(row["Student_Code"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                        bussiness.RollNumber = Convert.ToInt32(row["roll_number"].ToString());
                        bussiness.strClass = Convert.ToString(row["class_Name"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        ilist.Add(bussiness);
                    }
                }
            }
            else
            {
                string sql = string.Format(@"select distinct a.EntryNo,
                        a.Acadmic_Year,
             isnull(a.Roll_Number,0) Roll_Number,
               student_code,
              isnull(Surname,'')Surname,
              isnull(Name,'') Name,
               isnull(Father_Name,'') Father_Name,
             isnull(a.GR_Number,0) GR_Number,a.division,
             Fine_Amount Fee_Paid
            ,BatchCode,Batch_for,a.BookCode,a.Category_ID,a.RackNumber
            ,convert(varchar,a.Return_date,103) DueDate,convert(varchar,a.Created_On,106) CreatedOn,convert(varchar,a.Created_On,101) Created_On 
            from tblliabrarydetails a,tblbatchmaster b,tbladmissionfeemaster c where 
            convert(varchar,a.batch_code)=convert(varchar,b.batchcode) and a.division=c.division and a.class_name=c.class_name
              and c.Applicant_type in (select convert(varchar,student_code) 
             from tblliabrarydetails where student_code={0} and Isreturned=0  and Acadmic_Year={1})
           and  a.student_code={0} and a.Acadmic_Year={1} and c.acadmic_year=a.acadmic_year and Isreturned=0 and b.batch_for=c.class_Name", Code, Convert.ToInt32(HttpContext.Current.Session["Year"]));
                DataTable dt = opration.GetTable4Command(sql);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        //bussiness.ID = Convert.ToInt32(row["Batch_ID"]);
                        bussiness.BatchCode = Convert.ToString(row["BatchCode"]).ToUpper();
                        bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                        bussiness.AccountId = Convert.ToInt32(row["EntryNo"]);
                        bussiness.Name = Convert.ToString(row["Name"]) == "NULL" ? "" : Convert.ToString(row["Name"]).ToUpper();
                        bussiness.FatherName = Convert.ToString(row["Father_Name"]) == "NULL" ? "" : Convert.ToString(row["Father_Name"]).ToUpper();
                        bussiness.SurName = Convert.ToString(row["SurName"]) == "NULL" ? "" : Convert.ToString(row["SurName"]).ToUpper();
                        bussiness.PaidFee = Convert.ToDecimal(row["Fee_Paid"]);
                        bussiness.Division = Convert.ToString(row["division"]);
                        bussiness.DueDate = Convert.ToString(row["DueDate"]) == "01/01/1900" ? "" : Convert.ToString(row["DueDate"]); ;
                        bussiness.CreatedDate = Convert.ToString(row["CreatedOn"]);
                        bussiness.Applicant = Convert.ToString(row["student_code"]);
                        bussiness.GRNumber = Convert.ToString(row["Gr_Number"]);
                        bussiness.Date = Convert.ToString(row["Created_On"]);
                        bussiness.RollNumber = Convert.ToInt32(row["Roll_Number"].ToString());
                        bussiness.BookName = Convert.ToString(row["BookCode"]) == "NULL" ? "" : Convert.ToString(row["BookCode"]).ToUpper();
                        bussiness.Remark3 = Convert.ToString(row["RackNumber"]).ToUpper();

                        bussiness.Category = Convert.ToString(row["Category_Id"]);
                        string selectstatment = string.Format(@"select a.BookCode,Issued_Quantity,Stock,a.RackNumber,BookTitle,Author,Publish_Year from tblbookmaster a,tblstockmaster b where a.BookCode=b.BookCode and ltrim(lower(b.Bookcode)) = ltrim(lower('{0}')) and category_id={1} order by a.Bookcode", bussiness.BookName, bussiness.Category);

                        DataTable dtdetails = opration.GetTable4Command(selectstatment);

                        if (dtdetails != null)
                            if (dtdetails.Rows.Count > 0)
                                foreach (DataRow rr in dtdetails.Rows)
                                {
                                    bussiness.Title = Convert.ToString(rr["BookTitle"]).ToUpper();
                                    bussiness.Author = Convert.ToString(rr["Author"]).ToUpper();
                                    bussiness.PublishYear = Convert.ToString(rr["Publish_Year"]).ToUpper();
                                    bussiness.Remark1 = Convert.ToString(rr["Stock"]);
                                    bussiness.Remark2 = Convert.ToString(rr["Issued_Quantity"]);

                                }
                        DateTime datecheque = DateTime.ParseExact(bussiness.DueDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                        //DateTime.Now-datecheque
                        System.TimeSpan diffResult = DateTime.Now - datecheque;
                        bussiness.NO = diffResult.Days == -1 ? 0 : diffResult.Days;
                        ilist.Add(bussiness);


                    }

                }
            }
        }

        catch (Exception)
        {
        }
        return ilist;
   
    }

}
