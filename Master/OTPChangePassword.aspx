<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="OTPChangePassword.aspx.cs" Inherits="Master_OTPChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript">

    $(document).ready(function () {

    });



    function fnSendSMS() {

        $("#btnSms").attr("disabled", true);
        if ($("#txtPassword")[0].value == "") {
            jAlert("Please Enter Password", "Message", function () {
                $("#txtPassword").focus();
            });
            return;
        }

        $.ajax({
            type: "POST",
            data: "{Emailid:'" + $("#Textarea1")[0].value + "',Password:'" + $("#txtPassword")[0].value + "'}",
            url: "OTPChangePassword.aspx/SendSMS",
            datatype: "json",
            contentType: "application/json; charset=utf-8",
            success: function (msg) {
                debugger;
                if (msg.d != "-200") {
                    $("#table1").hide();
                    $("#table2").show();
                   
                }
                else {
                    jAlert("Password is Invalid. Please try again", "Message", function (r) {
                    });
                }
            },
            error: function (msg) {
            }
        });
    }


    function fnSendOTP() {

        if ($("#txtPassword")[0].value == "") {
            jAlert("Please Enter Password", "Message", function () {
                $("#txtPassword").focus();
            });
            return;
        }

        $.ajax({
            type: "POST",
            data: "{Emailid:'" + $("#Textarea1")[0].value + "',Password:'" + $("#txtPassword")[0].value + "'}",
            url: "OTPChangePassword.aspx/CheckMail",
            datatype: "json",
            contentType: "application/json; charset=utf-8",
            success: function (msg) {
                debugger;
                if (msg.d != "-200") {
                    $("#table1").hide();
                    $("#table2").show();
                    $("#lblno").html("***** *" + msg.d);
                }
                else {
                    jAlert("Password is Invalid. Please try again", "Message", function (r) {
                    });
                }
            },
            error: function (msg) {
            }
        });
    }

    function fnUpdatePass(Control) {
        debugger;
        var len = Control.value.length;
        if (this.event.which == 13) {
            fnCheckOTP();
        }
        else if (len == '6') {
            fnCheckOTP();
        }
    }

    function fnCheckOTP() {
        $.ajax({
            type: "POST",
            data: "{Emailid:'" + $("#Textarea1")[0].value + "',Password:'" + $("#txtPassword")[0].value + "',OTP:'" + $("#txtCode")[0].value + "'}",
            url: "OTPChangePassword.aspx/CheckOTP",
            datatype: "json",
            contentType: "application/json; charset=utf-8",
            success: function (msg) {
                debugger;
                if (msg.d != "-100") {
                    $("#txtPass").attr("disabled", false);
                    $("#txtConfirmPass").attr("disabled", false);
                    $("#txtPass").focus();
                }
                else {
                    jAlert("OTP is not correct. Please try again", "Message", function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert("Error Occured", "Error Message", function (r) {
                });
            }
        });
    }

    function fnChangePassword() {

        if ($("#txtConfirmPass")[0].value != $("#txtPass")[0].value) {
            jAlert("Password and Confirm Password did not matched", "Message", function (r) {
            });
            return;
        }

        $.ajax({
            type: "POST",
            data: "{Emailid:'" + $("#Textarea1")[0].value + "',Password:'" + $("#txtPassword")[0].value + "',OTP:'" + $("#txtCode")[0].value + "',Pass:'" + $("#txtPass")[0].value + "'}",
            url: "OTPChangePassword.aspx/UpdatePassword",
            datatype: "json",
            contentType: "application/json; charset=utf-8",
            success: function (msg) {
                debugger;
                if (msg.d != "-200") {
                    jAlert("Password Updated Successfully", "Message", function (r) {
                        window.location = '../frmLogin.aspx';
                    });
                }
                else {
                    jAlert("OTP is not correct. Please try again", "Message", function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert("Error Occured", "Error Message", function (r) {
                });
            }
        });
    }

</script>

<%--================================================================================HTML=======================================================================--%>

<div style="vertical-align:middle;margin-top:10%;">

        <table style="width: 70%;" class="data-table" id="table1" align="center" border="0">
            <tr>
                <td class="col-sm-2" align="right">
                    Email Id&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    
                  <textarea id="Textarea1" cols="0" rows="0" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 200px; text-transform: lowercase;" disabled="disabled">IRISINTERNATIONALSCHOOL2014@GMAIL.COM</textarea>
                </td>
            </tr>
            
            <tr>
                <td class="col-sm-2" align="right">
                    Password&nbsp;&nbsp;
                </td>
                <td class="col-sm-2">
                    
                    <input type="password" name="password" id="txtPassword" />

                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-success btn-sm" id="ddlSubmit" value="SUBMIT" type="button" onclick="fnSendOTP();" />
                    <input class="btn btn-warning btn-sm" id="btnclear" value="CLEAR" type="button" onclick="window.location.reload();" />
                    <input class="btn btn-danger btn-sm" id="btnexit" value="EXIT" type="button" onclick="window.location='../frmLogin.aspx'" />
                </td>
            </tr>
            </table>


            <table style="width: 70%;display:none;" class="data-table" id="table2" align="center" border="0">
            <tr>
                <td class="style2" colspan='2' style='text-align:center;'>
                    Is this your NO.<br/>
                    <h2 style='color:Red;' id='lblno'></h2><br/>
                </td>
            </tr>

            <tr>
            <td colspan='2' align="center">
                    <a href="#" onclick='fnSendSMS();' class='btn btn-primary' id='btnSms'>Send SMS </a>
            
                    <label style="color:Blue;margin-left:70%;">
                        <span title="In case this is not your number contact management.">Not Your No??</span> &nbsp;&nbsp; <a href="#" onclick='fnSendSMS();'>Resend SMS </a>
                    </label>
            </td>
            </tr>

            <tr>
            <td class="style1" align="right">
                   Code &nbsp;&nbsp;
                </td>
                <td class="style2">
                    <input id="txtCode"  onblur="DoColulationBlur(this);" class="form-control input-sm" style="width:50%;" maxlength='6' onkeyup='fnUpdatePass(this)' />
                </td>
            </tr>
            <tr>
            <td class="style1" align="right">
                   New Password &nbsp;&nbsp;
                </td>
                <td class="style2">
                    <input id="txtPass" type="password" name="password" onblur="DoColulationBlur(this);" class="form-control input-sm" style="width:50%;" disabled="disabled" 
                    placeholder='Enter New Password ' />
                </td>
            </tr>
            <tr>
            <td class="style1" align="right">
                   Confirm Passeord&nbsp;&nbsp;
                </td>
                <td class="style2">
                    <input id="txtConfirmPass" type="password" name="password" onblur="DoColulationBlur(this);" class="form-control input-sm" style="width:50%;" disabled="disabled" 
                    placeholder='Enter Confirm Password '/>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-success btn-sm" id="btnUpdate" value="UPDATE PASSWORD" type="button" onclick="fnChangePassword();" />
                    <input class="btn btn-warning btn-sm" id="btnClear" value="CLEAR" type="button" onclick="window.location.reload();" />
                    <input class="btn btn-danger btn-sm" id="btnExit" value="EXIT" type="button" onclick="window.location='../frmLogin.aspx' " />
                </td>
            </tr>
            </table>

</div>

</asp:Content>

