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

public partial class Master_BookStockMaster : System.Web.UI.Page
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

    //Workbook

    [WebMethod]
    public static string InsertupdateWorkBookDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        string insertstatement = "";
        try
        {
            insertstatement = string.Format(@"
            if not exists(select * from tblWorkbookMaster where rtrim(ltrim(LOWER(acadmic_year)))={5} and subject='{1}' and workbook_name='{2}' and class_id='{0}')
            begin
            insert into tblWorkbookMaster(class_id,subject,workbook_name,publication,rate,Acadmic_year,created_by)
            values('{0}','{1}','{2}','{3}',{4},{5},{6})
            select 1
            end else begin select -2 end", ilist[0].Trim(), ilist[1].ToUpper(), ilist[2].ToUpper(), ilist[3].ToUpper(), ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]));


            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static Int32 FunctionDelete(string strclass)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("delete from tblWorkbookMaster where class_id='{0}' and acadmic_year={1}", strclass, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            return (opration.Insert4Command(sql));
        }
        catch (Exception ex) { return -1; }
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            DataTable dt = opration.GetTable4Command(string.Format(@"select * from tblWorkbookMaster where class_id='{0}' and Acadmic_Year={1} order by workbook_ID", strclass, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussines = new BusinessEntities();
                    bussines.Subject = Convert.ToString(row["subject"]).ToUpper();
                    bussines.Workbook_name = Convert.ToString(row["workbook_name"]).ToUpper();
                    bussines.Publication = Convert.ToString(row["Publication"]).ToUpper();
                    bussines.Rate = Convert.ToString(row["rate"]);
                    ilist.Add(bussines);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    //Notebook

    [WebMethod]
    public static string InsertupdateNoteBookDetails(List<string> ilist)
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        string insertstatement = "";
        try
        {
            insertstatement = string.Format(@"
            if not exists(select * from tblNotebookMaster where acadmic_year={5} and  rtrim(ltrim(LOWER(notebook_name)))='{1}' and 
            class_ID='{0}' and rtrim(ltrim(LOWER(subject)))= rtrim(ltrim(lower('{7}'))) )
            begin
            insert into tblNotebookMaster(class_ID,notebook_name,pages,quantity,rate,Acadmic_year,created_by,subject)
            values('{0}','{1}',{2},{3},{4},{5},{6},'{7}')
            select 1
            end else begin select -2 end", ilist[0].Trim().ToUpper(), ilist[1].ToUpper(), ilist[2], ilist[3], ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]),
            Convert.ToInt32(HttpContext.Current.Session["UserID"]), ilist[5].ToUpper());
            strResult = operationclass.ExecuteScalar4Command(insertstatement);
        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }

    [WebMethod]
    public static Int32 FunctionDeleteNoteBook(string strclass)
    {
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("delete from tblNotebookMaster where class_id='{0}' and acadmic_year={1}", strclass, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            return (opration.Insert4Command(sql));
        }
        catch (Exception ex) { return -1; }
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetailsNoteBook(string strclass)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            DataTable dt = opration.GetTable4Command(string.Format(@"select * from tblNotebookMaster where class_id='{0}' and Acadmic_Year={1} order by notebook_id", strclass, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussines = new BusinessEntities();
                    bussines.Subject = Convert.ToString(row["subject"]).ToUpper();
                    bussines.Notebook_name = Convert.ToString(row["Notebook_name"]).ToUpper();
                    bussines.Quantity = Convert.ToString(row["quantity"]);
                    bussines.Rate = Convert.ToString(row["rate"]);
                    bussines.page = Convert.ToString(row["pages"]);
                    ilist.Add(bussines);
                }

            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }

    //Order Book

    [WebMethod]
    public static List<BusinessEntities> GetOrderDetails(string strclass, int isUpdated, string Ordered_date)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        DataTable dtmain = new DataTable();
        DateTime date;
        DataTable dt;
        DataTable dtNotebook1;

        try
        {
            if (Ordered_date != "null" && Ordered_date != "" && Ordered_date != "dd/MM/yyyy" && Ordered_date != null)
            {
                date = DateTime.ParseExact(Ordered_date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                Ordered_date = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[4] = null;
            }

            if (isUpdated == 6)
            {
                dt = opration.GetTable4Command(string.Format(@"
            select distinct b.order_id order_id_wb,a.workbook_ID as ID,a.subject,a.workbook_name as book_name,a.publication ,0 pages,1 quantity,a.rate,1 'type', b.ordered_quantity,0 order_id_nb
            from tblWorkbookMaster a inner join tblBookOrderMaster b on a.workbook_ID=b.work_notebook_id where a.class_id='{0}' and b.type=1 and b.ordered_date='{2}' and a.acadmic_year={1} order by workbook_id",
                 strclass, Convert.ToInt32(HttpContext.Current.Session["Year"]), Ordered_date));
            }
            else
            {
                dt = opration.GetTable4Command(string.Format(@"
            select 0 order_id_wb,workbook_ID as ID,subject,workbook_name as book_name,publication ,0 pages,1 quantity,rate,1 'type',0 order_id_nb from tblWorkbookMaster where class_id='{0}' and acadmic_year={1}
            order by workbook_id",
              strclass, Convert.ToInt32(HttpContext.Current.Session["Year"])));
            }
            dtmain.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("Book ID"),                
                    new DataColumn("Subject"),  
                    new DataColumn("book name"),
                    new DataColumn("publication"),
                    new DataColumn("rate"),
                    new DataColumn("NoteBook ID"), 
                    new DataColumn("notebook name"),  
                    new DataColumn("Pages"),
                    new DataColumn("Quantity"),
                    new DataColumn("rate notebook"),
                    new DataColumn("Workbook_Ordered_quantity"),
                    new DataColumn("Notebook_Ordered_quantity"),
                    new DataColumn("order_ID_NB"),
                    new DataColumn("order_ID_WB")
                    
                });
            //foreach (DataRow row in dt.Rows)

            if (dt.Rows.Count > 0)
            {
                DataTable dtNotebook = null;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow rows = dtmain.NewRow();

                    rows[10] = ""; rows[11] = ""; rows[12] = ""; rows[9] = "";

                    rows[1] = dt.Rows[i]["Subject"];
                    rows[0] = dt.Rows[i]["ID"];
                    rows[2] = dt.Rows[i]["book_name"];
                    rows[3] = dt.Rows[i]["publication"];
                    rows[4] = dt.Rows[i]["rate"];
                    if (isUpdated == 6)
                    {
                        rows[10] = dt.Rows[i]["Ordered_quantity"];
                        rows[12] = dt.Rows[i]["order_ID_NB"];
                        rows[13] = dt.Rows[i]["order_ID_WB"];
                    }
                    else
                    {
                        rows[10] = 0;
                        rows[12] = 0;
                    }

                    if (i == 0)
                    {
                        if (isUpdated == 6)
                        {

                            dtNotebook = opration.GetTable4Command(string.Format(@"select distinct b.order_id order_id_nb,a.notebook_id as ID,a.subject,a.notebook_name as book_name,'' publication,a.pages ,a.quantity ,a.rate,2 'type',b.ordered_quantity,0 order_id_wb 
                                from tblnotebookMaster a inner join tblBookOrderMaster b on a.notebook_id=b.work_notebook_ID where a.class_id='{0}' and ltrim(rtrim(lower(a.subject)))='{1}' and b.type=2 and b.ordered_date='{2}' order by notebook_id",
                                strclass, Convert.ToString(dt.Rows[i]["subject"]).ToLower().Trim(), Ordered_date));
                        }
                        else
                        {
                            dtNotebook = opration.GetTable4Command(string.Format(@"select 0 order_id_nb,notebook_id as ID,subject,notebook_name as book_name,'' publication,pages ,quantity ,rate,2 'type',0 order_id_wb from tblnotebookMaster where class_id='{0}' and ltrim(rtrim(lower(subject)))='{1}' order by notebook_id", strclass, Convert.ToString(dt.Rows[i]["subject"]).ToLower().Trim()));
                        }
                        if (dtNotebook != null)
                        {
                            if (dtNotebook.Rows.Count > 0)
                            {
                                rows[5] = dtNotebook.Rows[0]["ID"];
                                rows[6] = dtNotebook.Rows[0]["book_name"];
                                rows[7] = dtNotebook.Rows[0]["pages"];
                                rows[8] = dtNotebook.Rows[0]["quantity"];
                                rows[9] = dtNotebook.Rows[0]["rate"];
                                if (isUpdated == 6)
                                {
                                    rows[11] = dtNotebook.Rows[0]["Ordered_quantity"];
                                    rows[12] = dt.Rows[i]["order_ID_NB"];
                                    rows[13] = dt.Rows[i]["order_ID_WB"];
                                }
                                else
                                {
                                    rows[11] = 0;
                                    rows[12] = 0;
                                    rows[13] = 0;
                                }
                            }
                            else
                            {
                                rows[5] = "-";
                                rows[6] = "-";
                                rows[7] = "-";
                                rows[8] = "-";
                                rows[9] = "-";
                                rows[11] = "-";
                                if (dtNotebook.Rows.Count == 0)
                                {
                                    rows[12] = 0;
                                }
                                if (dt.Rows.Count == 0)
                                {
                                    rows[13] = 0;
                                }
                            }
                        }
                        else
                        {
                            rows[5] = "-";
                            rows[6] = "-";
                            rows[7] = "-";
                            rows[8] = "-";
                            rows[9] = "-";
                            rows[11] = "-";
                            if (dtNotebook.Rows.Count == 0)
                            {
                                rows[12] = 0;
                            }
                            if (dt.Rows.Count == 0)
                            {
                                rows[13] = 0;
                            }
                        }
                    }
                    else
                    {
                        if (Convert.ToString(dt.Rows[i - 1]["subject"]) != Convert.ToString(dt.Rows[i]["subject"]))
                        {
                            if (isUpdated == 6)
                            {
                                dtNotebook = opration.GetTable4Command(string.Format(@"select distinct b.order_id order_id_nb,a.notebook_id as ID,a.subject,a.notebook_name as book_name,'' publication,a.pages ,a.quantity ,a.rate,2 'type',b.ordered_quantity ,0 order_id_wb
                                from tblnotebookMaster a inner join tblBookOrderMaster b on a.notebook_id=b.work_notebook_ID where a.class_id='{0}' and ltrim(rtrim(lower(a.subject)))='{1}' and b.type=2 and b.ordered_date='{2}'",
                                strclass, Convert.ToString(dt.Rows[i]["subject"]).ToLower().Trim(), Ordered_date));
                            }
                            else
                                dtNotebook = opration.GetTable4Command(string.Format(@"select 0 order_id_nb,notebook_id as ID,subject,notebook_name as book_name,'' publication,pages ,quantity ,rate,2 'type',0 order_id_wb from tblnotebookMaster where class_id='{0}' and ltrim(rtrim(lower(subject)))='{1}'", strclass, Convert.ToString(dt.Rows[i]["subject"]).ToLower().Trim()));

                            if (dtNotebook != null)
                            {
                                if (dtNotebook.Rows.Count > 0)
                                {
                                    rows[5] = dtNotebook.Rows[0]["ID"];
                                    rows[6] = dtNotebook.Rows[0]["book_name"];
                                    rows[7] = dtNotebook.Rows[0]["pages"];
                                    rows[8] = dtNotebook.Rows[0]["quantity"];
                                    rows[9] = dtNotebook.Rows[0]["rate"];
                                    if (isUpdated == 6)
                                    {
                                        rows[11] = dtNotebook.Rows[0]["Ordered_quantity"];
                                        rows[12] = dt.Rows[i]["order_ID_NB"];
                                        rows[13] = dt.Rows[i]["order_ID_WB"];
                                    }
                                    else
                                    {
                                        rows[11] = 0;
                                        rows[12] = 0;
                                        rows[13] = 0;
                                    }
                                }
                                else
                                {
                                    rows[5] = "-";
                                    rows[6] = "-";
                                    rows[7] = "-";
                                    rows[8] = "-";
                                    rows[9] = "-";
                                    rows[11] = "-";
                                    if (dtNotebook.Rows.Count == 0)
                                    {
                                        rows[12] = 0;
                                    }
                                    if (dt.Rows.Count == 0)
                                    {
                                        rows[13] = 0;
                                    }
                                }
                            }
                            else
                            {
                                rows[5] = "-";
                                rows[6] = "-";
                                rows[7] = "-";
                                rows[8] = "-";
                                rows[9] = "-";
                                rows[11] = "-";
                                if (dtNotebook.Rows.Count == 0)
                                {
                                    rows[12] = 0;
                                }
                                if (dt.Rows.Count == 0)
                                {
                                    rows[13] = 0;
                                }
                            }
                        }
                        else
                        {
                            rows[5] = "-";
                            rows[6] = "-";
                            rows[7] = "-";
                            rows[8] = "-";
                            rows[9] = "-";
                            rows[11] = "-";
                            if (dtNotebook.Rows.Count == 0)
                            {
                                rows[12] = 0;
                            }
                            else if (dt.Rows.Count == 0)
                            {
                                rows[13] = 0;
                            }
                        }

                    }
                    if (Convert.ToString(rows[13]) == "")
                        rows[13] = "0";
                    if (Convert.ToString(rows[12]) == "")
                        rows[12] = "0";


                    dtmain.Rows.Add(rows);
                }
            }
            if (isUpdated == 6)
            {
                dtNotebook1 = opration.GetTable4Command(string.Format(@"
                    select distinct b.order_id order_id_nb,a.notebook_id as ID,a.subject,a.notebook_name as book_name,'' publication,a.pages ,a.quantity ,a.rate,2 'type',ordered_quantity ,0 order_id_wb
                    from tblnotebookMaster a inner join tblBookOrderMaster b on a.notebook_id=b.work_notebook_id where a.class_id='{0}' and ltrim(rtrim(lower(subject))) 
                    not in (select ltrim(rtrim(lower(subject))) from tblworkbookmaster where class_id='{0}') and type=2 and b.ordered_date='{1}'",
                strclass, Ordered_date));
            }
            else
                dtNotebook1 = opration.GetTable4Command(string.Format(@"select 0 order_id_nb,notebook_id as ID,subject,notebook_name as book_name,'' publication,pages ,quantity ,rate,2 'type',0 order_id_wb from tblnotebookMaster where class_id='{0}'  and ltrim(rtrim(lower(subject))) not in (select ltrim(rtrim(lower(subject))) from tblworkbookmaster where class_id='{0}')", strclass));
            if (dtNotebook1 != null)
            {
                if (dtNotebook1.Rows.Count > 0)
                {
                    foreach (DataRow rt in dtNotebook1.Rows)
                    {
                        DataRow rr = dtmain.NewRow();
                        rr[12] = ""; rr[13] = "";

                        rr[1] = rt["Subject"];
                        rr[0] = "-";
                        rr[2] = "-";
                        rr[3] = "-";
                        rr[4] = "-";
                        rr[5] = rt["ID"];
                        rr[6] = rt["book_name"];
                        rr[7] = rt["pages"];
                        rr[8] = rt["quantity"];
                        rr[9] = rt["rate"];
                        if (isUpdated == 6)
                        {
                            rr[11] = rt["Ordered_quantity"];
                            rr[13] = rt["order_id_wb"];
                            rr[12] = rt["order_id_nb"];
                        }
                        else
                        {
                            rr[11] = 0;

                            if (dt.Rows.Count == 0)
                            {
                                rr[13] = 0;
                            }
                            if (dtNotebook1.Rows.Count == 0)
                            {
                                rr[12] = 0;
                            }
                        }
                        if (Convert.ToString(rr[13]) == "")
                            rr[13] = "0";
                        if (Convert.ToString(rr[12]) == "")
                            rr[12] = "0";
                        dtmain.Rows.Add(rr);
                    }
                }
            }
            HttpContext.Current.Session["dtmain"] = dtmain;
            foreach (DataRow r1 in dtmain.Rows)
            {
                BusinessEntities bussines = new BusinessEntities();
                //bussines.ID = Convert.ToInt32(strclass.ToString());
                bussines.Order_ID_nb = Convert.ToInt32(r1["order_id_nb"]);
                bussines.Order_ID_wb = Convert.ToInt32(r1["order_id_wb"]);
                bussines.Workbook_ID = Convert.ToString(r1["Book ID"]);
                bussines.Subject = Convert.ToString(r1["subject"]).ToUpper();
                bussines.Name = Convert.ToString(r1["book name"]).ToUpper();
                bussines.Publication = Convert.ToString(r1["Publication"]).ToUpper();
                bussines.Rate = Convert.ToString(r1["rate"]);

                bussines.Notebook_ID = Convert.ToString(r1["notebook ID"]);
                bussines.page = Convert.ToString(r1["Pages"]);
                bussines.NoteBookName = Convert.ToString(r1["notebook name"]).ToUpper();
                bussines.Quantity = Convert.ToString(r1["quantity"]);
                bussines.NotebookRate = Convert.ToString(r1["rate notebook"]);

                bussines.NoteBook_quantity = Convert.ToString(r1["Notebook_Ordered_quantity"]);
                bussines.WorkBook_quantity = Convert.ToString(r1["Workbook_Ordered_quantity"]);

                ilist.Add(bussines);
            }
        }


        catch (Exception ex)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateOrderDetails(List<string> ilist)
    {
        string strResult = "";
        DateTime date;
        OperationClass operationclass = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();

        try
        {
            if (ilist[4] != "null" && ilist[4] != "" && ilist[4] != "dd/MM/yyyy" && ilist[4] != null)
            {
                date = DateTime.ParseExact(ilist[4], "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
                ilist[4] = date.ToString("MM/dd/yyyy");
            }
            else
            {
                ilist[4] = null;
            }
            string insertstatement = "";
            if (Convert.ToInt32(ilist[5]) == 5)
            {

                insertstatement = string.Format(@"if not exists(select * from tblBookOrderMaster where class_id='{0}' and work_notebook_ID={1} and Acadmic_year={5} and type={2} and class_ID='{0}')
begin insert into tblBookOrderMaster(
Class_ID,
work_notebook_ID,
type,
Ordered_quantity,
ordered_date,
Acadmic_year,
Created_by
)
values('{0}',{1},{2},{3},'{4}',{5},{6})
select 1
end else begin select -2 end", ilist[0].Trim() == "" ? "0" : ilist[0].Trim() == "null" ? "0" : ilist[0].Trim(),
                                  ilist[1] == "" ? "0" : ilist[1] == "null" ? "0" : ilist[1],
                                  ilist[2] == "" ? "0" : ilist[2] == "null" ? "0" : ilist[2],
                                  ilist[3] == "" ? "0" : ilist[3] == "null" ? "0" : ilist[3],
                                  ilist[4], Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"])); ;
            }
            else if (Convert.ToInt32(ilist[5]) == 6)
            {
                insertstatement = string.Format(@"update tblbookorderMaster set Ordered_quantity={0}, Arrival_date='{1}', 
isreceived=1, modified_by={3},modified_on=getdate() where order_id={2} select 4",
                                            ilist[3], ilist[4], ilist[6], Convert.ToInt32(HttpContext.Current.Session["UserID"]));
            }


            strResult = operationclass.ExecuteScalar4Command(insertstatement);


        }
        catch (Exception ex)
        {
            return null;
        }
        return strResult;
    }
}
