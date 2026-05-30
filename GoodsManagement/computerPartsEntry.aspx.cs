//using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class GoodsManagement_computerPartsEntry : System.Web.UI.Page
{
  SqlConnection con;
  string query;
  SqlDataAdapter sda = new SqlDataAdapter();
  SqlCommand cmd = new SqlCommand();
  DataTable DTAru = new DataTable();
  DataSet ds = new DataSet();
  OperationClass AruOC = new OperationClass();

  protected void Page_Load(object sender, EventArgs e)
  {
    if (!this.IsPostBack)
    {

      Location();
      Category();
      TextWarrantyDate.Text = "dd/MM/yyyy";
      if (Request.QueryString["AruID"] != null)
      {
        // Your existing code
      }

      TextWarrantyDate.Text = "dd/MM/yyyy";
      if (Request.QueryString["AruID"] != null)
      {
        int trnid = int.Parse(Request.QueryString["AruID"].ToString());

        if (trnid > 0)
        {
          actid.Value = trnid.ToString();
          LoadData();
          


        }
      }
    }
  }


    void Location()
  {
    string[] AruName = { };
    object[] AruVal = { };
    ds = AruOC.GetDataSet("Getpartsmanagement", AruName, AruVal);
    ddlParts.DataTextField = ds.Tables[0].Columns["name"].ToString();
    ddlParts.DataValueField = ds.Tables[0].Columns["id"].ToString();
    ddlParts.DataSource = ds.Tables[0];
    ddlParts.DataBind();
    ddlParts.Items.Insert(0, (new ListItem("--Select--", "0")));


  }
  void Category()
  {
    string[] AruName = { };
    object[] AruVal = { };
    ds = AruOC.GetDataSet("GetShopnamedata", AruName, AruVal);
    ddlShopname.DataTextField = ds.Tables[0].Columns["name"].ToString();
    ddlShopname.DataValueField = ds.Tables[0].Columns["id"].ToString();
    
    ddlShopname.DataSource = ds.Tables[0];
    ddlShopname.DataBind();
    ddlShopname.Items.Insert(0, (new ListItem("--Select--", "0")));
        TextBillNO.DataTextField = ds.Tables[0].Columns["BillNO"].ToString();
        TextBillNO.DataValueField = ds.Tables[0].Columns["id"].ToString();
 
        TextBillNO.DataSource = ds.Tables[0];
        TextBillNO.DataBind(); TextBillNO.Items.Insert(0, (new ListItem("--Select--", "0")));
    }

  //public void prdate(string billno)
  //{
  //    OperationClass AruOC = new OperationClass();
  //    string[] AruName = { "@billno" };
  //    object[] AruVal = { billno };
  //    DataSet ds = AruOC.GetDataSet("showprdate", AruName, AruVal);

  //    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
  //    {
  //        DataRow row = ds.Tables[0].Rows[0];
  //        TextPurchaseDate.Text = row["startdate"].ToString();
  //        TextBillNO.DataTextField = "BillNO";
  //        TextBillNO.DataValueField = "id";
  //        TextBillNO.DataSource = ds.Tables[0];
  //        TextBillNO.DataBind();
  //    }
  //    else
  //    {
  //        TextPurchaseDate.Text = string.Empty;
  //    }
  //}
  public class ResponseData
  {
    public string BillNumber { get; set; }
    public string PurchaseDate { get; set; }
  }
  [WebMethod]
  public static ResponseData prdate(string billno)
  {
    OperationClass AruOC = new OperationClass();
    string[] parameterNames = { "@billno" };
    object[] parameterValues = { billno };

    try
    {
      DataSet ds = AruOC.GetDataSet("showprdate", parameterNames, parameterValues);

      if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
      {
        DataRow row = ds.Tables[0].Rows[0];
        return new ResponseData
        {
          BillNumber = billno,
          PurchaseDate = row["startdate"].ToString()
        };
      }
      else
      {
        return new ResponseData
        {
          BillNumber = billno,
          PurchaseDate = "No data found"
        };
      }
    }
    catch (Exception ex)
    {
      return new ResponseData
      {
        BillNumber = billno,
        PurchaseDate = "Error: " + ex.Message
      };
    }
  }

  //[WebMethod]
  //public static string FetchPrdate(string billno)
  //{
  //  OperationClass AruOC = new OperationClass();
  //  if (string.IsNullOrEmpty(billno))
  //  {
  //    return "No bill number provided.";
  //  }

  //  string result = string.Empty;
  //  string[] AruName = { "@billno" };
  //  object[] AruVal = { billno };
  //  DataSet ds = AruOC.GetDataSet("showprdate", AruName, AruVal);

  //  if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
  //  {
  //    DataRow row = ds.Tables[0].Rows[0];
  //    result = row["startdate"].ToString();

  //  }
  //  else
  //  {
  //    result = "No data found.";
  //  }

  //  return result;
  //}








  public void LoadData()
  {
    if (actid.Value != null)
    {
      string[] AruName = { "@ID" };
      object[] AruVal = { actid.Value };
      DTAru = AruOC.GetTable("Editcomputerpartsdata", AruName, AruVal);
      if (DTAru.Rows.Count > 0)
      {
        ddlParts.SelectedValue = DTAru.Rows[0]["Parts_ID"].ToString();
        ddlShopname.SelectedValue = DTAru.Rows[0]["ShopId"].ToString();
        Textmodelname.Text = DTAru.Rows[0]["Model_Name"].ToString();
        TextQuantity.Text = DTAru.Rows[0]["Quantity"].ToString();
        TextWarrantypriods.Text = DTAru.Rows[0]["Warranty_Priods"].ToString();
        TextPurchaseDate.Text = DTAru.Rows[0]["Purchase_Date"].ToString();
        TextWarrantyDate.Text = DTAru.Rows[0]["Last_Warranty_Date"].ToString();
        shopurchasedate(this, EventArgs.Empty);
        TextBillNO.Items[TextBillNO.SelectedIndex].Text = DTAru.Rows[0]["BillNO"].ToString();
        Textrate.Text = DTAru.Rows[0]["Rate"].ToString();
        Texttotal.Text = DTAru.Rows[0]["Total_Amount"].ToString();
       // Textpartsname.Text = DTAru.Rows[0]["Parts"].ToString();
      }
    }
  }


  [WebMethod]
  public static List<string> GetSerialValue(string id)
  {
    List<string> list = new List<string>();
    OperationClass operation = new OperationClass();
    try
    {
      DataTable dt = new DataTable();

      if (id != null)
      {
        string[] srName = { "@ID" };
        object[] srVal = { id };
        dt = operation.GetTable("sp_Editcpserial", srName, srVal);

        foreach (DataRow rows in dt.Rows)
        {
          list.Add(Convert.ToString(rows["sriNo"]));

        }
      }
    }
    catch (Exception)
    {
    }
    return list;
  }


  [WebMethod]
  public static List<string> delete(int id,string hiddvalue, string name)
  {
    string result = null;
    List<string> list = new List<string>();
    OperationClass operation = new OperationClass();
    string[] value = hiddvalue.Split(',');

    try
    {
     
       result = operation.ExecuteScalar4Command(string.Format(@"delete from tblGoodsserial where sr_id= '" + value[id - 1] + "'"));
       result = operation.ExecuteScalar4Command(string.Format(@"update tblcomputerparts set Quantity="+Convert.ToString(Convert.ToInt32(value.Length)-1)+"  where Parts_ID="+ name + ""));
      result = "0";
      list.Add(result);
    }
    catch (Exception)
    {
      list.Add(result);
    }
    return list;
  }

  private void AlertWithConfirmation()
  {
    Response.Write(
        "<script type=\"text/javascript\">" +
            "if (window.confirm('Import is currently in progress. Do you want to continue with importation? If yes choose OK, If no choose CANCEL')) {" +
                "window.alert('Imports have been cancelled!');" +
            "} else {" +
                "window.alert('Imports are still in progress');" +
            "}" +
        "</script>");
    string myScript2 = "\n<script type=\"text/javascript\" language=\"Javascript\" src=\"js/index.js\">\n";
    myScript2 += "\n\n </script>";
    Page.ClientScript.RegisterStartupScript(this.GetType(), "updateTextBoxes", myScript2, false);
  }

  //void showbillno()
  //{
  //  string[] AruName = { };
  //  object[] AruVal = { };
  //  ds = AruOC.GetDataSet("showBillNo", AruName, AruVal);
  //  TextBillNO.SelectedValue = ds.Tables[0].Columns["BillNO"].ToString();
  //  TextBillNO.SelectedValue = ds.Tables[0].Columns["id"].ToString();
  //  ddlParts.DataSource = ds.Tables[0];
  //  ddlParts.DataBind();
  //  TextWarrantyDate.ReadOnly = false;

  //}
 

  public void shopurchasedate(object sender, EventArgs e)
  {
    try
    {
      string[] AruName = { };
      object[] AruVal = { };
      DataSet ds = AruOC.GetDataSet("showBillNo", AruName, AruVal);

      if (ds.Tables[0].Rows.Count > 0)
      {
        TextPurchaseDate.Text = ds.Tables[0].Rows[0]["startdate"].ToString();
        TextBillNO.Items.Clear();
        foreach (DataRow item in ds.Tables[0].Rows)
                {
                  if (Convert.ToString(ddlShopname.SelectedItem) == item["name"].ToString())
                  {
                    
                    TextBillNO.Items.Insert(0, (new ListItem(item["BillNO"].ToString(), item["id"].ToString())));
                  }
                }
        TextBillNO.Items.Insert(0, (new ListItem("--Select--", "0")));

      }
      else
      {
        TextPurchaseDate.Text = "No data found";
      }
    }
    catch (Exception ex)
    {
      TextPurchaseDate.Text = "Error retrieving data";
    }
  }




  protected void submit_Click(object sender, EventArgs e)
  {

    if (!string.IsNullOrEmpty(actid.Value))
    {
      Update();
    }
    else
    {
      addnew();
    }


  }

  void Update()
  {
    try
    {
      DateTime date = new DateTime();
      if (TextPurchaseDate.Text != "null" && TextPurchaseDate.Text != "" && TextPurchaseDate.Text != "dd/MM/yyyy" && TextPurchaseDate.Text != null)
      {
        date = DateTime.ParseExact(TextPurchaseDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        TextPurchaseDate.Text = date.ToString("yyyy/dd/MM");
      }
      else
      {
        TextPurchaseDate.Text = null;
      }
      if (TextWarrantyDate.Text != "null" && TextWarrantyDate.Text != "" && TextWarrantyDate.Text != "dd/MM/yyyy" && TextWarrantyDate.Text != null)
      {
        date = DateTime.ParseExact(TextWarrantyDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        TextWarrantyDate.Text = date.ToString("yyyy/dd/MM");
      }
      else
      {
        TextWarrantyDate.Text = null;
      }



      string[] parts = TextQuantity.Text.Split(',');
            string[] parts1 = HiddenField1.Value.Split(',');
      string[] AruName = { "@Parts_name", "@ShopId ", "@Shop_Name ", "@Model_Name", "@Warranty_Periods", "@Quantity", "@Purchase_Date ", "@Last_waranty_Day", "@BillNo", "@Rate", "@Total_Amount ", "@created_by"/*"@Parts"*/ };
      object[] AruVal = { ddlParts.Items[ddlParts.SelectedIndex].Text,ddlShopname.Items[ddlShopname.SelectedIndex].Value, ddlShopname.Items[ddlShopname.SelectedIndex].Text,Textmodelname.Text,TextWarrantypriods.Text,Convert.ToInt32(parts[0]),TextPurchaseDate.Text.ToString(),TextWarrantyDate.Text,TextBillNO.Items[TextBillNO.SelectedIndex].Text,Convert.ToDecimal(Textrate.Text),  Convert.ToDecimal(Textrate.Text)*Convert.ToDecimal(parts[0]) , Convert.ToInt32(HttpContext.Current.Session["UserID"]),/* Textpartsname.Text*/};
      string Snky = AruOC.Arvind_SpReturnValue("sp_computerpartsinsertupdate", AruName, AruVal);
      if (Snky != "-1")
      {
        serialadd(Convert.ToInt32(actid.Value), parts, parts1);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details Updated'); window.location='" + Request.ApplicationPath + "GoodsManagement/computerPartsGrid.aspx';", true);
            }
            else
            {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Details not Updated'); window.location='" + Request.ApplicationPath + "GoodsManagement/computerPartsGrid.aspx';", true);
      }
      }
    catch (Exception Aru)
    {
      
      Console.WriteLine(Aru.Message);
    }
  }



  void addnew()
  {
    string purchaseDateStr = TextPurchaseDate.Text; 
    string warrantyDateStr = TextWarrantyDate.Text; 
    DateTime purchaseDate = DateTime.ParseExact(purchaseDateStr, "dd/MM/yyyy", null);
    DateTime warrantyDate = DateTime.ParseExact(warrantyDateStr, "dd/MM/yyyy", null);


    int months = (warrantyDate.Year - purchaseDate.Year) * 12 + warrantyDate.Month - purchaseDate.Month;
    TextWarrantypriods.Text = Convert.ToString( months);
    try
    {
      DateTime date = new DateTime();
      if (TextPurchaseDate.Text != "null" && TextPurchaseDate.Text != "" && TextPurchaseDate.Text != "dd/MM/yyyy" && TextPurchaseDate.Text != null)
      {
        date = DateTime.ParseExact(TextPurchaseDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        TextPurchaseDate.Text = date.ToString("yyyy/dd/MM");
      }
      else
      {
        TextPurchaseDate.Text = null;
      }
      if (TextWarrantyDate.Text != "null" && TextWarrantyDate.Text != "" && TextWarrantyDate.Text != "dd/MM/yyyy" && TextWarrantyDate.Text != null)
      {
        date = DateTime.ParseExact(TextWarrantyDate.Text, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
        TextWarrantyDate.Text = date.ToString("yyyy/dd/MM");
      }
      else
      {
        TextWarrantyDate.Text = null;
      }
      string Snky = "";


      string[] parts = TextQuantity.Text.Split(',');
      Int32 total= Convert.ToInt32(Textrate.Text) * Convert.ToInt32(parts[0]);
      Texttotal.Text = Convert.ToString(total);
      int sriNO = Convert.ToInt32(parts[0]);
      Snky = "";

      string[] AruName = { "@Parts_name", "@ShopId ", "@Shop_Name ", "@Model_Name", "@Warranty_Periods", "@Quantity", "@Purchase_Date ", "@Last_waranty_Day", "@BillNo", "@Rate", "@Total_Amount ", "@created_by" /*"@Parts"*/ };
      object[] AruVal = { ddlParts.Items[ddlParts.SelectedIndex].Text, ddlShopname.Items[ddlShopname.SelectedIndex].Value, ddlShopname.Items[ddlShopname.SelectedIndex].Text, Textmodelname.Text, TextWarrantypriods.Text, sriNO, TextPurchaseDate.Text, TextWarrantyDate.Text, TextBillNO.Items[TextBillNO.SelectedIndex].Text, Textrate.Text, Texttotal.Text, Convert.ToInt32(HttpContext.Current.Session["UserID"]), /*Textpartsname.Text*/ };

      Snky = AruOC.Arvind_SpReturnValue("sp_computerpartsinsertupdate", AruName, AruVal);

      if (Snky != "-1")
      {
        serialadd(Convert.ToInt32(Snky), parts);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('New Asset Added successfully'); window.location='" + Request.ApplicationPath + "GoodsManagement/computerPartsGrid.aspx';", true);
      }
      else
      {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('something went wrong please try again');", true);
      }

    }
    catch (Exception Aru)
    {
      Console.WriteLine(Aru.Message);
    }
  }

    private void serialadd(int Snky,string[] parts)
    {
        try
        {
          string outsk = "";
          int srno= Convert.ToInt32(parts[0]);
          for (int i = 1; i <= srno; i++)
          {
            string[] names = {"@cpid", "@srno" };
            object[] values = {Snky, Convert.ToString(parts[i]) };

            outsk = AruOC.Arvind_SpReturnValue("sp_computerserialno", names, values);
          }

        }
    catch (Exception e)
        {
          Console.WriteLine(e.Message);
        }
    }

  private void serialadd(int Snky, string[] parts, string[] parts1)
  {
    try
    {
      string outsk = "";
      int srno = Convert.ToInt32(parts[0]);
      for (int i = 1; i <= srno; i++)
      {
        string[] names = { "@cpid", "@srno", "@sr_id" };
        object[] values = { Snky, Convert.ToString(parts[i]),parts1.Length>=i? Convert.ToString(parts1[i - 1]) : "0" };

        outsk = AruOC.Arvind_SpReturnValue("sp_computerserialno2", names, values);
      }

    }
    catch (Exception e)
    {
      Console.WriteLine(e.Message);
    }
  }
  public string convertQuotes(string str)
  {
        return str.Replace("'", "''");
  }

   
}

