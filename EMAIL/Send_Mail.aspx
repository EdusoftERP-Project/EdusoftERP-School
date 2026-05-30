<%@ Page Language="C#" MasterPageFile="~/MasterF/MAIL.master" AutoEventWireup="true" CodeFile="Send_Mail.aspx.cs" Inherits="SMS_Send_by_Group" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Link your CSS and CKEditor -->
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script src="https://cdn.ckeditor.com/4.20.2/standard/ckeditor.js"></script>
    
    <script type="text/javascript">
       <%-- $(document).ready(function () {
            CKEDITOR.replace('<%= txtmessage.ClientID %>');
        });--%>
        $(document).ready(function () {
            CKEDITOR.replace('<%= txtmessage.ClientID %>', {
                filebrowserBrowseUrl: '/Images/Browser/',  // This points to the folder where your image browser is located
                filebrowserUploadUrl: '/Images/Upload/',   // This is an upload handler for image uploads
                removeDialogTabs: false,         // Optional: remove unnecessary tabs in the link dialog
            });
        });

        function btnClear_Click() {
            $('#<%= txtmessage.ClientID %>').val("");
            CKEDITOR.instances['<%= txtmessage.ClientID %>'].setData('');
        }
    </script>
    <style>       
        #cke_notifications_area_ContentPlaceHolder1_txtmessage {
    display: none;
}
    </style>
    <div align="center">
        <div class="well">
            <table style="width: 83%" class="table table-striped table-bordered bootstrap-datatable responsive dataTable">
                <tr>
                    <td align="center">
                        <b>Email:</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtemail" runat="server" Width="431px" TextMode="SingleLine" 
                                     class="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                            ControlToValidate="txtemail" ErrorMessage="Email is required." Font-Bold="True" 
                            Font-Size="Large" ForeColor="Red">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <b>Subject:</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtSubject" runat="server" Width="403px" class="form-control"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                            ControlToValidate="txtSubject" ErrorMessage="Subject is required." 
                            Font-Bold="True" Font-Size="Large" ForeColor="Red">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <b>Body:</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtmessage" runat="server" TextMode="MultiLine" 
                                     Rows="10" Columns="80" class="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" 
                                    class="btn btn-primary btn-lg" OnClick="btnSubmit_Click" />
                        <input class="btn btn-secondary btn-lg" value="Clear" type="button" 
                               onclick="btnClear_Click();" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="Label1" runat="server" Text="" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
