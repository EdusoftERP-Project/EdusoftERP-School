<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="ChangePassword"
    Title="School Managment System" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dess Technologies - Document Management System</title>
    <link href="../App_Themes/CSS/css.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/CSS/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../JavaScript/shadedborder.js"></script>

    <script language="javascript" type="text/javascript"> 
   
        function fnRequiredConfirmPassword() {
            var Isvalid=true;
            if (LTrim(RTrim($('#txtUserName')[0].value)) == '') {
                jAlert('Please enter user name',  'Information Message', function(r) {}); 
                    $('#txtUserName').focus();
                    Isvalid=false;
                    return ;
            }
            else if (LTrim(RTrim($('#txtOldPassword')[0].value)) == '') {
                jAlert('Please enter old passworde',  'Information Message', function(r) {}); 
                    $('#txtOldPassword').focus();
                    Isvalid=false;
                    return;

            }
            else if (LTrim(RTrim($('#txtNewPassword')[0].value)) == '') {
                 jAlert('Please enter new passworde',  'Information Message', function(r) {}); 
                    $('#txtNewPassword').focus();
                    Isvalid=false;
                    return;

            }
            else if (LTrim(RTrim($('#txttConfirmPassword')[0].value)) == '') {
                jAlert('Please enter confirm passworde',  'Information Message', function(r) {}); 
                    $('#txtNewPassword').focus();
                    Isvalid=false;
                    return;
            }
            
            if (LTrim(RTrim($('#txtNewPassword')[0].value)) != LTrim(RTrim($('#txttConfirmPassword')[0].value))) {
                jAlert('Password and confirm password mismatch',  'Information Message', function(r) {}); 
                    $('#txtNewPassword').focus();
                    Isvalid=false;
                    return;
            }
            if(Isvalid){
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
        function setusername(username){
            $('#txtUserName')[0].value=username;
            $('#txtPassword').focus();
        }
       function ChangePassword(){
        $.ajax({
            type:"POST",
            url:"ChangePassword.aspx/Loginup",
            data:"{Username:'"+$('#txtUserName')[0].value+"',oldpassword:'"+$('#txtOldPassword')[0].value+"',newpassword:'"+$('#txtNewPassword')[0].value+"'}",
            contentType:"application/json; charset=utf-8",
            dataType:"json",
            success:function(msg){
                switch(msg.d){
                    case 100:
                        window.location="../frmlogin.aspx";
                    break;
                    case 50:
                        jAlert('User name not exists',  'Information Message', function(r) {
                            $('#txtUserName').focus();
                        }); 
                        return;
                    break;
                    case -1:
                        jAlert('Invalid user name enter',  'Information Message', function(r) {
                            $('#txtUserName').focus();
                        }); 
                        return ;
                    break;
                    case -2:
                        jAlert('Invalid password enter',  'Information Message', function(r) {
                            $('#txtOldPassword').focus();
                        }); 
                        return ;
                    break;
                    case -3:
                        jAlert('Error occured,plz try again.',  'Information Message', function(r) {
                            $('#txtUserName').focus();
                        }); 
                        return ;
                    break;
                }
            },
            error:function(){
                jAlert('Error occured.',  'Information Message', function(r) {
                    $('#txtUserName').focus();
                }); 
                 return 
            }
        });
    }
    
    function DoBlur(fld) 
    {
        fld.className='normalfld';
    }

    function DoFocus(fld) 
    {
        fld.className = 'focusfld';
    }
    
    function ClearForm(){
        $('#txtUserName')[0].value="";
        $('#txtOldPassword')[0].value="";
        $('#txtNewPassword')[0].value="";
        $('#txttConfirmPassword')[0].value="";
        $('#txtUserName').focus();
    }
    </script>

    <script language="javascript" type="text/javascript"> 
  var holderBorder = RUZEE.ShadedBorder.create({ corner:20, border:2 });
    </script>
      <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Administrator >> Change Password </span>--%>

</head>
<body style="width: 450px; margin: 0 auto; text-align: center; border: 0px solid #666font-family: Verdana, Arial, Helvetica, sans-serif;
    padding-top: 100px;">
    <form id="form1" runat="server">
    <div id="content">
        <div>
            <table width="100%">
                <tr>
                    <td colspan="4" style="background-color: Black;" align="left">
                        <font style="font-family: Verdana; font-weight: bold; color: White;">Change Password</font>
                    </td>
                </tr>
                <tr>
                    <td colspan="4" style="height: 30px">
                    </td>
                </tr>
                <tr>
                    <td align="right" class="Label">
                        User Name&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                    <td align="left">
                        <input type="text" id="txtUserName" value="username" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                            onclick="this.value=''" /><br />
                    </td>
                </tr>
                <tr>
                    <td align="right" class="Label">
                        Old Password&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                    <td align="left" class="tdField">
                        <input type="password" id="txtOldPassword" value="Password" onclick="this.value=''"
                            onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                    </td>
                </tr>
                <tr>
                    <td align="right" class="Label">
                        New Password&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                    <td class="tdField" align="left">
                        <input type="password" id="txtNewPassword" value="Password" onclick="this.value=''"
                            onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                    </td>
                </tr>
                <tr>
                    <td align="right" style="height: 26px" class="Label">
                        Confirm Password&nbsp;&nbsp;&nbsp;&nbsp;
                    </td>
                    <td style="height: 26px" align="left">
                        <input type="password" id="txttConfirmPassword" value="Password" onclick="this.value=''"
                            onblur="DoBlur(this);" onfocus="DoFocus(this);" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="height: 10px;">
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <input type="button" id="btnSubmit" value="Submit" onclick="return fnRequiredConfirmPassword();" />
                        <input type="button" id="btnCancel" value="Clear" onclick="ClearForm()" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    </form>

    <script language="javascript" type="text/javascript">  
    holderBorder.render('content');
    </script>

</body>
</html>
