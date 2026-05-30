<%@ Page Title="" Language="C#" MasterPageFile="~/StudentDetails/Details.master" AutoEventWireup="true" CodeFile="BrotherAndSisterDetails.aspx.cs" Inherits="StudentDetails_BrotherAndSisterDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<%--<div id="Parent" style='width:100%;padding:10px;'>
<div id='leftTab' style='width:20%;background-color:Green;float:left;'>aa</div>
<div id='centerTab' style='width:60%;background-color:blue;float:left;'>aa</div>
<div id='rightTab' style='width:20%;background-color:Yellow;float:left;'>a asa a</div>
</div>--%>


<style type="text/css">
    td
    {
    height:300;
    }
</style>



<%--===============================================================================JavaScript================================================================================--%>

<script type="text/javascript">
    $(document).ready(function () {
        debugger;
      //  $('#myModal').modal('show');

        document.getElementById("btnbuttonpp").disabled = true;
        $("#ddlBrother").attr("disabled", true);
        $("#ddlSis").attr("disabled", true);
        $("#txtbrothername").attr("disabled", true);
        $("#txtsistername").attr("disabled", true);

    });

    function fnSave() {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{Sibling:'" + $("input[name='brother']:checked").val() + "',Brother:'" + $("#ddlBrother")[0].value + "',Sister:'" + $("#ddlSis")[0].value + "',brothername:'" + $("#txtbrothername")[0].value + "',Sistername:'" + $("#txtsistername")[0].value + "'}",
            url: "BrotherAndSisterDetails.aspx/InsertBrother",   
            success: function (msg) {
                jAlert("Details had been inserted.", "Message", function (r) {
                    //   window.location.replace('../login.aspx');
                    window.location.replace('../StudentDetails/OnlineStartingPayment.aspx'); 
                });
            },
            error: function (msg) {
                jAlert("Error Occured Load", "Message", function (r) {
                });
            }
        });
    }

    function Click(No) {
        if (No == "0") {
            $("#ddlBrother").val(0);
            $("#ddlSis").val(0);

            $("#ddlBrother").attr("disabled", true);
            $("#ddlSis").attr("disabled", true);
            $("#txtbrothername").attr("disabled", true);
            $("#txtsistername").attr("disabled", true);
        }
        else {
            $("#ddlBrother").attr("disabled", false);
            $("#ddlSis").attr("disabled", false);
            $("#txtbrothername").attr("disabled", false);
            $("#txtsistername").attr("disabled", false);
        }
    }





    function forRegulation(ratio) {
        debugger;
        if (ratio.checked == true) {
            document.getElementById("btnbuttonpp").disabled = false;


        }
        else {
            document.getElementById("btnbuttonpp").disabled = true;

         }
    }

</script>

