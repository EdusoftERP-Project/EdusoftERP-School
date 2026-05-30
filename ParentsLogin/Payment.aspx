<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Payment.aspx.cs" Inherits="ParentsLogin_Payment" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
  </head>
    <style type="text/css">
         #backgroundImage {
            background-image: url('../Images/money1.jpg');
            background-repeat: no-repeat;
            background-size: 100%;
            opacity: 0.8;
            filter:alpha(opacity=40);
            height:100%;
            width:100%;
            z-index:0.1;
        }
        
         .main{
            height:100%;
            width:100%;
            margin:auto;
        

        }
        .style4
        {
            font-size: 49px;
            text-align: center;
            font-weight: normal;
        }
        .style7
        {
            width: 469px;
        }
        .style8
        {
            width: 132px;
        }
        .style10
        {
            width: 354px;
        }
        .style11
        {
            width: 115px;
        }
        .style12
        {
            width: 107px;
        }
    </style>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
     <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
<link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
          <script type="text/javascript" language="javascript">
              $(document).ready(function () {
                  debugger;
                  var studcode = '<%= Session["StudentCode"]%>';

                  var AcadmicCode = '<%= Session["Year"]%>';
                  var ReceiptNo = '<%= Session["Receipt_No"]%>';
                  getexistingnews(studcode, AcadmicCode, ReceiptNo);
              });
              function getexistingnews(studcode, AcadmicCode, ReceiptNo) {
                  debugger;

                  $.ajax({
                      type: "POST",
                      url: "Payment.aspx/getdetails",
                      data: "{Studentcode:'" + studcode + "',year:'" + AcadmicCode + "',receipt:'" + ReceiptNo + "'}",
                      contentType: "application/json; charset=utf-8",
                      dataType: "json",
                      success: function (msg) {
                          if (msg !== "") {
                              if (msg.d != "" && msg.d != null) {
                                  $('#stdcode')[0].value = msg.d[0].ID;
                                  $('#name')[0].value = msg.d[0].ID;
                                  $('#amount')[0].value = msg.d[0].ID;
                                  $('#order_id')[0].value = msg.d[0].ID;
                                  $('#address_line_1')[0].value = msg.d[0].ID;
                                  $('#address_line_2')[0].value = msg.d[0].ID;
                                  $('#city')[0].value = msg.d[0].ID;
                                  $('#description')[0].value = msg.d[0].ID;
                                  $('#email')[0].value = msg.d[0].ID;
                                  $('#phone')[0].value = msg.d[0].ID;

                                  $('#zip_code')[0].value = msg.d[0].ID;

                                  
                            

                              }
                          }
                          else {
                              jAlert('Record not found', 'Information Message');
                          }
                      },
                      error: function (msg) {
                          jAlert('Error Describe', 'Error Message');
                      }
                  });
              }
        </script>    

  
