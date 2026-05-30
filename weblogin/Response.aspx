<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Response.aspx.cs" Inherits="Response" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
        <link href="../Javascript/bootstrap.min.css" rel="stylesheet" type="text/css" />

</head>
<body>
    <form id="form1" runat="server">
    <div align="center"   style="margin-top:200px">

      <table style="width:70%">
          
            <tr>
               <td colspan="2">
                   <div>
                 <img src="../BackToSchool/LOGO.jpg" alt="Demo logo" style="float: left; width: 100px; height: 100px;" />
                 </div>
                   <div> <asp:Label ID="Label1" runat="server" Text="Label">Thank you for registering! Your entry pass is mailed to you on your registered email ID.
We can’t wait to meet you on the 13th! See you there!</asp:Label></div>
                  
                   <br />

               </td>
              
                </tr>

          
        <%--    <tr>
               <td>
                   <asp:Label ID="lblbankTxnId" Text="BankTxnId" runat ="server" style="font-size:17px;"></asp:Label>

               </td>
               <td>
                 <asp:TextBox ID="txtbankTxnId" runat="server" class="form-control"  ReadOnly="true" style="font-size:17px;"></asp:TextBox>
               </td>
                </tr>
                  
           <tr>
               <td>
                   <asp:Label ID="lblatomTxnId" Text="AtomTxnId" runat ="server" style="font-size:17px;"></asp:Label>

               </td>
               <td>
                 <asp:TextBox ID="txtatomTxnId" runat="server" class="form-control"  ReadOnly="true" style="font-size:17px;"></asp:TextBox>
               </td>
                </tr>
            <tr>
               <td>
                   <asp:Label ID="lblamount"  Text="Amount" runat ="server" style="font-size:17px;"></asp:Label>

               </td>
               <td>
                 <asp:TextBox ID="txtamount"   runat="server" class="form-control"  ReadOnly="true" style="font-size:17px;"></asp:TextBox>
               </td>
                </tr>
           <tr>
               <td>
                   <asp:Label ID="lblstatusCode" Text="Status" runat ="server" style="font-size:17px;"></asp:Label>

               </td>
               <td>
                 <asp:TextBox ID="txtstatusCode"  ReadOnly="true" runat="server" class="form-control" style="font-size:17px;"></asp:TextBox>
               </td>
                </tr>
           <tr>
               <td>
                   <asp:Label ID="lblmessage" Text="Message" runat ="server" style="font-size:17px;"></asp:Label>

               </td>
               <td>
                 <asp:TextBox ID="txtmessage"  ReadOnly="true" runat="server" class="form-control" style="font-size:17px;"></asp:TextBox>
               </td>
                </tr>
          <tr>
               <td>
                   <asp:Label ID="lbltxnCompleteDate" Text="TxnDate" runat ="server" style="font-size:17px;"></asp:Label>

               </td>
               <td>
                 <asp:TextBox ID="txtdate" ReadOnly="true" runat="server" class="form-control" style="font-size:17px;"></asp:TextBox>
               </td>
                </tr>--%>
       <%--     <tr>
                <td colspan="2"> <asp:HyperLink ID="HyperLink1" runat="server" style="font-size:17px;color:darkviolet"
                    NavigateUrl="~/ProcessComplete.aspx">Click here to download form.</asp:HyperLink></td>
               </tr>--%>
           
   <%-- <asp:Button ID="btmpay" Text="Pay" runat="server" OnClientClick="openPay(); return false"  />--%>
      
       <%-- <asp:Label ID="lbldata" runat="server"></asp:Label>
                <asp:Label ID="Label2" runat="server"></asp:Label>--%>
           </table>
    </div>
    </form>
</body>
</html>