<%--===============================================================================HTML================================================================================--%>

    <div id="Parent" style='width: 100%; padding: 10px;'>
        <div id='leftTab' style='width: 20%; float: left; padding: 20px;'>
            <table class="data-table" style="    margin-top: -9%;width: 100%; font-size: medium; font-weight: bold;
                height: 200px;" id="table2">
                <tr>
                    <td>
                        Applicant Details &nbsp; &#10004;
                    </td>
                </tr>
                <tr>
                    <td>
                        Father Details &nbsp; &#10004;
                    </td>
                </tr>
                <tr>
                    <td>
                        Mother Details &nbsp; &#10004;
                    </td>
                </tr>
                <tr>
                    <td style="background-color: #80ff80;">
                      Sibling Details
                    </td>
                </tr>
            </table>
               <table class="data-table" style="width: 100%; font-size: 11pt; font-weight: bold;"
                id="table4">
                <tr>
                    <td style="color: red;" height="70">
                        HELP SECTION
                    </td>
                </tr>
                <tr>
                    <td style="color: Green;">
                        Fill in the applicants information. Fields Marked with asteric <span style="color: Red;">
                            *</span> are compulsory. Your Application will only be considered complete when
                        all the asteric marked fields are filled correctly.
                        <br />
                        <br />
                        <span style="color: Blue;">आवेदकों की जानकारी भरें।<span style="color: Red;">
                            *</span> लाल निसान के साथ चिह्नित फ़ील्ड
                            अनिवार्य हैं। आपके आवेदन को केवल तभी पूरा माना जाएगा जब सभी तारांकित चिह्नित फ़ील्ड
                            सही ढंग से भरे गए हों।</span>
                             <br />
                        <br />
                             <span style="color: Blue;">अर्जदारांची माहिती भरा. एस्टरिक <span style="color: Red;">
                            *</span> सह चिन्हांकित केलेली फील्ड अनिवार्य आहेत.
                              जेव्हा सर्व अ‍ॅस्ट्रिक चिन्हांकित फील्ड योग्य प्रकारे भरली जातात तेव्हाच आपला अर्ज पूर्ण मानला जाईल.</span>
                    </td>
                </tr>
            </table>
        </div>
        
        <div id='centerTab' style='width: 80%; float: left;'>
            <table class="data-table" border='0' style="width: 100%; font-weight: bold; background-color: white"
                id="table3">
                <tr>
                    <th colspan="6" style=" color:blue;padding: 10px;">
                        Are Sibling Studing In School :  <span style="color: Red;">*</span>
                    </th>
                </tr>
                <tr style=" display:none;">
                    <td colspan="6" style='font-size:9pt;'>
                        Please Enter Brother/Sister of 
                        <label id='lblName' />
                    </td>
                </tr>
                <tr>
                    <td style="width: 30%;">
                       Sibling Studing Here. <%--<span style="color: Red;">*</span>--%>
                    </td>
                     <td>
                        <input type="radio" name="brother" value="0" onclick='Click(0);'checked />NO &nbsp;&nbsp;&nbsp;
                        <input type="radio" name="brother" value="1" onclick='Click(1);' />YES
                    </td>
                    <td colspan="4"></td>
                </tr>
                
                <tr>
                    <td style=" width:25%;">
                    Brother Studing In Which Class <%-- <span style="color: Red;">*</span>--%>
                    </td>
                      <td style=" width:25%;">
                       <input type="text" id="ddlBrother" class="form-control input-sm" placeholder="Enter Class" maxlength="12" />
   <%--                 <select class="form-control input-sm" id='ddlBrother' style='width:100%;'>
                            <option value="0">0</option>
                            <option value="1">1</option>
                            <option value="2">2</option>
                            <option value="3">3</option>
                    </select>--%>
                    </td>
                         <td style=" width:25%;">
                        Sister Studing In Which Class  <%--<span style="color: Red;">*</span>--%>
                    </td>
                      <td style=" width:25%;">
                       <input type="text" id="ddlSis" class="form-control input-sm" placeholder="Enter Class" maxlength="12" />

               <%--     <select class="form-control input-sm" id='ddlSis' style='width:100%;'>
                            <option value="0">0</option>
                            <option value="1">1</option>
                            <option value="2">2</option>
                            <option value="3">3</option>
                    </select>--%>
                    </td>
                </tr>
               

                      <tr>
                    <td style=" width:25%;">
                    Brother Name <%-- <span style="color: Red;">*</span>--%>
                    </td>
                      <td style=" width:25%;">
                       <input type="text" id="txtbrothername" class="form-control input-sm" placeholder="Brother Name" />

                    </td>
                         <td style=" width:25%;">
                        Sister Name  <%--<span style="color: Red;">*</span>--%>
                    </td>
                      <td style=" width:25%;">
                       <input type="text" id="txtsistername" class="form-control input-sm" placeholder=" Sister Name"  />
    </td>
                </tr>
               
              
              
            </table>

            <div style="margin-bottom: 5%; color:Blue;">
   <input type="checkbox"  onclick="forRegulation(this)"  id="chkFinal"  />  I hereby declare that the above information is true  & correct to the best  of my knowledge and belief, If i have made any false, Fraud oruntrue statement, suppression or concealment, my right to claim reimbursement  of the expenses shall be forfeited.
            
            </div>

             <div style="margin-bottom: 2%;">
            <span style="color: Red;">*</span>  <span  style=" color:Red;"> Pay Registration Amount (Rs.100/-) And Proceed The Application.</span>
                  </div>


            <div style='margin-left: 30%;' align="center">
                <input type='button' id="btnbuttonpp" style='background-color: blue; width: 25%; float: left; color: White;'
                    class="form-control input-sm" value='Proceed The Application' onclick="fnSave();" />
            </div>
        </div>
       <%-- <div id='rightTab' style='width: 25%; float: left; padding: 20px;'>
            <table class="data-table" style="width: 100%; font-size: 11pt; font-weight: bold;"
                id="table1">
                <tr>
                    <td style="color: Green;" height="70">
                        HELP SECTION
                    </td>
                </tr>
                <tr>
                    <td style="color: Green;">
                        In this page you will have to fill the information about any Siblings (brother or sister) of the child. 
                        Fields which are marked with asteric <span style="color: Red;">
                            *</span> are compulsory fields.
                        <br />
                        <br />
                        <span style="color: Blue;">इस पेज में आपको बच्चे के किसी भी भाई-बहन (भाई या बहन) के बारे में जानकारी भरनी होगी। तारांकन के साथ चिह्नित फ़ील्ड अनिवार्य फ़ील्ड हैं।</span>
                    </td>
                </tr>
            </table>
        </div>--%>
    </div>


    
        <div class="modal fade" id="myModal" role="dialog">
        <div class="modal-dialog modal-sm" style="margin-right: 60%;">
            <!-- Modal content-->
            <div class="modal-content" style="width: 260%;">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        &times;</button>
                    <h4 class="modal-title">
                       Instructions</h4>
                </div>
                <div class="modal-body">
                   <p>One Passport size photo of the Student, Father and Mother. (Size not more than 100 KB)</p><br />
                       <p>Scanned copy of Signature of the Student. (not more than 100 KB)</p><br />
                       <p>Scanned copy of Student's Aadhar Card - Front and Copy.</p><br />
                       <p>Scanned copy of last pass exam result.</p><br />


                    <%--<input type="text" class="form-control input-md" id="txtBankName" />--%>
                   <%-- <div id="lblBankError" class="text-danger" style="font-weight: bold; text-transform: uppercase;">
                    </div>--%>
                </div>
             <%--   <div class="modal-footer">
                    <button type="button" id="btnAddBank" class="btn btn-success" data-dismiss="modal">
                        Add utey</button>
                </div>--%>
            </div>
        </div>
    </div>


</asp:Content>

