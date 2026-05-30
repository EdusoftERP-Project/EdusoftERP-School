<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GenerateRelievingLetter.aspx.cs" Inherits="HR_GenerateRelievingLetter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Relieving Letter</title>
         <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            var EmpID = GetParameterValues('id');
            GenerateRelievingLetter(EmpID);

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
        function GenerateRelievingLetter(EmpID) {
            debugger;
            $.ajax({
                type: "POST",
                url: "GenerateRelievingLetter.aspx/GenerateRelievingLetter",
                data: "{ID:'" + EmpID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#coll').html(JSON.parse(msg.d)[0].CompanyName);    //for the college Name
                    $('#address').html(JSON.parse(msg.d)[0].Address);
                    $('#lblEmpId').html(JSON.parse(msg.d)[0].Id);    //for the college Address
                    $('#Position').html(JSON.parse(msg.d)[0].Post);    //for the candidate post
                    $('#lblEmpName').html(JSON.parse(msg.d)[0].Name);
                    $('#lblDearName').html(JSON.parse(msg.d)[0].Name);       //candidate Name
                    $('#lblResignlastdate').html(JSON.parse(msg.d)[0].Last_Date);
                    $('#lblResignlastdate1').html(JSON.parse(msg.d)[0].Last_Date);
                    $('#lblResigndate').html(JSON.parse(msg.d)[0].Resignation_Date);
               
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
       HR>> Generate Relieving Letter</span>--%>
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
                        Relieving Letter
                    </td>
                    </tr>
                    <tr>
                    <td style='text-align: Right; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <br />
                    <br />
                    Date:<span id="lblResignlastdate"></span>
                    </td>
                    </tr>
                     <tr>
                    <td style='text-align:left; font-family: Times New Roman; font-size:15.0pt; font-weight: normal;'>
                    <br />
                    Emp. ID: <span id="lblEmpId"></span><br />
                    Employee Name: <span id="lblEmpName" style='text-align:left;text-transform:capitalize;font-weight:normal;'></span><br />
                    Designation: <span id="Position" style='font-size:13.0pt; font-weight:normal;'></span><br />
                    <br />
                    <br />
                    Sub: Relieving Letter
                    <br />
                    <br />
                    Dear <span id="lblDearName" style='text-align:left;text-transform:capitalize;font-weight:normal'></span>
                    <br/>
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;This is with reference to your resignation dated <span id="lblResigndate"></span>.<br />
                    Your resignation has been accepted and you are relieved from the services of our company effective from the closing hours of <span id="lblResignlastdate1"></span>.<br />
                    <br />
                    We thank you for your efforts and contribution during your tenure with us and wish you all the best in your future endeavors.
                    <br />
                    <br />
                    Yours sincerely,
                    <br />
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
