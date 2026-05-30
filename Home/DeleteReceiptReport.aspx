<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DeleteReceiptReport.aspx.cs" Inherits="Reports_DeleteReceiptReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
     <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Reports>>Delete Receipt Report</span>

   <div style="padding-left: 5%; background-color: #060613; height: 30px">
        <table style="width: 80%; font-size: 16px;">
            <tr align="center">
          <td id="g6" style="width:50%; text-align:right; color:White; " >
                    <a href="AdmissionReceiptdeleteReport.aspx">
                        <input type="radio" value="1" id="rbtcomputer"  class="inputRadio"
                            name="menu" onclick="window.open('AdmissionReceiptdeleteReport.aspx','_self');" checked />&nbsp;&nbsp;Admission Fees Report&nbsp;&nbsp;</a>
                </td>
                <td id="g6"  style="width:50%; text-align:left; color:White; ">
                    <a href="installmentReceiptDeleteReport.aspx">
                        <input type="radio" value="2" id="rbtadditional" class="inputRadio" name="menu" onclick="window.open('installmentReceiptDeleteReport.aspx','_self');" />&nbsp;&nbsp;Installment Fees Report</a>&nbsp;&nbsp;
                </td>
              
              
            </tr>
        </table>
    </div>


</asp:Content>