<body>
  <input type="hidden" id="studentcode" enableviewstate="true" />
    <input type="hidden" id="studentname" enableviewstate="true" />
    <input type="hidden" id="amountname" enableviewstate="true" />
    <input type="hidden" id="receipt" enableviewstate="true" />
    <input type="hidden" id="address1" enableviewstate="true" />
    <input type="hidden" id="address2" enableviewstate="true" />
    <input type="hidden" id="citys" enableviewstate="true" />
    <input type="hidden" id="discriptionn" enableviewstate="true" />
    <input type="hidden" id="emails" enableviewstate="true" />
    <input type="hidden" id="staste" enableviewstate="true" />
    <input type="hidden" id="batchcode" enableviewstate="true" />
    <input type="hidden" id="standard" enableviewstate="true" />
    <input type="hidden" id="divsion" enableviewstate="true" />
 <div id="backgroundImage">
 <div class="main"> 
 <form id="form1" runat="server" method="post">
    <h1 class="style4" style="color: bisque;"><strong>IRIS INTERNATIONAL SCHOOL &amp; JR.COLLEGE</strong></h1>
    <div id ="frmError" runat="server" style="font-size: 20px;">
        <table style="width: 100%; margin-top: -41px;" border="0">
            <tr>
                <td class="style11" >
                    &nbsp;</td>
                <td class="style8" >
                    <asp:Label ID="stdcode1" runat="server" Text="Student Code" 
                        style="color: #FFFFFF"></asp:Label>
                </td>
                <td class="style10">
                    &nbsp;<asp:TextBox ID="stdcode" runat="server" Width="128px"></asp:TextBox>
                  </td>
                <td class="style12">
                      <asp:Label ID="name1" runat="server" Text="Name" style="color: #FFFFFF"></asp:Label>
                </td>
                 <td class="style7">
                     &nbsp; <asp:TextBox ID="name" runat="server"></asp:TextBox>
                  </td>
                
                 <td>
                     &nbsp;</td>
                
            </tr>
            <tr>
                <td class="style11">
                    &nbsp;</td>
                <td class="style8">
                    <asp:Label ID="amount1" runat="server" Text="Amount" style="color: #FFFFFF"></asp:Label>  <span style=" color: red;">*</span>
                </td>
                <td class="style10">
                   &nbsp;<asp:TextBox ID="amount" runat="server" style="width: 128px;"></asp:TextBox>
        <asp:RequiredFieldValidator runat="server" id="reqAmount" controltovalidate="amount" errormessage="Please enter amount!" />
                </td>
                <td class="style12">
                      <asp:Label ID="order_id1" runat="server" Text="Receipt No" style="color: #FFFFFF"></asp:Label>  <span style=" color: red;">*</span>
                </td>
                 <td class="style7">
                 &nbsp; <asp:TextBox ID="order_id" runat="server"></asp:TextBox>
        <asp:RequiredFieldValidator runat="server" id="reqOrderId" controltovalidate="order_id" errormessage="Please enter Order Id!" />
                </td>
                
                 <td>
                     &nbsp;</td>
                
            </tr>
            <tr>
                <td class="style11">
                       &nbsp;</td>
                <td class="style8">
                       <asp:Label ID="address_line_11" runat="server" Text="Address Line 1" style="color: #FFFFFF"></asp:Label>
                </td>
                <td class="style10">
                     &nbsp;<asp:TextBox ID="address_line_1" runat="server" Height="37px" 
                         Width="128px"></asp:TextBox>
                </td>
                <td class="style12">
                     &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style11">
                     &nbsp;</td>
                <td class="style8">
                     <asp:Label ID="address_line_21" runat="server" Text="Address Line 2" style="color: #FFFFFF"></asp:Label>
                </td>
                <td class="style10">
                   &nbsp;<asp:TextBox ID="address_line_2" runat="server" Height="35px" Width="128px"></asp:TextBox>
                </td>
                <td class="style12">
                     &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                <td class="style11">
                    &nbsp;</td>
                <td class="style8">
        <asp:Label ID="city1" runat="server" Text="City" style="color: #FFFFFF"></asp:Label></td>
&nbsp;
<td class="style10">&nbsp;<asp:TextBox ID="city" runat="server"></asp:TextBox></td>
               <td class="style12">
        <asp:Label ID="description1" runat="server" Text="Description" style="color: #FFFFFF"></asp:Label>  <span style=" color: red;">*</span></td>
                <td class="style7">
&nbsp; <asp:TextBox ID="description" runat="server"></asp:TextBox>
        <asp:RequiredFieldValidator runat="server" id="reqDescription" controltovalidate="description" errormessage="Please enter Description!" />
        </td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                <td class="style11">
                    &nbsp;</td>
                <td class="style8">
        <asp:Label ID="email1" runat="server" Text="Email" style="color: #FFFFFF;"></asp:Label>  <span style=" color: red;">*</span></td>
