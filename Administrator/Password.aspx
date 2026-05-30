<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Password.aspx.cs" Inherits="Home_Password"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript">
$(document).ready(function(){
//onclickMenu(60);
});
        function fnRequiredConfirmPassword() {
            var Isvalid = true;
            if (LTrim(RTrim($('#txtUserName')[0].value)) == '') {
                jAlert('Please enter user name', 'Information Message', function(r) { });
                $('#txtUserName').focus();
                Isvalid = false;
                return;
            }
            else if (LTrim(RTrim($('#txtOldPassword')[0].value)) == '') {
                jAlert('Please enter current password', 'Information Message', function(r) { });
                $('#txtOldPassword').focus();
                Isvalid = false;
                return;

            }
            else if (LTrim(RTrim($('#txtNewPassword')[0].value)) == '') {
                jAlert('Please enter new password', 'Information Message', function(r) { });
                $('#txtNewPassword').focus();
                Isvalid = false;
                return;

            }
            else if (LTrim(RTrim($('#txttConfirmPassword')[0].value)) == '') {
                jAlert('Please enter confirm password', 'Information Message', function(r) { });
                $('#txtNewPassword').focus();
                Isvalid = false;
                return;
            }

            if (LTrim(RTrim($('#txtNewPassword')[0].value)) != LTrim(RTrim($('#txttConfirmPassword')[0].value))) {
                jAlert('Password and confirm password mismatch', 'Information Message', function(r) { });
                $('#txtNewPassword').focus();
                Isvalid = false;
                return;
            }
            if (Isvalid) {
                ChangePassword();
            }
        }
        function LTrim(value) {
            var re = /\s*((\S+\s*)*)/;
            return value.replace(re, "$1");
        }

        function RTrim(value) {
            var re = /((\s*\S+)*)\s*/;
            return value.replace(re, "$1");
        }
        function setusername(username) {
            $('#txtUserName')[0].value = username;
            $('#txtPassword').focus();
        }
        function ChangePassword() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Password.aspx/Loginup",
                data: "{Username:'" + $('#txtUserName')[0].value + "',oldpassword:'" + $('#txtOldPassword')[0].value + "',newpassword:'" + $('#txtNewPassword')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    switch (msg.d) {
                        case 100:
                            jAlert('Password changed.', 'Information Message', function(r) {
                               // ClearForm();
                                window.location.replace('../frmlogin.aspx');
                            });

                            break;
                        case 50:
                            jAlert('User name not exists', 'Information Message', function(r) {
                                $('#txtUserName').focus();
                            });
                            return;
                            break;
                        case -1:
                            jAlert('Invalid user name enter', 'Information Message', function(r) {
                                $('#txtUserName').focus();
                            });
                            return;
                            break;
                        case -2:
                            jAlert('Invalid password enter', 'Information Message', function(r) {
                                $('#txtOldPassword').focus();
                            });
                            return;
                            break;
                        case -3:
                            jAlert('Error occured,plz try again.', 'Information Message', function(r) {
                                $('#txtUserName').focus();
                            });
                            return;
                            break;
                    }
                },
                error: function() {
                    jAlert('Error occured.', 'Information Message', function(r) {
                        $('#txtUserName').focus();
                    });
                    return
                }
            });
        }

        function DoBlur(fld) {
            fld.className = 'normalfld';
        }

        function DoFocus(fld) {
            fld.className = 'focusfld';
        }

        function ClearForm() {
            $('#txtUserName')[0].value = "";
            $('#txtOldPassword')[0].value = "";
            $('#txtNewPassword')[0].value = "";
            $('#txttConfirmPassword')[0].value = "";
            $('#txtUserName').focus();
        }
    </script>

   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Administrator  >> Change Password</span>--%>
   
    <div class="form">
        <table class="data-table" width="100%" id="table1" style=" font-family:Book Antiqua">
            
           
            <tr>
                <td class="Label" align="right">
                    User Name&nbsp;&nbsp;<span style="color:red;">*</span>
                </td>
                <td>
                    <%--<input type="text" id="txtUserName"  onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        onclick="this.value=''" class="inputText"/>--%>
                    <input type="text" id="txtUserName"  onblur="DoBlur(this);" onfocus="DoFocus(this);" value='<%=Session["Name"]%> '" class="inputText"/ disabled="disabled">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    <span style="color:red;">Current Password&nbsp;&nbsp;*</span>
                </td>
                <td>
                    <input type="password" id="txtOldPassword" onclick="this.value=''" onblur="DoBlur(this);"
                        onfocus="DoFocus(this);" class="inputPassword" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    <span style="color:blue;">Type New Password&nbsp;&nbsp;</span><span style="color:red;">*</span>
                </td>
                <td>
                    <input type="password" id="txtNewPassword" onclick="this.value=''" onblur="DoBlur(this);"
                        onfocus="DoFocus(this);" class="inputPassword"/>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    <span style="color:blue;">Type Confirm Password&nbsp;&nbsp;</span><span style="color:red;">*</span>
                </td>
                <td>
                    <input type="password" id="txttConfirmPassword" onclick="this.value=''" onblur="DoBlur(this);"
                        onfocus="DoFocus(this);" class="inputPassword" />
                </td>
            </tr>           
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="return fnRequiredConfirmPassword();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
