<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ResetPassword.aspx.cs" Inherits="Home_ResetPassword" %>

<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
     <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>


<%--================================================================================JavaScript=======================================================================--%>

<script type="text/javascript">

    $(document).ready(function () {
        //    onclickMenu(60);
    });

    function fnSendSMS() {

        $("#btnSms").attr("disabled", true);
        if ($("#txtID")[0].value == "") {
            jAlert("Please Enter ID", "Message", function () {
                $("#txtID").focus();
            });
            return;
        }

        $.ajax({
            type: "POST",
            data: "{Login:'" + $("#ddlLogin option:selected").text() + "',UserID:'" + $("#txtID")[0].value + "'}",
            url: "ResetPassword.aspx/SendSMS",
            datatype: "json",
            contentType: "application/json; charset=utf-8",
            success: function (msg) {
                debugger;
                if (msg.d != "-200") {
                    $("#table1").hide();
                    $("#table2").show();
                    //$("#lblno").html("***** *" + msg.d);
                }
                else {
                    jAlert("ID is Invalid. Please try again", "Message", function (r) {
                    });
                }
            },
            error: function (msg) {
            }
        });
    }


    function fnSendOTP() {
        debugger;

        //        if ($("#txtID")[0].value == "") {
        //            debugger;
        //            jAlert("Please Enter ID", "Message", function () {
        //                $("#txtID").focus();
        //            });
        //            return;
        //        }

        $.ajax({
            type: "POST",
            data: "{Login:'" + $("#ddlLogin option:selected").text() + "',UserID:'" + $("#txtID")[0].value + "'}",
            url: "ResetPassword.aspx/CheckMail",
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
                    jAlert("ID is Invalid. Please try again", "Message", function (r) {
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
            data: "{Login:'" + $("#ddlLogin option:selected").text() + "',UserID:'" + $("#txtID")[0].value + "',OTP:'" + $("#txtCode")[0].value + "'}",
            url: "ResetPassword.aspx/CheckOTP",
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
            data: "{Login:'" + $("#ddlLogin option:selected").text() + "',UserID:'" + $("#txtID")[0].value + "',OTP:'" + $("#txtCode")[0].value + "',Pass:'" + $("#txtPass")[0].value + "'}",
            url: "ResetPassword.aspx/UpdatePassword",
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
            <td class="style1" align="right">
                   Login  &nbsp;&nbsp;
                </td>
                <td class="style2">
                    <select id="ddlLogin" class="form-control input-sm" style="width:50%;" onchange="GetStaffList();">
                    <option value="1" selected>SCHOOL TEAM</option>
                    <option value="2">TEACHER</option>
                    <option value="5">NON-TEACHER</option>
                    <option value="3">PARENT</option>

                    </select>
                </td>
            </tr>
            
            <tr>
            <td class="style1" align="right">
                   Login ID &nbsp;&nbsp;
                </td>
                <td class="style2">
                    <input id="txtID" class="form-control input-sm" style="width:50%;" placeholder='Enter your UserName' />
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
                    <input id="txtPass" type="text" maxlength="8" onblur="DoColulationBlur(this);" class="form-control input-sm" style="width:50%;" disabled="disabled" 
                    placeholder='Maximum 8 Characters are allowed ' />
                </td>
            </tr>
            <tr>
            <td class="style1" align="right">
                   Confirm Passeord&nbsp;&nbsp;
                </td>
                <td class="style2">
                    <input id="txtConfirmPass" type="text" maxlength="8" onblur="DoColulationBlur(this);" class="form-control input-sm" style="width:50%;" disabled="disabled" 
                    placeholder='Maximum 8 Characters are allowed '/>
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

<div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
