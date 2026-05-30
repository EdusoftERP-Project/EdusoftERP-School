<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="CreateDatabaseBackup.aspx.cs" Inherits="Document_CreateDatabaseBackup" 
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function() 
        {
//             onclickMenu(49);       
        });
    </script>
     <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Administrator >> Create Database Backup </span>
    <table width="100%">
        <tr>
            <td align="center" style="color:Blue; font-size:medium">
              <div class="header" style="color:FloralWhite;">
                <asp:Label ID="Label2" runat="server" Text="Click on this image to create database backup file."
                    Style="color:White"></asp:Label>
               </div>     
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:ImageButton ID="ImageButton1" runat="server" Height="138px" ImageUrl="~/Images/MyDBBackup.jpg"
                    OnClick="ImageButton1_Click" Width="215px" ImageAlign="Middle" />
            </td>
        </tr>
        <tr>
            <td align="center" style="color: Blue; font-size:large">
                <asp:Label ID="Label1" runat="server" Text="" Style="color:Blue"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
