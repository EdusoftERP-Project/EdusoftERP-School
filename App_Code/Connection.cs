using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

using System.Web;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;

using System.Text;

public class Connection
{
    SqlConnection SqlCon = null;
    public SqlConnection GetConnection()
    {
        try
        {
            string strcon = ConfigurationManager.ConnectionStrings["SqlCon"].ToString();
            SqlCon = new SqlConnection(strcon);
            if (SqlCon.State == ConnectionState.Closed)
                SqlCon.Open();
        }
        catch (Exception)
        {
            return null;
        }
        return SqlCon;
    }
}
