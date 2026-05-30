<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GenerateOfferLetter.aspx.cs"
    Inherits="HR_GenerateOfferLetter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Offer Letter</title>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            var EmpID = GetParameterValues('id');
            GenerateOfferLetter(EmpID);

        });

        function GetParameterValues(param) {
            debugger;
            var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
            for (var i = 0; i < url.length; i++) {
                var urlparam = url[i].split('=');
                if (urlparam[0] == param) {
                    return urlparam[1];
                }
            }
        }

        function GenerateOfferLetter(EmpID) {
            debugger;
            $.ajax({
                type: "POST",
                url: "GenerateOfferLetter.aspx/GenerateOfferLetter",
                data: "{ID:'" + EmpID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#coll').html(JSON.parse(msg.d)[0].OrgName);    //for the college Name
                    $('#address').html(JSON.parse(msg.d)[0].Address);    //for the college Address
                    
                    $('#textpost').html(JSON.parse(msg.d)[0].Post);
                    $('#Position').html(JSON.parse(msg.d)[0].Post);    //for the candidate post
                    $('#Name').html(JSON.parse(msg.d)[0].Name);       //candidate Name
                    $('#EmpName').html(JSON.parse(msg.d)[0].Name);    //Dear candidate Name
                    $('#InterviewDate').html(JSON.parse(msg.d)[0].Interview_Date);      //interview date
                    $('#JoinDate').html(JSON.parse(msg.d)[0].Joining_Date);      //Joining date
                    $('#Time').html(JSON.parse(msg.d)[0].Timing);               //Timing
                    $('#TrustName').html(JSON.parse(msg.d)[0].trust);               //Trust
                    $('#lblName').html(JSON.parse(msg.d)[0].Name).toString().toUpperCase();
                    //$('#lblName').html(JSON.toString(msg.d)[0].Name).toUpperCase();
                    var sr = JSON.parse(msg.d)[0].Name.split(' ');
                    $("#lblName1").html(sr[0]);
                    $('#lblStaffAdr').html(JSON.parse(msg.d)[0].StaffAdr).toString().toUpperCase();
                    $('#ERPName').html(JSON.parse(msg.d)[0].CompanyName);
                    $('#OfferDate').html(JSON.parse(msg.d)[0].OfferDate);
                },
                error: function () {
                    jAlert('Error while creating file', 'Information Message', function (r) {
                        $('#btnGenerate').focus();
                    });
                }
            });
        }

    </script>
     <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
      <%-- HR>> Generate Offer Letter--%></span>
    <body>
        <div>
            <table>
            
                <tr>
                    <td style='text-align: center; font-family: Times New Roman; font-size:10.0pt; font-weight: Bold'>
                    <br />
                    <br /><br /><br /><br /> 
                           <span <%--id="TrustName"--%>></span><br />
                            <label <%--id="coll" --%>style='text-align:center; font-family:Times New Roman; font-size:17.0pt;'></label><br />
                            <label <%--id="address"--%> style='text-align:center; font-family:Times New Roman; font-size:12.0pt;font-weight:normal'></label>
                    </td>
                </tr>
                <tr>
                    <td style='text-align: center; font-family:vardana;font-size:20px;'>
                        <b>OFFER LETTER <%--FOR THE POST OF--%> <span <%--id="Position"--%> style='text-align:center; font-family: vardana; font-size:20px; font-weight: Bold;'></span></b>
                    </td>
                     <tr>
                      <td style='text-align: right; font-family:vardana;font-size:18px;'>
                           <br />
                           Date : <span id="OfferDate"></span>
                    </td>
                </tr>
                    <tr>
                        <td style='text-align: left; font-family: Times New Roman; font-size:18px; font-weight: normal;'>
                                To,<br />
                        </td>
                    </tr>
                    <tr>
                    <td style='text-align:left; font-family: Times New Roman; font-size:18px; text-transform: capitalize; font-weight: normal;'>
                     <%--    <span id="Name">
                        </span>--%>
                        <span id="lblName"></span>
                    <br />
                     <span id="lblStaffAdr"></span>.
                           
                    </td>
                    </tr>
                <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size:18px; text-transform: capitalize; font-weight: normal;'>
                          <%-- <br />
                            Dear  <span id="EmpName"></span>--%>
                         <br />
                    Dear <span id="lblName1"></span>,
                    </td>
                </tr>
                <tr>
                    <td style='text-align: left; text-align:justify; font-family: Times New Roman; font-size:18px; font-weight: normal'>
                    <br />
                          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          Subject : Provisional Offer of Appointment as <span id="textpost"></span>.
                    </td>
                </tr>
                    <tr>
                    <td style='text-align: left; text-align:justify; font-family: Times New Roman; font-size:18px; font-weight: normal'>
                    <br />
                          <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>
                          This is with reference to the personal interview held on <span id="InterviewDate"></span>.
                    </td>
                </tr>
                <tr>
                    <td style='text-align: left;text-align:justify; font-family: Times New Roman; font-size:18px; font-weight: normal'>
                    <br />
                            <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>The formal Offer letter will be given to you on your joining and subsequently we will brief you on our organization, goals, your duties and responsibilities.
                    </td>
                </tr>
                       <tr>
                    <td style='text-align: left;text-align:justify; font-family: Times New Roman; font-size:18px; font-weight: normal'>
                    <br />
                          Kindly bring along the attested copies of following documents to enable us to issue the appointment letter:
                    </td>
                </tr>
                <tr>
                    <td style='text-align: left; text-align:justify;font-family: Times New Roman; font-size:18px; font-weight: normal;'>
                    <br />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;1.Certificate & Mark Sheets of educational & professional qualification<br />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;2. Certificate of experience<br />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;3. Proof of last pay drawn<br />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;4. PAN Card<br />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;5. Aadhar card<br />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;6. Fitness certificate of recognized Medical Officer<br />
                    </td>
                </tr>
                <tr>
                    <td style='text-align: left;text-align:justify; font-family: Times New Roman; font-size:18px; font-weight: normal;'>
                                    <br/>
                                       <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>Please sign and return the duplicate copy of this letter as an acknowledgment of your acceptance of the offer.
                    </td>
                </tr>
                <tr>
                    <td style='text-align: left;text-align:justify; font-family: Times New Roman; font-size:18px; font-weight: normal;'>
                        <br />
                         <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%> Reporting Date & Time : <span id=JoinDate></span>, <span id=Time></span>
                    </td>
                </tr>
                <tr>
                    <td style='text-align: left; text-align:justify;font-family: Times New Roman; font-size:18px; font-weight: normal;'>
                           <br />
                            <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%> With Best Wishes,
                    </td>
                </tr>
                <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size:18px; font-weight: normal;'>
                    <br />
                    <br />     <br /> <br />                                       
                        <%-- &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%><b>Principal
                        <br />
                        <span id="ERPName"></span></b>
                    </td>
                </tr>
            </table>
        </div>
    </body>
</head>
</html>
