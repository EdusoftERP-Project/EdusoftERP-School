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

public partial class Master_otherfeemaster : System.Web.UI.Page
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

    //insert batchdetails
    [WebMethod]
    public static string InsertupdateOtherFeeDetails(List<string> ilist)
    
    {
        string strResult = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";
            if (ilist[4] == "1")
            {
                insertstatement = string.Format(@"if not exists(select * from tblotherfeemaster where Other_Type_ID={2} and Acadmic_Year={4} and Batchcode='{0}' and Class_name=ltrim(rtrim('{1}'))) begin insert into tblotherfeemaster 
                (Batchcode,Class_name,Other_Type_ID,Fee_Amount,
                Created_On,Created_By,acadmic_year)
                values('{0}','{1}','{2}',{3},GETDATE(),upper('{5}'),{4}
                ) select 100 end else begin select 150 end ",
                  ilist[0], ilist[1].Trim(), ilist[2].ToUpper(), ilist[3],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"]);
            }
            else
            {
                insertstatement = string.Format(@"if exists(select * from tblotherfeemaster where ID={6} and Acadmic_Year={4})
begin update tblotherfeemaster set
                Batchcode='{0}',Other_Type_ID=upper('{2}'),Fee_Amount={3},Acadmic_Year={4},class_name='{1}',
                Modified_By= '{5}',modified_on= GETDATE()
                where ID={6} and Acadmic_Year={4} select 50 end else begin select 150 end ",
                  ilist[0], ilist[1].Trim(), ilist[2].ToUpper(), ilist[3],
                  Convert.ToInt32(HttpContext.Current.Session["Year"]),
                  HttpContext.Current.Session["UserID"], ilist[5]);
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
    public static List<BusinessEntities> GetExistingotherDetails(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select distinct a.ID, a.*,b.BatchCode,Roman_Keyword class,Other_Type,d.id from 
tblotherfeemaster a,tblbatchmaster b,tblclassmaster c,tblothertypemaster d where a.Other_Type_ID=d.other_type_id and a.batchcode=b.batchcode 
and a.Class_name=c.Class_name and d.Acadmic_Year=a.Acadmic_Year
--and lower(ltrim(rtrim(b.BatchCode)))=lower(ltrim(rtrim('{0}')))
and lower(ltrim(rtrim(b.BatchCode)))=iif(lower(ltrim(rtrim('{0}')))='0',b.BatchCode,'{0}')
and a.Acadmic_Year={1}
order by Class_name asc",
                                                  BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();

                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    //bussiness.BatchID = Convert.ToInt32(row["Batchcode"]);
                    bussiness.Remarks = Convert.ToString(row["Other_Type"]);
                    bussiness.NO = Convert.ToInt32(row["ID"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    bussiness.Division = Convert.ToString(row["class"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Amount"]);

                    //bussiness.BatchFor = Convert.ToString(row["Batch_for"]).ToUpper();
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);

                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);

                    ilist.Add(bussiness);

                }
            }
        }
        catch (Exception r)
        {
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingOtherDetailsOnEnter(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select distinct a.*,a.batchcode,Other_Type,d.id from tblotherfeemaster a,tblbatchmaster b,tblclassmaster c,tblothertypemaster d where a.Other_Type_ID=d.id and a.batchcode=b.batchcode and a.Class_name=c.Class_name and lower(ltrim(rtrim(a.BatchCode))) like lower(ltrim(rtrim('{0}%'))) ", BatchCode, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Remarks = Convert.ToString(row["Other_Type"]);
                    bussiness.NO = Convert.ToInt32(row["ID"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    //bussiness.Division = Convert.ToString(row["class"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["Fee_Amount"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);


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
    public static string Deletebatch(string ID, string Class_name)
    {
        string strresult = "0";
        try
        {
            OperationClass opration = new OperationClass();
            #region //old
            //strresult = opration.ExecuteScalar4Command(
            //string.Format(@"if exists(select * from tblotherfeemaster where Class_name=ltrim(rtrim('{0}')) and id={1}) 
            //                begin 
            //                    delete from tblotherfeemaster where Class_name=ltrim(rtrim('{0}')) and id={1}
            //                    select 100 
            //                end 
            //                else 
            //                begin 
            //                    select 50 
            //                end ", Class_name, ID));
            #endregion 
            #region //Arvind
            strresult = opration.ExecuteScalar4Command(
            string.Format(@"if not exists(	select * from tblotherfee as a left join tblotherfeemaster 
as b on Other_Fee_Type=other_type_id and a.Acadmic_Year=b.Acadmic_Year 
where Other_Fee_Type=(select other_type_id from tblotherfeemaster where id={0} and Class_name=ltrim(rtrim('{2}')))
and a.Acadmic_Year={1} and a.Class_name=ltrim(rtrim('{2}')))							
							begin
							 delete from tblotherfeemaster where Class_name=ltrim(rtrim('{2}')) and id={0}
							 select 100 
							  end 
                            else 
                            begin 
                                select 50 
                            end ", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]), Class_name));
            #endregion
        }
        catch (Exception ex)
        {
            return "-1";
        }
        return strresult;
    }

    [WebMethod]
    public static List<BusinessEntities> GetExistingotherpefeetyDetails(string ID)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select distinct a.*,a.batchcode, Other_Type,a.Other_Type_ID from tblotherfeemaster a,
tblbatchmaster b,tblothertypemaster d where a.Other_Type_ID=d.id and  ltrim(rtrim(a.Batchcode))=ltrim(rtrim(b.Batchcode))  and ltrim(rtrim(a.Class_name))=ltrim(rtrim(b.batch_for)) and a.acadmic_year=b.acadmic_year and a.Acadmic_Year={1} and a.id={0}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.ID = Convert.ToInt32(row["ID"]);
                    bussiness.Remarks = Convert.ToString(row["Other_Type"]);
                    bussiness.strClass = Convert.ToString(row["Class_name"]);
                    bussiness.PaidFee = Convert.ToDecimal(row["fee_Amount"]);
                    bussiness.NO = Convert.ToInt32(row["Other_Type_ID"]);
                    bussiness.BatchCode = Convert.ToString(row["batchcode"]);
                    bussiness.Year = Convert.ToInt32(row["Acadmic_Year"]);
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
    public static List<BusinessEntities> GetAdditionalType()
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format("select distinct * from tblothertypemaster where  acadmic_year={0}", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Class = Convert.ToInt32(row["other_type_id"]);
                    bussiness.strClass = Convert.ToString(row["Other_Type"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static List<BusinessEntities> GetAdditionalType1( string batchcode,string std)
    {
        string strresul = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass opration = new OperationClass();
        try
        {
            string sql = string.Format(@"select other_type_id ,Other_Type,''Fee_Amount from tblothertypemaster where  acadmic_year={0}
and other_type_id not in(select Other_Type_ID from tblotherfeemaster where Acadmic_Year={0} and  Batchcode='{1}' and Class_name='{2}' )", Convert.ToInt32(HttpContext.Current.Session["Year"]), batchcode, std);
            DataTable dt = opration.GetTable4Command(sql);
            if (dt.Rows.Count > 0)
            {
                strresul += "<tr class='header'><td style='display:none;'></td><td><b>Other Fee Type</b></td><td><b>Amount</b></td></tr>";
                foreach (DataRow row in dt.Rows)
                {
                    strresul += "<tr>";
                    strresul += "<td style='display:none;'> "+ row["other_type_id"] + "</td><td>" + row["Other_Type"] + "</td><td><input id='txt" + row["other_type_id"] + "'  class='form-control input-sm remark-box'  value='"+(row["Fee_Amount"] ==null?"0.00": row["Fee_Amount"]) +"' onkeydown='fnNumericvalidation(this);' /></td>";
                    strresul += "</tr>";
                }
                BusinessEntities bussiness = new BusinessEntities();
                bussiness.ClassGroup = strresul;
                ilist.Add(bussiness);
            }
        }
        catch (Exception m)
        {
            return null;
        }
        return ilist;
    }

}
