<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AboutUs.aspx.cs" Inherits="Home_loginpage_AboutUs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     
    <script src="/Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="/Javascript/jquery-1.7.1.min.js"></script>
    <script src="/Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="/Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="/Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="/Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="/App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="/App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>

 <style type="text/css">     pre {
            --wp-admin-theme-color: #007cba;
            --wp-admin-theme-color-darker-10: #006ba1;
            --wp-admin-theme-color-darker-20: #005a87;
            font-size: 16px;
            line-height: 26px;
            -webkit-font-smoothing: antialiased;
            font-family: 'Raleway', sans-serif;
            color: #101010;
            font-weight: 500;
            background: 0 0;
            border: 0;
            margin: 10px;
            padding: 0;
            vertical-align: baseline;
            outline: 0;
             white-space: pre-wrap;
          
        }
textarea.test
{  
width: 100%;
height: 100%;
border-color: Transparent;   
 
    border-style: none; 
    
    overflow: auto;        
}


</style>
      <script language="javascript" type="text/javascript">
          $(document).ready(function () { fnGetExistingDetails() });
          function fnGetExistingDetails() {
              $.ajax({
                  type: "POST",
                  url: "AboutUs.aspx/GetExistingBoardDetails",
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      debugger;
                      if (msg.d.length > 0) {
                          AssignvalueTextBoxes(msg.d[0]);
                      } else if (msg.d == 0 || msg.d == "0" || msg.d <= 0) {
                          jAlert('Record not found.', 'Information Message', function (r) { $('#txtaddress').focus(); });
                      }
                      //                    else {
                      //                        jAlert('Record not found.', 'Information Message', function (r) { $('#txtaddress').focus(); });
                      //                    }
                  },
                  error: function () {
                      jAlert('Loading Error.', 'Error Message', function (r) { $('#txtaddress').focus(); });
                  }
              });
          }

          function AssignvalueTextBoxes(item) {
              debugger;
              $('#txtarea')[0].innerHTML = item.Code;
              //if (item.Imagepath != null && item.Imagepath != "null" && item.Imagepath != "NULL" && item.Imagepath != "")
              //$('#img1')[0].src = item.Imagepath;
              //$('#HiddenPhoto')[0].value = item.Imagepath;
          }
      </script>
</head>
<body>
    <form id="form1" runat="server">
       <%-- <div>
            <asp:GridView ID="GridView1" runat="server"></asp:GridView>
        </div>--%>
        <div id="divabout">
            <pre  class="test" id="txtarea"></pre></div>
    </form>
</body>
</html>
