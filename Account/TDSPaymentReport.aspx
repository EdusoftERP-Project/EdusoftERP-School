<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="TDSPaymentReport.aspx.cs" Inherits="Account_TDSPaymentReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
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

    <script type="text/javascript">
        $(document).ready(function () {





            $('#wait').hide();
            $('#tdbatch').hide();
            $('#txtBatchCode').hide();
//            var elementName = $('.pageHead').val();
//            $('#pageHead').text(elementName).attr("href", "../MENUS/ReportMenu.aspx");
//            $('#subHead').text('Daily Collection Register');

            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });

            jQuery('.back-to-top').click(function (event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });


            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function (event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });


            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

//            getUsers();

        });

         $("#txtstartdate").blur(function () {
                if ($("#txtstartdate")[0].value == "") {
                    jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                        $("#txtstartdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
            });


            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });

           
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                    getUsers();
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {

                        $(FieldName).focus();
                    });
                }
            }
        }

        function getUsers() {
            debugger;
            $.ajax({
                type: "POST",
                url: "TDSPaymentReport.aspx/GetUsers",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    $("#ddluser option").remove();
                    $("#ddluser").append("<option value='0'>YYY</option>");
                    for (var i = 0; i < msg.d.length; i++) {
                        var data = msg.d[i].split("|");
                        $("#ddluser").append("<option value=" + data[0] + ">" + data[1] + "</option>");
                    }
                },
                error: function(err) {
                }
            });
        } 




    </script>
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" value="Reports" class="pageHead" />
    <br />
      <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Report >> TDS Register</span> 
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Report >> Daily Collection Report </span>--%>
    <a href="#" class="goto-to-bottom" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-down fa-4x"></i></a>
    <div class="RightColumn">
        <table  width="90%" id="table1" class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="6" valign="middle" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td  align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td >
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                      style="width:150px;"/>
                </td>
                <td  align="right">
                    To Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" onclick="getUsers();"
                    style="width:150px;"/>
                </td>
               
            </tr>
             <tr>
           

                 <td align="right">
                    select User
                </td>
                <td >
                    <select id="ddluser" class="form-control input-sm" style="width:150PX;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td  align="right" id='tdbatch'>Batch code</td>
             <td>
             <input id="txtBatchCode" onfocus="" onblur="" class="form-control input-sm" style="width:100px;"/>
             </td>             
                  <td  id="txtbatchfor" align="left" style="width: 15%;">
                  </td>
                       
            </tr>
         
            <tr>
                <td>
                </td>
                <td colspan="5" align="left" style=" padding-left:20%;">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="btn btn-primary" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="btn btn-primary" id="btndownload" value="DownLoad File" type="button" onclick="window.location='Downloadfile.aspx?Heading=Daily Collection Register&column=3'"
                        disabled="disabled" />
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
            <tr>
                <td colspan="6">
                </td>
            </tr>
        </table>

</asp:Content>

