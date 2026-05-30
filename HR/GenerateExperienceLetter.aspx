<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GenerateExperienceLetter.aspx.cs" Inherits="HR_GenerateExperienceLetter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            var EmpID = GetParameterValues('id');
            GenerateExperienceLetter(EmpID);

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
            function GenerateExperienceLetter(EmpID) {
            debugger;
            $.ajax({
                type: "POST",
                url: "GenerateExperienceLetter.aspx/GenerateExperienceLetter",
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
                    $('#lblEmpName').html(JSON.parse(msg.d)[0].Name);       //candidate Name
                    $('#lblResignlastdate').html(JSON.parse(msg.d)[0].Last_Date); //interview date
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
       HR>> Generate Experience Letter</span>--%>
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
                            <label id="address" style='text-align:center; font-family:Times New Roman; font-size:11.0pt;font-weight:normal'></label>
                    </td>
                </tr>
                <tr>
                    <td style='text-align: center; font-family:vardana;font-size:21px;'>
                        Experience Letter
                    </td>
                    </tr>
                      <tr>
                         <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                           <br />
                   Subject:Experience Lettter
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
                    This is to certify that <span id="lblEmpName"  style='text-align: left; font-family: Times New Roman; font-size:13.0pt; font-weight:Bold;text-transform:capitalize;'></span> was employed with us as a <span id="Position" style='text-align:center; font-family: vardana; font-size:15px; font-weight: Bold;'></span>
                    in the Information Technology department, from <span id="lblJoiningDate"></span> to <span id="lblResignlastdate"></span>.
                    </tr>
                    <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <br />
                    During the period of his assignment, we found him sincere, hardworking and a keen learner. 
                    </td>
                    </tr>
                      <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <br />
                    We wish him all the best in his future endeavors. 
                    </td>
                    </tr>
                    <tr style='text-align: left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <td>
                    <br />
                    <br />
                    Principal
                    </td>
                    </tr>

                    
    </table>
    
       
    </div>
    </form>
</body>

</html>
