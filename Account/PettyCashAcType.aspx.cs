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
using System.Globalization;

public partial class Account_PettyCashAcType : System.Web.UI.Page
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
    public static string NewPettyCashEntry(List<string> ilist)
    {

        OperationClass operation = new OperationClass();
        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operation.AcadmicYear();

        string strresult = "", str = "";
        string qry = "";
        try
        {
            if (ilist[1] == "1")
            {
                //                strresult = string.Format(@"if not exists(select ID from tbl_PettyCashEntry where PettyCashType='{0}' and Acadamic_Year={10})
                //begin 
                //INSERT INTO tbl_PettyCashEntry 
                //(PettyCashType, CreatedOn, BalanceAmount, Opening_balance, DateOfOpening, Address, LogoPath, QrCodepath, BarcodePath, PanCardNo, Acadamic_Year, AccountHolderName)
                //VALUES (
                //UPPER(LEFT('{0}',1))+LOWER(SUBSTRING('{0}',2,LEN('{0}'))),
                //GETDATE(),'{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}',
                //{10},((SELECT MAX(isnull(AccountHolderName,0)) FROM tbl_PettyCashEntry WHERE Acadamic_Year={10})+1))
                //select 100 end else begin select 160 end",
                //ilist[0], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[2], ilist[2], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["Year"]));

                strresult = string.Format(@"if not exists(select ID from tbl_PettyCashEntry where PettyCashType='{0}' and Acadamic_Year={1})
begin 
INSERT INTO tbl_PettyCashEntry 
(PettyCashType, CreatedOn, BalanceAmount, Opening_balance, DateOfOpening, Address, LogoPath, QrCodepath, BarcodePath, PanCardNo, UpiId, Acadamic_Year, AccountHolderName)
VALUES (
UPPER(LEFT('{0}',1))+LOWER(SUBSTRING('{0}',2,LEN('{0}'))),
GETDATE(),'{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}',
{1},((SELECT isnull(MAX(isnull(AccountHolderName,0)),0) FROM tbl_PettyCashEntry WHERE Acadamic_Year={1})+1))
select 100 end else begin select 160 end",
ilist[0], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[2], ilist[2], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10]);

                str = operation.ExecuteScalar4Command(strresult);
            }
            else
            {
                //                strresult = string.Format(@"if exists(select ID from tbl_PettyCashEntry where PettyCashType='{0}' and Acadamic_Year={11})
                //begin 
                //UPDATE tbl_PettyCashEntry 
                //SET PettyCashType = UPPER(LEFT('{0}',1))+LOWER(SUBSTRING('{0}',2,LEN('{0}'))),
                //Modified_On = GETDATE(),
                //BalanceAmount='{3}', Opening_balance='{4}', DateOfOpening='{5}', Address='{6}', LogoPath='{7}', QrCodepath='{8}', BarcodePath='{9}', PanCardNo='{10}'
                //WHERE Id = {1} select 110 end else begin select 150 end",
                //ilist[0], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[2], ilist[2], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], Convert.ToInt32(HttpContext.Current.Session["Year"]));

                strresult = string.Format(@"if exists(select ID from tbl_PettyCashEntry where PettyCashType='{0}' and Acadamic_Year={2})
begin 
UPDATE tbl_PettyCashEntry 
SET PettyCashType = UPPER(LEFT('{0}',1))+LOWER(SUBSTRING('{0}',2,LEN('{0}'))),
Modified_On = GETDATE(),
BalanceAmount='{3}', --Opening_balance='{4}',
DateOfOpening='{5}', Address='{6}', LogoPath='{7}', QrCodepath='{8}', BarcodePath='{9}', PanCardNo='{10}', UpiId='{11}'
WHERE Id = {1} select 110 end else begin select 150 end",
ilist[0], ilist[3], Convert.ToInt32(HttpContext.Current.Session["Year"]), ilist[2], ilist[2], ilist[4], ilist[5], ilist[6], ilist[7], ilist[8], ilist[9], ilist[10]);

                str = operation.ExecuteScalar4Command(strresult);
            }
        }
        catch (Exception ed)
        {
            ed.Message.ToString();
        }
        return str;
    }

    [WebMethod]
    public static List<BusinessEntities> DisplayAccountInformation(string ID)
    {
        string strresult1 = "";
        string strresult = "";
        OperationClass operation = new OperationClass();
        DataTable dtadmission = new DataTable();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        string pp = "";
        try
        {
            if (ID == "0")
            {
                strresult = string.Format(@"select * from tbl_PettyCashEntry where Acadamic_Year={0}  ", Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                strresult1 = operation.ExecuteScalar4Command(string.Format(@"if not exists(select b.id as 'ID',b.PettyCashType as 'PettyCashType'  from tblpettycashtransaction a, tbl_PettyCashEntry b  where b.Acadamic_Year={0} and  b.ID='{1}'and a.PettyCashType=b.PettyCashType)
                                  begin select 90 end else begin select -2   end", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID));
                strresult = string.Format(@"if not exists(select b.id as 'ID',b.PettyCashType as 'PettyCashType'  from tblpettycashtransaction a, tbl_PettyCashEntry b  where  b.ID='{1}'and a.PettyCashType=b.PettyCashType)
                                  begin (select ID,PettyCashType,BalanceAmount,DateOfOpening,Address,LogoPath,QrCodepath,BarcodePath,PanCardNo,UpiId  from tbl_PettyCashEntry where Acadamic_Year={0} and id='{1}') end else begin select -2   end", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                if (strresult1 == "90")
                {
                    strresult = string.Format(@"if not exists(select b.id as 'ID',b.PettyCashType as 'PettyCashType'  from tblpettycashtransaction a, tbl_PettyCashEntry b  where b.ID='{1}'and a.PettyCashType=b.PettyCashType)
                                  begin (select ID,PettyCashType,BalanceAmount,DateOfOpening,Address,LogoPath,QrCodepath,BarcodePath,PanCardNo,UpiId  from tbl_PettyCashEntry where Acadamic_Year={0} and  id='{1}') select 0 end else begin select -2   end", Convert.ToInt32(HttpContext.Current.Session["Year"]), ID);
                }
            }
            dtadmission = operation.GetTable4Command(strresult);

            if (dtadmission.Rows.Count > 0 || strresult1 != "")
            {
                if (ID == "0")
                {
                    foreach (DataRow row in dtadmission.Rows)
                    {
                        BusinessEntities bussiness = new BusinessEntities();
                        bussiness.ID = Convert.ToInt32(row["ID"]);
                        bussiness.Name = Convert.ToString(row["pettyCashType"]);
                        bussiness.FatherName = Convert.ToString(row["BalanceAmount"]);
                        bussiness.BirthDate = Convert.ToString(row["DateOfOpening"]);

                        bussiness.Address = Convert.ToString(row["Address"]);
                        bussiness.Imagepath = Convert.ToString(row["LogoPath"]);
                        bussiness.ImagepathF = Convert.ToString(row["QrCodepath"]);
                        bussiness.ImagepathM = Convert.ToString(row["BarcodePath"]);
                        bussiness.AadharNo = Convert.ToString(row["PanCardNo"]);
                        bussiness.Uid = Convert.ToString(row["UpiId"]);

                        ilist.Add(bussiness);
                    }
                }
                else
                {
                    if (ID != "0" && strresult1 == "90")//(dtadmission.Rows[0][""]!="-2"){
                    {
                        if (dtadmission.Rows.Count > 0)
                        {
                            foreach (DataRow row in dtadmission.Rows)
                            {
                                BusinessEntities bussiness = new BusinessEntities();

                                bussiness.ID = Convert.ToInt32(row["ID"]);
                                bussiness.Name = Convert.ToString(row["pettyCashType"]);
                                bussiness.FatherName = Convert.ToString(row["BalanceAmount"]);
                                bussiness.BirthDate = Convert.ToString(row["DateOfOpening"]);

                                bussiness.Address = Convert.ToString(row["Address"]);
                                bussiness.Imagepath = Convert.ToString(row["LogoPath"]);
                                bussiness.ImagepathF = Convert.ToString(row["QrCodepath"]);
                                bussiness.ImagepathM = Convert.ToString(row["BarcodePath"]);
                                bussiness.AadharNo = Convert.ToString(row["PanCardNo"]);
                                bussiness.Uid = Convert.ToString(row["UpiId"]);
                                ilist.Add(bussiness);
                            }
                        }
                    }
                    else
                    {
                        BusinessEntities bussiness = new BusinessEntities();

                        bussiness.ID = Convert.ToInt32(566);
                        ilist.Add(bussiness);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;

    }



    [WebMethod]
    public static List<BusinessEntities> Deletebatch(string Id)
    {
        string strresult = "0";
        string strresult2 = "";
        string strresult3 = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        DataTable dtadmission = new DataTable();
        try
        {
            strresult2 = operation.ExecuteScalar4Command(string.Format(@"if not exists(select b.id as 'ID',b.PettyCashType as 'PettyCashType'  from tblpettycashtransaction a, tbl_PettyCashEntry b  where b.Acadamic_Year={0} and  b.ID='{1}'and a.PettyCashType=b.PettyCashType)
                                  begin select 90 end else begin select -2   end", Convert.ToInt32(HttpContext.Current.Session["Year"]), Id));

            strresult = string.Format(@"if not exists(select b.id as 'ID',b.PettyCashType as 'PettyCashType'  from tblpettycashtransaction a, tbl_PettyCashEntry b  where   b.ID='{1}'and a.PettyCashType=b.PettyCashType)
                                  begin (select ID,PettyCashType from tbl_PettyCashEntry where Acadamic_Year={0} and id='{1}') select 0 end else begin select -2   end", Convert.ToInt32(HttpContext.Current.Session["Year"]), Id);
            if (strresult2 == "90")
            {
                strresult3 = operation.ExecuteScalar4Command(string.Format(@"delete from tbl_PettyCashEntry where  Acadamic_Year={0} and id={1}   ", Convert.ToInt32(HttpContext.Current.Session["Year"]), Id));

            }
            else
            {
                BusinessEntities bussiness = new BusinessEntities();

                bussiness.ID = Convert.ToInt32(66);
                ilist.Add(bussiness);
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }



}