<td class="style10">&nbsp;<asp:TextBox ID="email" runat="server"></asp:TextBox>
    <asp:RequiredFieldValidator ID="reqEmail" runat="server" 
        controltovalidate="email" errormessage="Please enter Valid Email!" />
                  </td>
               <td class="style12">
        <asp:Label ID="state1" runat="server" Text="State" style="color: #FFFFFF"></asp:Label>
                  </td>
                <td class="style7">
                    &nbsp; <asp:TextBox ID="state" runat="server"></asp:TextBox>
                  </td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                  <td class="style11">
                      &nbsp;</td>
                  <td class="style8">
        <asp:Label ID="Section" runat="server" Text="Section" style="color: #FFFFFF"></asp:Label>
                  </td>
                <td class="style10">
                   &nbsp;<asp:TextBox ID="Section1" runat="server"></asp:TextBox>
                  </td>
               <td class="style12">
        <asp:Label ID="phone1" runat="server" Text="Phone" style="color: #FFFFFF"></asp:Label>  <span style=" color: red;">*</span>
                  </td>
                <td class="style7">
                   &nbsp; <asp:TextBox ID="phone" runat="server"></asp:TextBox>
        <asp:RequiredFieldValidator runat="server" id="reqPhone" controltovalidate="phone" errormessage="Please enter 10 digit Phone number!" />
                  </td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                <td class="style11">
                    &nbsp;</td>
          
               <td class="style12">
        <asp:Label ID="zip_code1" runat="server" Text="Zip Code *" style="color: #FFFFFF"></asp:Label>
                  </td>
                <td class="style7">
                  &nbsp;<asp:TextBox ID="zip_code" runat="server"></asp:TextBox>
        <asp:RequiredFieldValidator runat="server" id="reZipCode" controltovalidate="zip_code" errormessage="Please enter 6 digit Zip Code!" />

                  </td>
                          <td class="style8">
        <asp:Label ID="udf11" runat="server" Text="udf1" style="color: #FFFFFF"></asp:Label>
                  </td>
<td class="style10">
&nbsp; <asp:TextBox ID="udf1" runat="server"></asp:TextBox>
                  </td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                <td class="style11">
                    &nbsp;</td>
          <td class="style8">
        <asp:Label ID="udf51" runat="server" Text="udf5" style="color: #FFFFFF"></asp:Label>
                  </td>
<td class="style10">&nbsp;<asp:TextBox ID="udf5" runat="server"></asp:TextBox>
                  </td>
               <td class="style12">
        <asp:Label ID="udf21" runat="server" Text="udf2" style="color: #FFFFFF"></asp:Label>
                  </td>
                <td class="style7">
                   &nbsp; <asp:TextBox ID="udf2" runat="server"></asp:TextBox>
                  </td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                <td class="style11">
                    &nbsp;</td>
                <td class="style8">
        <asp:Label ID="udf31" runat="server" Text="udf3" style="color: #FFFFFF"></asp:Label>
                  </td>
<td class="style10">&nbsp;<asp:TextBox ID="udf3" runat="server"></asp:TextBox>
                  </td>
               <td class="style12">
        <asp:Label ID="udf41" runat="server" Text="udf4" style="color: #FFFFFF"></asp:Label>
                  </td>
                <td class="style7">
                   &nbsp; <asp:TextBox ID="udf4" runat="server"></asp:TextBox>
                  </td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                <td class="style11">
                    &nbsp;</td>
              
               <td class="style12">
                   &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                <td class="style11">
                    &nbsp;</td>
                <td class="style8">
                    &nbsp;</td>
<td class="style10">&nbsp;</td>
               <td class="style12">
                   &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
              <tr>
                <td class="style11">
                    &nbsp;</td>
                <td class="style8">
                    &nbsp;</td>
<td class="style10">&nbsp;</td>
               <td class="style12">
      
      <asp:Button ID="submit" Text="Submit" Width="142px"  runat="server" 
                       OnClick="Button_Click" Height="29px"  />
                  </td>
                <td class="style7">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
     
      <br/>
      </div>
      
    </form>
    </div>
        </div>

 </body>

</html>
