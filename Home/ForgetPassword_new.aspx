<%@ Page  Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="ForgetPassword_new.aspx.cs" Inherits="Groupanduser_ForgetPassword"
    EnableSessionState="True" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
    $(document).ready(function()
    {
        BindUserName();
        onclickMenu(60);    
    });
     function BindUserName()
     {
        ClearForm();
        $.ajax(
         {
             type: "POST",
             url: "ForgetPassword_new.aspx/Getusers",
             data: "{}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function(msg) {
                 $('#<%= ddlUserName.ClientID %>').get(0).options.length = 0;
                 $('#<%= ddlUserName.ClientID %>').get(0).options[0] = new Option("Select", "-1");
                 $.each(msg.d, function(index, item)
                 {
                        $('#<%= ddlUserName.ClientID %>').get(0).options[$('#<%= ddlUserName.ClientID %>').get(0).options.length] = new Option(item.UserName, item.UserId);
                 });
                  $('#<%= ddlUserName.ClientID %>').bind("change", function() 
                  {
                      document.getElementById('<%=HiddenUserID.ClientID %>').value=$(this).val();
                      
                      GetUserEmail($(this).val());
                  })
             },
             error: function() 
             {
              jAlert('Fail to load user name.', 'Loading failed.', function(r) {});
             }
         });
     }
     function GetUserEmail(value)
     {
        $('#<%=txtEmail.ClientID %>')[0].value="";
        if(document.getElementById('<%=ddlUserName.ClientID%>').val=="0")
        {
             jAlert('Please Select user name.','Error in Password',function(r)  {   }); 
        }
        $.ajax
        ({
             type: "POST",
             url: "ForgetPassword_new.aspx/GEtUserEmail",
             data: "{UserID:'"+document.getElementById('<%=HiddenUserID.ClientID %>').value+"'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function(msg) 
             {
                if(msg.d!=null)
                {
                    if(msg.d !="" && msg.d.length>0)
                    {                        
                        document.getElementById('<%=txtEmail.ClientID %>').value=msg.d;
                        $('#btnsubmit').prop('disabled', null);
                    }
                    else
                    {
                        jAlert('Record Not Found.', 'Error in Password', function(r) {}); 
                    } 
                }
                else
                {
                    jAlert('Erroo Occured.', 'Error in Password', function(r) {}); 
                }            
             },
             error: function() 
             {
                jAlert('Password not reset/updated.', 'Password not updated', function(r) {}); 
             }
        });
     }
    function SendPassword()
    {
        if(document.getElementById('<%=txtEmail.ClientID %>').value=="")
        {
             jAlert('Please Select Email id.', 'Error in Password', function(r) {}); 
        }
       $.ajax(
         {
             type: "POST",
             url: "ForgetPassword_new.aspx/SendPassword",
             data: "{UserID:'"+document.getElementById('<%=HiddenUserID.ClientID %>').value+"',Email:'"+document.getElementById('<%=txtEmail.ClientID %>').value+"'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function(msg) 
             {
                if(msg!=null && msg.d!=null && msg!="" && msg.d!="")
                {
                     jAlert('Email Sent Successfully.', 'Success Message', function(r) {}); 
                }
                else if(msg!=null && msg.d!=null && msg!="" && msg.d!="")
                {
                     jAlert('Email not Sent .', 'Information Message', function(r) {}); 
                }
             },
             error: function() 
             {
                jAlert('Password not reset/updated.', 'Password not updated', function(r) {}); 
             }
         });
     }
     function ClearForm()
     {
        $('#<%=ddlUserName.ClientID %>').val("-1");
        $('#<%=txtEmail.ClientID %>')[0].value="";
        $('#<%=HiddenUserID.ClientID %>')[0].value="";         
     }
        function fnRequiredUser()
        {
            var username = document.getElementById('<%=ddlUserName.ClientID %>');
            if(document.getElementById('<%=ddlUserName.ClientID %>').val()=="0")
            {
                jAlert('Please select user name.', 'Information Message', function(r) 
                {                   
                });
                return;
            }         
        }

        function LTrim(value) 
        {
            var re = /\s*((\S+\s*)*)/;
            return value.replace(re, "$1");
        }

        function RTrim(value) {
            var re = /((\s*\S+)*)\s*/;
            return value.replace(re, "$1");
        }
     function Redirectpage()
     {
        window.location="../frmLogin.aspx";
     }     
    </script>

    <asp:HiddenField ID="HiddenUserID" runat="server" EnableViewState="true" />
    <asp:Label ID="lblMessage" runat="server" Font-Bold="True" ForeColor="#FF3300"></asp:Label>
    <span style="color: maroon; font-family: Book Antiqua; font-size: small;" id="SpanTitle">
      
        Administrator >> Forget Password</span>
    <div class="header">
    </div>
    <div class="form">
       <asp:ScriptManager ID="SM1" runat="server">
        </asp:ScriptManager>
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 338px">
                    User Name&nbsp;&nbsp;
                </td>
                <td>
                    <asp:DropDownList ID="ddlUserName" runat="server" Width="225px">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 338px">
                    Email&nbsp;&nbsp;
                </td>
                <td>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="inputText" disabled="disabled"
                        Style="width: 525px;"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width:338px">
                    Image&nbsp;&nbsp;
                </td>
                <td>
                    <asp:UpdatePanel ID="UP1" runat="server">
                        <ContentTemplate>
                            <asp:ImageButton ID="imgCaptcha" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
              <tr>
                <td class="Label" align="right" style="width: 338px">
                    Captch Text&nbsp;&nbsp;
                </td>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <input type="button" onclick="SendPassword();" value="Send Password" class="button" />
                    <input type="button" onclick="ClearForm();" value="Clear" class="button" />
                   
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
