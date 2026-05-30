
<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LIbraryReport.aspx.cs" Inherits="Library_LIbraryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
  <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>
    <%--========================================javascript==============================================--%>
    <script type="text/javascript">

 
       function RequiredLogin1() {
       debugger;
            window.location = "../Library/DateWiseBookReport.aspx";
        
        }
        function RequiredLogin2() {
            debugger;
            window.location = "../Library/BookStatusReport.aspx";
         
        }
        function RequiredLogin3() {
            window.location = "../Library/NewBookStockRegister.aspx";
        }
         function RequiredLogin4() {
            window.location = "../Library/BranchWiseBookDetails.aspx";
        
        }
        function RequiredLogin5() {
            window.location = "../Library/PeriodicalReport.aspx";
         
        }
        function RequiredLogin6() {
            window.location = "../Library/PendingReturnBookRegister.aspx";
        }
        </script>
    <%--=============================================Html========================================================--%>
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> LibraryMasterReport </span>--%>
  
           <table style="width: 90%; font-family:Book Antiqua;" class="table table-bordered" id="table1" align="center" border="0" > 
  <tr>
            <td style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" style="background-color: gray; width:30%; height:90px; font-weight:bold; font-size:large;" id="btndatewise" value="DATEWISE BOOK REPORT" onclick="RequiredLogin1();"/>&nbsp;&nbsp;&nbsp;&nbsp;
                <input type="button" class="btn btn-primary btn-sm" style="background-color: gray; width:33%; height:90px; font-weight:bold; font-size:large;" id="btnstatus" value="BOOK STATUS REPORT" onclick="RequiredLogin2();" />&nbsp;&nbsp;&nbsp;&nbsp;
                <input type="button" class="btn btn-primary btn-sm" style="background-color: gray; width:33%; height:90px; font-weight:bold; font-size:large;" id="btnstock" value="BOOK STOCK REPORT" onclick="RequiredLogin3();" />
           
            </td>
        </tr>
        <tr>
           <td style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" style="background-color: gray; height:90px; width:30%; font-weight:bold; font-size:large;" id="btnbranch" value="BRANCHWISE REPORT" onclick="RequiredLogin4();"/>&nbsp;&nbsp;&nbsp;&nbsp;
                <input type="button" class="btn btn-primary btn-sm" style="background-color: gray; height:90px; width:33%;  font-weight:bold; font-size:large;" id="btnperiodical" value="PERIODICAL REPORT" onclick="RequiredLogin5();" />&nbsp;&nbsp;&nbsp;&nbsp;
                <input type="button" class="btn btn-primary btn-sm" style="background-color:gray; height:90px; width:33%; font-weight:bold; font-size:large;" id="btnpending" value="PENDING RETURN BOOK REGISTER" onclick="RequiredLogin6();" />
           
            </td>
        </tr>
        </table>
      
</asp:Content>

