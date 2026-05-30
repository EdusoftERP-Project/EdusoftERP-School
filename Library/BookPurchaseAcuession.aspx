<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BookPurchaseAcuession.aspx.cs" Inherits="Library_BookPurchaseAcuession" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">
    $(document).ready(function () {

    }            
    </script>

    <div class="RightColumn">
    <input type="hidden" value="Library" class="pageHead" /> 
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >> Book Purchase / Acuession </span>--%>
        <input type="hidden" id="hiddenCategoryID" enableviewstate="true" />
        <table class="data-table" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="2" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;
                    <input type="radio" value="2"
                            id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION&nbsp;

                </td>
            </tr>
            </table>

            <table class="table table-condensed" width="100%" id="table2">
            <tr>

             <td align="left" style="width: 150px; float: left">
                    
                </td>

                <td align="left" style="width: 150px; float: left">
                    Batch No/Code&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left;">
                    <input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
               <%-- <td style="width: 200px; float: left; padding-left: 40px;">
                    Current Strength&nbsp;&nbsp;
                </td>
                <td id="txtcurrentstrength" style="width: 150px; float: left; padding-left: 10px;">
                </td>
                <td style="width: 150px; float: left; padding-left: 40px;">
                </td>--%>

                 <td style="width: 205px; float: left; padding-left: 40px;">
                    Accession No:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; float: left; padding-left: 10px;">
                  <input id="txtcurrentstrength" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" readonly="" />
                </td>

                 <td align="left" style="width: 150px; float: left; padding-left:40px;">
                    Book Title:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 153px; float: left; padding-left:20px;">
                    <input id="txtbatchfor" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>


               <%-- <td style="width: 150px;">
                </td>--%>
            </tr>
            <tr>

             <td align="left" style="width: 150px; float: left">
                    
                </td>
               
                <td style="width: 150px; float: left;">
                    Author Name:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; float: left; padding-left: 5px;">
                    <input id="txtstream" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>

                 <td align="left" style="width: 200px; float: left; padding-left:40px;">
                    Book Category:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left; padding-left:15px;" id="classjun;">
                    <input id="txtclassjun" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="2" />
                </td>

                <%-- <td align="left" style="width: 150px; float: left; display:none;" id="classdeg">
                    <input id="txtclassdeg" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="2" />
                </td>--%>

                <td style="width: 160px; float: left; padding-left:46px;">
                    Book Type:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; float: left; padding-left: 15px;">
                    <input id="txtdivision" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        maxlength="1" />
                </td>
                <td style="width: 150px; float: left; padding-left: 40px;">
                </td>
               <%-- <td style="width: 150px; float: left; padding-left: 40px;">
                    <font color="navy">[C]/[S]/[A]</font>
                </td>--%>
               <%-- <td style="width: 150px;">
                </td>--%>
            </tr>
            <tr>
               
               
                
                <%--<td style="width: 150px;">
                </td>--%>
            </tr>
            <tr>

              <td align="left" style="width: 150px; float: left">
                    
                </td>

                <td align="left" style="width: 150px; float: left">
                    Publication:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left">
                    <input id="txtclassgroup" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>

               <%-- <td style="width: 150px; float: left; padding-left: 40px;">
                    <font color="navy">&nbsp;[P] /[R] / [N] / [A] / [E]</font>
                </td>--%>

               <%-- <td style="width: 150px; float: left; padding-left: 10px;">
                </td>--%>
                <%--<td style="width: 150px; float: left; padding-left: 40px;">
                </td>--%>

                 <td align="left" style="width: 200px; float: left; padding-left:40px;">
                    Edition:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left; padding-left:15px;">
                    <input id="txtrollnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" />
                </td>

                <td style="width: 160px; float: left; padding-left: 46px;">
                    Year's of Publishing:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; float: left; padding-left: 15px;">
                    <input id="txtmaxstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" />
                </td>
               <%-- <td style="width: 150px; float: left; padding-left: 40px;">
                </td>--%>

                <%--<td style="width: 150px;">
                </td>--%>
            </tr>
            <tr>

             <tr>

              <td align="left" style="width: 150px; float: left">
                    
                </td>

                <td align="left" style="width: 150px; float: left">
                    Vol:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left">
                    <input id="Text1" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>

               <%-- <td style="width: 150px; float: left; padding-left: 40px;">
                    <font color="navy">&nbsp;[P] /[R] / [N] / [A] / [E]</font>
                </td>--%>

               <%-- <td style="width: 150px; float: left; padding-left: 10px;">
                </td>--%>
                <%--<td style="width: 150px; float: left; padding-left: 40px;">
                </td>--%>

                 <td align="left" style="width: 200px; float: left; padding-left:40px;">
                    Page:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left; padding-left:15px;">
                    <input id="Text2" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" />
                </td>

                <td style="width: 160px; float: left; padding-left: 46px;">
                    Source:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; float: left; padding-left: 15px;">
                    <input id="Text3" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" />
                </td>
               <%-- <td style="width: 150px; float: left; padding-left: 40px;">
                </td>--%>

                <%--<td style="width: 150px;">
                </td>--%>
            </tr>

             <tr>

              <td align="left" style="width: 150px; float: left">
                    
                </td>

                <td align="left" style="width: 150px; float: left">
                    Status:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left">
                    <input id="Text4" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>

               <%-- <td style="width: 150px; float: left; padding-left: 40px;">
                    <font color="navy">&nbsp;[P] /[R] / [N] / [A] / [E]</font>
                </td>--%>

               <%-- <td style="width: 150px; float: left; padding-left: 10px;">
                </td>--%>
                <%--<td style="width: 150px; float: left; padding-left: 40px;">
                </td>--%>

                 <td align="left" style="width: 200px; float: left; padding-left:40px;">
                    Date:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left; padding-left:15px;">
                    <input id="Text5" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" />
                </td>

                <td style="width: 160px; float: left; padding-left: 46px;">
                    Department:&nbsp;&nbsp;
                </td>
                <td style="width: 150px; float: left; padding-left: 15px;">
                    <input id="Text6" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="5" />
                </td>
               <%-- <td style="width: 150px; float: left; padding-left: 40px;">
                </td>--%>

                <%--<td style="width: 150px;">
                </td>--%>
            </tr>
            <tr>
            <tr>
               
                
               <%-- <td style="width: 150px;">
                </td>--%>
            </tr>
            <tr>

            <td align="left" style="width: 150px; float: left">
                    
                </td>

                <td align="left" style="width: 150px; float: left">
                    B.Tech / M.Tech Book:&nbsp;&nbsp;
                </td>
                <td align="left" style="width: 150px; float: left">
                    <input id="txtsubjects" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td style="width: 150px; float: left; padding-left: 40px;">
                </td>
                <td style="width: 150px; float: left; padding-left: 10px;">
                </td>
                <td style="width: 150px; float: left; padding-left: 40px;">
                </td>
                <%--<td style="width: 150px;">
                </td>--%>
            </tr>
            <tr>
                <td colspan="6" style="background-color: Silver; height: 3px;">
                </td>
            </tr>
        </table>

</asp:Content>

