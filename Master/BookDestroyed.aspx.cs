using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Globalization;

public partial class Reports_BookDestroyed : System.Web.UI.Page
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
    public static List<BusinessEntities> GetBookAuthor(string Author, string BookId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass(); string sql = "";
        try
        {
            if (Convert.ToInt32(BookId) > 0)
                sql = string.Format("select BookTitle,Category_ID from tblbookmaster where (Category_id)={0} and ID={1}", Author.Trim().ToUpper(), BookId);
            else
                sql = string.Format("select BookTitle,Category_ID from tblbookmaster where (Category_id)={0}", Author.Trim().ToUpper(), BookId);

            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["BookTitle"]);
                business.num = Convert.ToInt32(dtstandard.Rows[i]["Category_ID"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }






    [WebMethod]
    public static string insertdestroyedbook(List<string> ilist)
    {
        string strResult = "";
        try
        {
            List<BusinessEntities> iilist = new List<BusinessEntities>();
            string insertstatement = "0", sql;
            OperationClass operationclass = new OperationClass();
            if (ilist[8] == "1")
            {
                if (ilist[5] != "")
                {
                    insertstatement = string.Format(@"if not exists(select * from tblBookDestroyed 
where rtrim(ltrim(LOWER(BookCategory)))={0} and rtrim(ltrim(LOWER(Title)))={1} and rtrim(ltrim(LOWER(QuantityDestroyed)))={2} and rtrim(ltrim(LOWER(StudentCode)))={3} and rtrim(ltrim(LOWER(class)))='{4}' and rtrim(ltrim(LOWER(RollNo)))={5} and rtrim(ltrim(LOWER(FineAmount)))={6})  
               begin
                insert into tblBookDestroyed
                (BookCategory,'Title',QuantityDestroyed,StudentCode,class,RollNo,FineAmount,remark,Created_On,Created_By,bookid)
                values({0},{1},{2},{3},'{4}',{5},{6},'{7}',getdate(),{8},{9})select 100 end else begin select 150 end",
                                                                                         ilist[0], ilist[1], ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[10]);
                }
                else
                {
                    insertstatement = string.Format(@"if not exists(select * from tblBookDestroyed 
where rtrim(ltrim(LOWER(BookCategory)))={0} and rtrim(ltrim(LOWER(Title)))={1} and rtrim(ltrim(LOWER(QuantityDestroyed)))={2})  
               begin
                insert into tblBookDestroyed
                (BookCategory,Title,QuantityDestroyed,remark,Created_On,Created_By,bookid)
                values({0},{1},{2},'{3}',getdate(),{4},{5})select 100 end else begin select 150 end",
                                                                                      ilist[0], ilist[1], ilist[2], ilist[7], Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[10]);
                }
                strResult = operationclass.ExecuteScalar4Command(insertstatement);

            }

            else
            {
                insertstatement = string.Format(@"if exists(select * from tblBookDestroyed where ID={9})
begin update tblBookDestroyed set BookCategory={0},Title={1},QuantityDestroyed={2},StudentCode={3},class='{4}',RollNo={5},FineAmount={6},remark='{7}',bookid={10} where ID={9} 
select 50 end else begin select 10 end",
                                 ilist[0].ToUpper(), ilist[1].ToUpper(),
                                 ilist[2], ilist[3], ilist[4], ilist[5], ilist[6], ilist[7],
                                 Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[9], ilist[10]);

                strResult = operationclass.ExecuteScalar4Command(insertstatement);

            }
        }
        



        catch (Exception)
        {

        }

        return strResult;
    }



    [WebMethod]
    public static List<BusinessEntities> updaterecords(string srd, string BookId)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opc = new OperationClass();
        try
        {
            string sql = "";
            if (srd == "0")

                sql = string.Format(@"select distinct b.ID,a.ID 'BookId',b.bookid,isnull((b.BookCategory),0)BookCategory,Category_name,Title,QuantityDestroyed,
isnull((StudentCode),0)StudentCode,isnull((class),0)class,isnull((RollNo),0)RollNo,
isnull((FineAmount),0)FineAmount,remark 
from tblBookDestroyed b,tblbookcategorymaster c,tblbookmaster a 
where b.BookCategory=c.bookcategoryID and c.BookCategoryID=a.Category_ID and b.Title=a.id"
                        );

            else
                sql = string.Format(@"select distinct b.ID,a.ID 'BookId',b.bookid ,isnull((b.BookCategory),0)BookCategory,Category_name,Title,QuantityDestroyed,isnull((StudentCode),0)StudentCode,isnull((class),0)class,isnull((RollNo),0)RollNo,isnull((FineAmount),0)FineAmount,remark 
from tblBookDestroyed b,tblbookcategorymaster c ,tblbookmaster a
where b.ID={0} and b.BookCategory=c.bookcategoryID and b.Title=a.id and b.q=a.Category_ID", srd);
            DataTable dt = opc.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);

                    bussiness.Jan = Convert.ToInt32(row["BookCategory"]);
                    bussiness.Name = Convert.ToString(row["Category_name"]).ToString();

                    bussiness.num = Convert.ToInt32(row["BookId"]);
                    bussiness.Name1 = Convert.ToString(row["Title"]);
                    bussiness.Phone = Convert.ToInt32(row["QuantityDestroyed"]);
                    bussiness.ReceiptNo = Convert.ToInt32(row["StudentCode"]);
                    bussiness.Religion = Convert.ToString(row["class"]);
                    bussiness.RollNumber = Convert.ToInt32(row["RollNo"]);
                    bussiness.RenewAmount = Convert.ToDecimal(row["FineAmount"]);
                    bussiness.Remark1 = Convert.ToString(row["remark"]);
                    bussiness.AC = Convert.ToString(row["bookid1"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

}


