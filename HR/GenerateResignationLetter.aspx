<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GenerateResignationLetter.aspx.cs" Inherits="HR_GenerateResignationLetter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Resignation Letter</title>
       <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            var EmpID = GetParameterValues('id');
            GenerateResignationLetter(EmpID);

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
        function GenerateResignationLetter(EmpID) {
            debugger;
            $.ajax({
                type: "POST",
                url: "GenerateResignationLetter.aspx/GenerateResignationLetter",
                data: "{ID:'" + EmpID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#coll').html(JSON.parse(msg.d)[0].CompanyName);    //for the college Name
                    $('#address').html(JSON.parse(msg.d)[0].Address); 
                    $('#lblEmpId').html(JSON.parse(msg.d)[0].Id);    //for the college Address
                    $('#Id').html(JSON.parse(msg.d)[0].Id); 
                    $('#Position').html(JSON.parse(msg.d)[0].Post);    //for the candidate post
                    $('#Name').html(JSON.parse(msg.d)[0].Name);       //candidate Name
                    $('#lblResignlastdate').html(JSON.parse(msg.d)[0].Resignation_Date);
                    $('#lblResignlastdate1').html(JSON.parse(msg.d)[0].Resignation_Date);    //interview date
                    $('#lblJoiningDate1').html(JSON.parse(msg.d)[0].Joining_Date);
                    $('#lblJoiningDate').html(JSON.parse(msg.d)[0].Joining_Date);     //Joining date


                },
                error: function () {
                    jAlert('Error while creating file', 'Information Message', function (r) {
                        $('#btnGenerate').focus();
                    });
                }
            });
        }
    </script>
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR>> Generate Resignation Letter</span>--%>

</head>
<body>
    <form id="form1" runat="server">
    <div>
     <table>
            
                <tr>
                    <td style='text-align: center; font-family: Times New Roman; font-size:10.0pt; font-weight: Bold'>
                    <br />
                    <br /><br />
                            SMT. SHYAMPATI DEVI MISHRA EDUCATIONAL TRUST'S<br />
                            <label id="coll" style='text-align:center; font-family:Times New Roman; font-size:17.0pt;'></label><br />
                            <label id="address" style='text-align:center; font-family:Times New Roman; font-size:12.0pt;font-weight:normal'></label>
                    </td>
                </tr>
                <tr>
                    <td style='text-align: center; font-family:vardana;font-size:20px;'>
                        Resignation Letter
                    </td>
                    </tr>
                    <tr>
                    <td style='text-align: Right; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    Date:<span id="lblJoiningDate"></span>
                    </td>
                    </tr>
                    <tr>
                         <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                           <br />
                   Subject:Resignation Lettter
                    </td>
                    </tr>
                     <tr>
                         <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                           <br />
                   Respected Sir/Madam
                    </td>
                    </tr>
                    <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <br />
                      I  <span id="Name" style='text-align:left; font-family: Times New Roman; font-size:13.0pt; text-transform:inherit; font-weight: Bold;'></span> working as <span id="Position" style='text-align:center; font-family: vardana; font-size:15px; font-weight: Bold;'></span> with employee_number "<span id="lblEmpId"></span>" herewith tender my
resignation from the services of the company due to not interested.

                    </td>
                    </tr>
                    <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <br />
                    I may kindly be relived with from <span id="lblResignlastdate"></span> date/Immediately (as per rules of the company).
                    </td>
                    </tr>
                    <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <br />
                    I thank the management for all the support and encouragement it extended to me during my tenure
   in this organisation from <span id="lblJoiningDate1"></span> to <span id="lblResignlastdate1"></span> for which I shall be ever grateful.
                    </td>
                    </tr>
                    <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <br />
                    I kindly request that the management would continue to extend the same co­operation in future
too. Thanking you
                    </td>
                    </tr>
                    <tr style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <td>
                    <br />
                    yours faithfully
                    </td>
                    </tr>
                    </table>
    </div>
    </form>
</body>
</html>
