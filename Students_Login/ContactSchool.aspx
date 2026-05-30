<%@ Page Title="" Language="C#" MasterPageFile="~/Students_Login/StudentMaster.master" AutoEventWireup="true" CodeFile="ContactSchool.aspx.cs" Inherits="Students_Login_ContactSchool" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <link href="../css/jquery-ui-1.9.2.custom.min.css" rel="stylesheet" type="text/css">
    </link>
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    
<style type="text/css">
        .header
        {
            color: #ffffff;
            font-size: 27px;
            padding: 10px;
            text-align: center;
        }
        
        .bigicon
        {
            font-size: 35px;
            color: Black;
            text-align: center;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            GetDetails();
        });
        function GetDetails() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "ContactSchool.aspx/GetContactDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "") {
                        if (msg.d != "" && msg.d != null) {
                            $.each(msg.d, function (index, item) {
                                $('#txtaddress').html(item.Address);
                                $('#txtcontact').html(item.Tele_No);
                                $('#txtemail').html(item.Email);
                                $('#txtfax').html(item.FaxNo);
                                $('#txtalternate').html(item.Alternateno);
                            });
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }       

    </script>
    <div class="container">
        <div class="row">
            <div class="col-md-12" style='color:Black;'>
                <div class="well well-sm">
                    <form class="form-horizontal" method="post">
                    <fieldset>
                        <legend class="text-center header"><b>Contact us</b></legend>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><i class="fa fa-user bigicon"></i>
                            </span>
                            <div class="col-md-8">
                                <label>
                                    Address:</label>&emsp;<b></b><label id="txtaddress"></label>
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><i class="fa fa-user bigicon">
                                </i>
                            </span>
                            <div class="col-md-8">
                                <label>
                                    Contact:</label>&emsp;<label id="txtcontact"></label>
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><i class="fa fa-envelope-o bigicon">
                            </i></span>
                            <div class="col-md-8">
                                <label>
                                    Email Id:</label>&emsp;<b></b><label id="txtemail"></label>
                            </div>
                        </div>
                        <div class="form-group">
                            <span class="col-md-1 col-md-offset-2 text-center"><i class="fa fa-phone-square bigicon">
                            </i></span>
                            <div class="col-md-8">
                                <label>
                                    Fax:</label>&emsp;&emsp;&emsp;<b></b><label id="txtfax"></label>
                            </div>
                        </div>                       
                    </fieldset>
                    </form>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
