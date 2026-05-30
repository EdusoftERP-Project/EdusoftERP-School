<%@ Page Language="C#" MasterPageFile="~/MasterF/SMS.master" AutoEventWireup="true" CodeFile="Send_SMS.aspx.cs" Inherits="SMS_Send_by_Group"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>

    <script src="../../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <link href="../../App_Themes/Theme1/jquery.alerts.css" rel="stylesheet" type="text/css" />
   <script>
     $('#<%= txtmessage.ClientID %>').bind("keyup", function() {
                var a;
                //alert("aaa" + $('#<%= txtmessage.ClientID %>')[0].value.length);
                $("#spncnt")[0].innerHTML = $('#<%= txtmessage.ClientID %>')[0].value.length;
            });
        });
   </script>
    <div align="center">
<div class="well">
        
    
 <table style="width: 83%" class="table table-striped table-bordered bootstrap-datatable datatable responsive dataTable">
       <%-- <tr>
            <td colspan="2" align="center">
                 &nbsp;</td>
        </tr>--%>
        <tr>
            <td style="width: 400px" align="center">
                <b><span style="font-family:Book Antiqua;">&nbsp;Contact Number </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </b></td>
            <td style="width: 484px">
                <asp:TextBox ID="txtContactNo" runat="server" Width="431px" Height="120px" 
                    TextMode="MultiLine" class="form-control" 
                    style="float:left;" 
                     ></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ErrorMessage="RequiredFieldValidator" Style="Float:left;" 
                    ControlToValidate="txtContactNo" Font-Bold="True" Font-Size="Large">*</asp:RequiredFieldValidator>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td style="width: 400px; font-family:Book Antiqua;" align="center">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b> Message</b>&nbsp;&nbsp;
            </td>
            <td style="width: 484px">
                <asp:TextBox ID="txtmessage" MaxLength="160" runat="server" Height="124px" Width="431px" 
                    TextMode="MultiLine" class="form-control" 
                    style=" float:left;"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ControlToValidate="txtmessage" ErrorMessage="*" Font-Bold="True" 
                    Font-Size="Large" Style=" float:left;"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" 
                    ControlToValidate="txtmessage" ErrorMessage="*" Font-Bold="True" 
                    Font-Size="Large" style="float:left;" ValidationExpression="^\s*([^\s]\s*){0,160}$"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" 
                    class="btn btn-primary btn-lg" onclick="btnSubmit_Click"/>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnClear" runat="server" Text="Clear" 
                     class="btn btn-primary btn-danger" onclick="btnClear_Click"/>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <input class="btn-btn-primary btn-lg" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label ID="Label1" runat="server" Text=""></asp:Label></td>
        </tr>
    </table>
    </div>
    
    </div>

</asp:Content>

