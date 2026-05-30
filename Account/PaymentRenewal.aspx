<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="PaymentRenewal.aspx.cs" Inherits="Accounts_PaymentRenewal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
     <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
         .even{background-color:#E5E4E2}
         
         <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        </style>

    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            var elementName = $('.pageHead').val();
            $('#pageHead').text(elementName).attr("href", "../Menus/AccountMenu.aspx");
            $('#subHead').text('Payment Renewal MASTER');

            $('#txtdate')[0].value = fngetDate();

            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });


            $("#btnSubmit").click(function () {
                if ($('#ddlBank').val() != "0" || $('#ddlBank').val() != 0) {
                    $.ajax({
                        type: "POST",
                        data: "{}",
                        url: "PaymentRenewal.aspx/NewPaymentRenewal",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d == "-1") {
                                jAlert('Transaction already exists', 'Error Message', function (r) {
                                    $('#ddlBank').focus();
                                });
                                return;
                            }
                            else {
                                jAlert('New Transaction Added', 'Information Message', function (r) {
                                    Clear();
                                });
                                return;
                            }
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
                else {
                    jAlert('Bank not selected', 'Error Message', function (r) {
                        $('#ddlBank').focus();
                    });
                    return;
                }
            });

        });

        function Clear() {
            $("#txtdate").val('');
            $("#txtEnd").val('');
        }

    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true"/>
    <input type="hidden" value="Account" class="pageHead" />
     <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>  Payment Renewel </span>

     <div class="RightColumn">


    <table style="width: 70%;" class="table table-bordered" id="tableAdd" align="center"
        border="0">
          <tr>
           
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
              Start Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
              End Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtEnd"
                    placeholder="DD/MM/YYYY" />
            </td>
            </tr>
            <tr>
                  <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-primary" id="btnDownload" value="DOWNLOAD" />
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Menus/AccountMenu.aspx'"/>
            </td>
            </tr>
        </table>
        </div>
</asp:Content>

