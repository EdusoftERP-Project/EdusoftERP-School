<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GenerateAppointmentLetter.aspx.cs"
    Inherits="HR_GenerateAppointmentLetter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Appointment Letter</title>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            var EmpID = GetParameterValues('id');
            GenerateAppointmentLetter(EmpID);
        });

        function GetParameterValues(param) {
            var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
            for (var i = 0; i < url.length; i++) {
                var urlparam = url[i].split('=');
                if (urlparam[0] == param) {
                    return urlparam[1];
                }
            }
        }

        function AssignValues(result) {
            debugger;
            var data = JSON.parse(result);

            $("#blTrust").html(data[0].trust.toUpperCase());
            $("#lblCollege").html(data[0].CompanyName.toUpperCase());
            $("#lblSchool").html(data[0].CompanyName.toUpperCase());
            
            $("#lblAddress").html(data[0].Address.toUpperCase());
            $("#lblStaffAdr").html(data[0].StaffAdr.toUpperCase());
            var sr = data[0].Name.toUpperCase().split(' ');
            if (data[0].Gender == "1" || data[0].Gender == 1) {
                //$("#lblName").html("MR. " + data[0].Name.toUpperCase());
                //$("#lblName1").html("MR. " + data[0].Name.toUpperCase());
                $("#lblName").html(data[0].Name.toUpperCase());                
                $("#lblName1").html(sr[0].toUpperCase());
            }
            else if (data[0].Gender == "2" || data[0].Gender == 2) {
                if (data[0].MarritalStatus == "1" || data[0].MarritalStatus == 1) {
                    //$("#lblName").html("MRS. " + data[0].Name.toUpperCase());
                    //$("#lblName1").html("MRS. " + data[0].Name.toUpperCase());
                     $("#lblName").html(data[0].Name.toUpperCase());                   
                    $("#lblName1").html(sr[0].toUpperCase());
                }
                else if (data[0].MarritalStatus == "2" || data[0].MarritalStatus == 2) {
                    //$("#lblName").html("MISS. " + data[0].Name.toUpperCase());
                    //$("#lblName1").html("MISS. " + data[0].Name.toUpperCase());
                     $("#lblName").html(data[0].Name.toUpperCase());                    
                    $("#lblName1").html(sr[0].toUpperCase());
                }    
            }
            $("#lblInterviewDate").html(data[0].Joining_Date);
            $("#lblInterviewDate1").html(data[0].Joining_Date);
            $("#lblYear").html(data[0].acadmicyear);
            $("#lblPost").html(data[0].Post.toLowerCase());
            $("#lblPost1").html(data[0].Post.toLowerCase());
            $("#lblAmount").html(data[0].Package)
        }

        function GetCandidateValues(Id) {
            $.ajax({
                type: "POST",
                url: "GenerateAppointmentLetter.aspx/GetCandidate",
                data: "{CandidateId:'" + Id + "', Status: 2}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null) {
                        // Assign values
                        AssignValues(msg.d);
                    }
                    else {
                        debugger;
                        alert('Cannot generate appointment letter.');
                        console.log('Cannot generate appointment letter.');
                    }
                },
                error: function (result) {
                    alert("error");
                }
            });
        }

        function GenerateAppointmentLetter(Id) {
            $.ajax({
                type: "POST",
                url: "GenerateAppointmentLetter.aspx/GetCandidate",
                data: "{CandidateId:'" + Id + "', Status: 1}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    GetCandidateValues(Id);
                },
                error: function (result) {
                    alert("error");
                }
            });
        }
       

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table>
            <tr style="display:none;">
                <td style='text-align: center; font-family: Times New Roman; font-size: 10.0pt; font-weight: Bold'>
                    <br />
                    <br />
                    <br />
                    <span id="blTrust"></span><br />
                    <label id="lblCollege" style='text-align: center; font-family: Times New Roman; font-size: 17.0pt;'>
                    </label>
                    <br />
                    <label id="lblAddress" style='text-align: center; font-family: Times New Roman; font-size: 12.0pt;
                        font-weight: normal'>
                    </label>
                </td>
            </tr>
   
             <br /><br /><br /><br /><br /><br />
                <tr>
                    <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                        To,<br />
                    </td>
                </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; text-transform: capitalize;
                    font-weight: normal;'>
                    <span id="lblName"></span>
                    <br />
                     <span id="lblStaffAdr"></span>  
                </td>              
                                 
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; text-transform: capitalize;
                    font-weight: normal;'>
                    <br />
                    Dear <span id="lblName1"></span>
                </td>
            </tr>
            <tr>
                <td style='text-align: left; text-align: justify; font-family: Times New Roman; font-size: 15.0pt;
                    font-weight: normal'>
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; With reference to your application
                    dated <span id="lblInterviewDate"></span> and subsequent interview for the post of
                 <span id="lblPost" style='text-transform:capitalize;font-size:14.0pt;font-weight:bold'></span>, I am pleased to inform you that you are appointed as
                  <span id="lblPost1" style='text-transform:capitalize;font-size:14.0pt;font-weight:bold'></span>  w.e.f  
                 <span id="lblInterviewDate1"></span> in the pay scale of Gross amount Rs. <span id="lblAmount">
                        </span>/-
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Your appointment is temporary
                    for academic year <span id="lblYear"></span> till the end of this academic session
                    which can be terminated by giving one month's notice on either side without assigning
                    any reason or giving one month's salary in lieu of the notice.
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Your services will be governed
                    by the rules and regulations of the school service manual & code of conduct and
                    as per Revised Secondary School's code of conduct for unaided and Private S.S.C.
                    Board.
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; You should not directly or
                    indirectly indulge or do such thing which is against the interest of school. You
                    shall not disclose any information.
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; You shall carry out academic,
                    developmental and interdepartmental duties of the school as assigned to you by your
                    superiors from time to time. During the period of service, you shall not engage
                    yourself in outside business, consultations, teaching in other institute or any
                    outside work.
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Please return the duplicate
                    copy of this letter duly signed as a token of your acceptance of appointment letter
                    and conditions.
                </td>
            </tr>
            <tr>
                <td style='text-align: left; font-family: Times New Roman; font-size: 15.0pt; font-weight: normal;'>
                    <br />
                    <br />
                    <br />
                    <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Principal
                      <br />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<label id="lblSchool" style='text-align: center; font-family: Times New Roman; font-size: 17.0pt;'>
                    </label>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
