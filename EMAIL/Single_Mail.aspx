<%@ Page Language="C#" MasterPageFile="~/MasterF/MAIL.master" AutoEventWireup="true" CodeFile="Single_Mail.aspx.cs" Inherits="SMS_Single_SMS"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
<link href="../App_Themes/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    
<script type="text/javascript" language="javascript">
    function btnClear_Click() {
        $('#<%= txtmessage.ClientID %>')[0].value = "";
        $('#<%= txtSubject.ClientID %>')[0].value = "";
        $('#<%= txtemail.ClientID %>')[0].value = "";       
    
    }
    
        
    </script>
<div align="center">
<div class="well">
        
    
 <table style="width: 82%" class="table table-striped table-bordered bootstrap-datatable datatable responsive dataTable">
        <tr>
            <td style="width: 400px" align="center">
                <b><span style="    font-size: 18px; font-family: Book Antiqua;">&nbsp;&nbsp; </span>&nbsp;&nbsp;&nbsp;Email&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </b></td>
            <td align="center" style="width: 513px">
                <asp:TextBox ID="txtemail" runat="server" Width="315px" Height="37px" 
                    class="form-control" Style=" float:left;"></asp:TextBox>
                &nbsp;
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" 
                    ControlToValidate="txtemail" ErrorMessage="*" Font-Bold="True" 
                    Font-Size="Large" 
                    ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$" 
                    Style=" float:left; "></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ControlToValidate="txtemail" ErrorMessage="*" Font-Bold="True" 
                    Font-Size="Large"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td style="width: 400px; font-family:Book Antiqua; " align="center">
                &nbsp;&nbsp;&nbsp; &nbsp;Subject
            </td>
            <td>
                <asp:TextBox ID="txtSubject" runat="server" Width="315px" Height="37px" 
                    class="form-control" Style=" float:left;"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                    ControlToValidate="txtSubject" ErrorMessage="*" Font-Bold="True" 
                    Font-Size="Large"></asp:RequiredFieldValidator>
                                    </td>
        </tr>
        <tr>
            <td style="width: 400px" align="center">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Body&nbsp;&nbsp;
            </td>
            <td>
                <asp:TextBox ID="txtmessage" runat="server" Height="98px" Width="374px" 
                    TextMode="MultiLine" class="form-control" style="float:left;" MaxLength="160"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ControlToValidate="txtmessage" ErrorMessage="*" Font-Bold="True" 
                    Font-Size="Large" Style=" float:left;"></asp:RequiredFieldValidator>
                
            </td>
        </tr>
        <tr>
            <td colspan="4" align="center" style="text-align:center;">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" Height="36px" 
                    class="btn btn-primary btn-lg" onclick="btnSubmit_Click"/>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input class= "btn btn-primary btn-danger" value="Clear" type="button" onclick="btnClear_Click();" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input class="btn-btn-primary btn-lg" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <asp:Label ID="Label1" runat="server" Text=""></asp:Label></td>
        </tr>
    </table>
    </div>
    
    </div>
</asp:Content>

